using System;
using System.Collections.Generic;
using System.Linq;
using ENet6;
using UnityEngine;
using Event = ENet6.Event;
using EventType = ENet6.EventType;
// Make sure ENet 6 is referenced in your Unity project.

public class ENetServer : MessageHandler
{
    public class ClientData
    {
        public Peer Peer { get; set; }
        public string PlayerName { get; set; }
        public bool IsReadyToPlay { get; set; }
        
        public List<PlayerInputPacketData> InputBuffer { get; } = new List<PlayerInputPacketData>();
        public float InputBufferAdvancement { get; set; }
    }
    
    private ServerStateMachine serverStateMachine;
    
    public event Action OnClientConnected;
    public event Action OnClientDisconnected;
    
    public event Action<PlayerInputPacketData> OnPlayerInputPacketApplied;
    
    
    private Dictionary<uint, ClientData> clientsData = new Dictionary<uint, ClientData>();
    public IReadOnlyDictionary<uint, ClientData> Clients => clientsData;
    
    private Host serverHost; // The ENet server host
    private bool isRunning;  // Flag to track the server status

    private void OnApplicationQuit()
    {
        Debug.Log("Server Application Quit");
        if (isRunning)
        {
            serverHost.Dispose();
            Library.Deinitialize();
            isRunning = false;
            Debug.Log("Server stopped.");
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        OnClientConnected = null;
        OnClientDisconnected = null;
        OnPlayerInputPacketApplied = null;
        serverStateMachine?.Stop();
    }

    public bool StartServer()
    {
        if (!Library.Initialize())
        {
            Debug.LogError("Failed to initialize ENet.");
            return false;
        }

        serverHost = new Host();

        Address address = Address.BuildAny(AddressType.IPv6);
        address.Port = NetworkConstants.NETWORK_PORT;

        try
        {
            Debug.Log("Attempting to create server host...");
            Debug.Log($"AddressType: {address.Type}, IP: {address.GetIP()}, PeerLimit: 16, ChannelLimit: 2");
            
            serverHost.Create(AddressType.Any, address, (int)NetworkConstants.MAX_PLAYERS_NUMBER, 2, 0, 0); // Create a server with 16 peers and 2 channels
            isRunning = true;
            Debug.Log($"Server started on port {address.Port}.");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to start the server: {ex.Message}");
            Library.Deinitialize();
        }

        // Bindings on own functions
        OnPlayerNamePacketReceived += PlayerNamePacketReceived;
        OnPlayerReadyPacketReceived += PlayerReadyPacketReceived;
        OnPlayerInputPacketReceived += AddInputToBuffer;
        
        // Creating state machine
        serverStateMachine = new ServerStateMachine(this);
        serverStateMachine.OnStateChanged += OnStateChanged;
        return isRunning;
    }

    public void NetworkTick(float deltaTime)
    {
        if (!isRunning) return;
        // Poll events
        while (serverHost.Service(0, out Event netEvent) > 0) // Poll for events
        {
            switch (netEvent.Type)
            {
                case EventType.Connect:
                    OnClientConnection(netEvent.Peer);
                    break;

                case EventType.Disconnect:
                    OnClientDisconnection(netEvent.Peer);
                    break;

                case EventType.Receive:
                    // Debug.Log($"Received data on channel {netEvent.ChannelID} by peer {netEvent.Peer.ID}");
                    HandleMessage(netEvent.Packet);
                    break;

                default:
                    Debug.Log($"Other event received of type : {netEvent.Type}");
                    break;
            }
        }
        serverStateMachine.Update(deltaTime);
    }

    private void OnClientConnection(Peer clientPeer)
    {
        if (clientsData.ContainsKey(clientPeer.ID))
        {
            Debug.LogError($"Failed to add player {clientPeer.ID}, it already exists.");
        }
        
        Debug.Log($"Client connected: ID {clientPeer.ID}");
        clientsData.Add(clientPeer.ID, new ClientData()
        {
            Peer = clientPeer
        });

        CoconUtils.SendPacket(clientPeer, new PlayerInitSyncPacketData()
        {
            PlayerId = clientPeer.ID,
            ServerStateType = serverStateMachine.StateType,
            PlayersSpawnData = PlayersManager.Instance.GetPlayersSpawnPacketData(),
            ReadyPlayersCount = new ReadyPlayersCountPacketData()
            {
                NumberOfPlayers = (uint)clientsData.Count,
                NumberOfReadyPlayers = (uint)clientsData.Sum(kvp => kvp.Value.IsReadyToPlay ? 1 : 0)
            },
            Leaderboard = PlayersManager.Instance.GetLeaderboardData(),
        });
        
        SendPacketToAllPeers(new PlayerConnectionPacketData()
        {
            PlayerId = clientPeer.ID,
        });

        OnClientConnected?.Invoke();
    }
    
    private void OnClientDisconnection(Peer clientPeer)
    {
        Debug.Log($"Client disconnected: ID {clientPeer.ID}");
        clientsData.Remove(clientPeer.ID);
        PlayersManager.Instance.TryRemovePlayer(clientPeer.ID);
        
        SendPacketToAllPeers(new PlayerDisconnectionPacketData()
        {
            PlayerId = clientPeer.ID,
        });

        OnClientDisconnected?.Invoke();
    }

    public void SendPacketToAllPeers(SerializablePacketData serializablePacketData, PacketFlags packetFlags = PacketFlags.Reliable)
    {
        foreach (var kvp in clientsData)
        {
            CoconUtils.SendPacket(kvp.Value.Peer, serializablePacketData, packetFlags);
        }
    }
    
    private void AddInputToBuffer(PlayerInputPacketData data)
    {
        if (clientsData.TryGetValue(data.PlayerId, out ClientData clientData) && clientData.IsReadyToPlay)
        {
            clientData.InputBuffer.Add(data);
        }
    }
    
    private void PlayerNamePacketReceived(PlayerNamePacketData data)
    {
        if (clientsData.TryGetValue(data.PlayerID, out ClientData clientData))
        {
            clientData.PlayerName = data.PlayerName;
        }
    }
    
    private void PlayerReadyPacketReceived(PlayerReadyPacketData data)
    {
        switch (serverStateMachine.StateType)
        {
            case ServerStateType.WaitingForPlayersConnection:
            case ServerStateType.GameRunning:
            case ServerStateType.GameEnded:
                return;
        }
        if (clientsData.TryGetValue(data.PlayerId, out ClientData clientData))
        {
            clientData.IsReadyToPlay = data.IsReady;
        }
    }
    
    
    private void OnStateChanged(ServerStateType oldState, ServerStateType currentState)
    {
        switch (currentState)
        {
            case ServerStateType.WaitingForPlayersConnection:
                break;
            case ServerStateType.WaitingForPlayersReady:
                if (oldState == ServerStateType.LaunchingGame) break;
                foreach (var kvp in clientsData)
                {
                    kvp.Value.IsReadyToPlay = false;
                }
                SendPacketToAllPeers(new ReadyPlayersCountPacketData()
                {
                    NumberOfReadyPlayers = 0,
                    NumberOfPlayers = (uint)clientsData.Count,
                });
                break;
            case ServerStateType.LaunchingGame:
                break;
            case ServerStateType.GameRunning:
                break;
            case ServerStateType.GameEnded:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(currentState), currentState, null);
        }
    }

    public void ApplyInputFromBuffer()
    {
        foreach (KeyValuePair<uint, ClientData> kvp in clientsData)
        {
            float advancement = 1.0f;
            if (kvp.Value.InputBuffer.Count < NetworkConstants.TARGET_JITTER_BUFFER_SIZE)
                advancement -= (NetworkConstants.TARGET_JITTER_BUFFER_SIZE - kvp.Value.InputBuffer.Count) * NetworkConstants.JITTER_BUFFER_ADVANCEMENT_STEP;
            else if (kvp.Value.InputBuffer.Count > NetworkConstants.TARGET_JITTER_BUFFER_SIZE)
                advancement += (kvp.Value.InputBuffer.Count - NetworkConstants.TARGET_JITTER_BUFFER_SIZE) * NetworkConstants.JITTER_BUFFER_ADVANCEMENT_STEP;

            // Debug.Log($"Player {kvp.Key} Inout buffer size : {kvp.Value.InputBuffer.Count} ({advancement})");

            kvp.Value.InputBufferAdvancement += advancement;
            if (kvp.Value.InputBufferAdvancement < 1)
            {
                return;
            }
            if (kvp.Value.InputBuffer.Count == 0)
            {
                kvp.Value.InputBufferAdvancement -= 1.0f;
                return;
            }
            PlayerInputPacketData data = kvp.Value.InputBuffer[0];
            while (kvp.Value.InputBufferAdvancement >= 1.0f)
            {
                if (kvp.Value.InputBuffer.Count > 0)
                {
                    PlayerInputPacketData lastInputs = kvp.Value.InputBuffer[0];
                    data.Inputs = lastInputs.Inputs;
                    data.IsAttacking |= lastInputs.IsAttacking;
                    data.IsDashing |= lastInputs.IsDashing;
                    data.IsInteracting |= lastInputs.IsInteracting;
                    kvp.Value.InputBuffer.RemoveAt(0);
                }
                kvp.Value.InputBufferAdvancement -= 1.0f;
            }
            OnPlayerInputPacketApplied?.Invoke(data);
        }
    }
}