using System;
using ENet6;
using UnityEngine;
using Event = ENet6.Event;
using EventType = ENet6.EventType;
#if DEBUG_NETWORK_ISSUES
using System.Collections.Generic;
#endif

public class ENetClient : MessageHandler
{
    private Host enetHost;
    public Peer? serverPeer;
    
    private List<UpdatePlayersStatesPacketData> statesBuffer = new List<UpdatePlayersStatesPacketData>();
    private float statesBufferAdvancement;
    public event Action<UpdatePlayersStatesPacketData> OnPlayersStatesPacketApplied;

    /// <summary>
    /// ClientID received after connection, should be between 0 and 8, if it equals MAX_PLAYERS_NUMBER no connection yet 
    /// </summary>
    public uint ClientID { get; set; } = NetworkConstants.MAX_PLAYERS_NUMBER;
    
    public event Action OnClientDisconnected;

    private void OnApplicationQuit()
    {
        Debug.Log("Client Application Quit");
        if (serverPeer.HasValue)
        {
            Debug.Log("Disconnect Now");
            serverPeer.Value.DisconnectNow(0);
        }
        OnClientDisconnected = null;
        enetHost.Dispose();
        Library.Deinitialize();
        Debug.Log("Client stopped.");
    }
    
    public bool Connect(string addressString, string playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName) || playerName.Length >= UInt16.MaxValue) 
            return false;
        
        if (!Library.Initialize())
            throw new Exception("Failed to initialize ENet");
        
        Address address = new Address();
        if (!address.SetHost(AddressType.IPv6, addressString))
        {
            Debug.LogError("Failed to resolve \"" + addressString + "\"");
            return false;
        }

        Debug.Log("Connecting to " + address.GetIP());

        address.Port = NetworkConstants.NETWORK_PORT;

        // On recréé l'host à la connexion pour l'avoir en IPv4 / IPv6 selon l'adresse
        if (enetHost != null)
            enetHost.Dispose();

        void OnConnectionWithServer(PlayerInitSyncPacketData data)
        {
            OnPlayerInitSyncPacketReceived -= OnConnectionWithServer;
            ClientID = data.PlayerId;
            Debug.Log($"Client connected with {ClientID}");
            SendPacket(new PlayerNamePacketData()
            {
                PlayerID = ClientID,
                PlayerName = playerName,
            });
        }
        OnPlayerInitSyncPacketReceived += OnConnectionWithServer;
        
        OnUpdatePlayersStatesPacketReceived += UpdatePlayersStatesPacketReceived;
        
        enetHost = new Host();
        enetHost.Create(AddressType.Any,1, 0);
        serverPeer = enetHost.Connect(address, 0);

        
        // On laisse la connexion se faire pendant un maximum de 50 * 100ms = 5s
        for (uint i = 0; i < 50; ++i)
        {
            if (enetHost.Service(100, out Event evt) > 0)
            {
                // Nous avons un événement, la connexion a soit pu s'effectuer (ENET_EVENT_TYPE_CONNECT) soit échoué (ENET_EVENT_TYPE_DISCONNECT)
                switch (evt.Type)
                {
                    case EventType.Connect:
                        Debug.Log($"Connected to server !");
#if DEBUG_NETWORK_ISSUES
                        if (enetHost.IsSet)
                            enetHost.SetInterceptCallback(InterceptCallback);
#endif
                        return true;
                    default:
                        Debug.Log($"No connection to server with event type {evt.Type}");
                        return false;
                }
            }
        }
        if (serverPeer.Value.State != PeerState.Connected)
        {
            Debug.LogError("Connection to \"" + addressString + "\" failed");
            return false;
        }
        
        Debug.Log($"No connection to server due to 5s timeout.");
        return false;
    }

    public void NetworkTick(float deltaTime)
    {
        if (!serverPeer.HasValue || serverPeer.Value.State != PeerState.Connected) return;
        // Poll events
        while (enetHost.Service(0, out Event evt) > 0) // Poll for events
        {
            // Debug.Log("Event received of type : " + evt.Type);
            switch (evt.Type)
            {
                case EventType.Disconnect:
                    OnClientDisconnected?.Invoke();
                    serverPeer = null;
                    break;

                case EventType.Receive:
                {
#if DEBUG_NETWORK_ISSUES
                    if (!isDesynchronyzed)
                    {
                        if (debugPendingIncomingPackets.Count > 0 || debugPacketLag > 0)
                        {
                            float addedTime = Time.time + Math.Max(0, debugPacketLag + (UnityEngine.Random.value * 2 * debugPacketJitter) - debugPacketJitter) / 1000f;
                            debugPendingIncomingPackets.Add(new Tuple<float, Packet>(addedTime, evt.Packet));
                        }
                        else
                        {
                            HandleMessage(evt.Packet);
                        }
                    }
#else
                    HandleMessage(evt.Packet);
#endif
                    break;
                }
            }
        }
    }
    
    private void UpdatePlayersStatesPacketReceived(UpdatePlayersStatesPacketData data)
    {
        statesBuffer.Add(data);
    }
    
    public void ApplyStatesFromBuffer()
    {
        float advancement = 1.0f;
        if (statesBuffer.Count < NetworkConstants.TARGET_JITTER_BUFFER_SIZE)
            advancement -= (NetworkConstants.TARGET_JITTER_BUFFER_SIZE - statesBuffer.Count) * NetworkConstants.JITTER_BUFFER_ADVANCEMENT_STEP;
        else if (statesBuffer.Count > NetworkConstants.TARGET_JITTER_BUFFER_SIZE)
            advancement += (statesBuffer.Count - NetworkConstants.TARGET_JITTER_BUFFER_SIZE) * NetworkConstants.JITTER_BUFFER_ADVANCEMENT_STEP;

        // Debug.Log($"Player {ClientID} States buffer size : {statesBuffer.Count} ({advancement})");

        statesBufferAdvancement += advancement;
        if (statesBufferAdvancement < 1)
        {
            return;
        }
        if (statesBuffer.Count == 0)
        {
            statesBufferAdvancement -= 1.0f;
            return;
        }
        UpdatePlayersStatesPacketData data = statesBuffer[0];
        while (statesBufferAdvancement >= 1.0f)
        {
            if (statesBuffer.Count > 0)
            {
                data = statesBuffer[0];
                statesBuffer.RemoveAt(0);
            }
            statesBufferAdvancement -= 1.0f;
        }
        OnPlayersStatesPacketApplied?.Invoke(data);
    }

    public void SendPacket(SerializablePacketData serializablePacketData, PacketFlags packetFlags = PacketFlags.Reliable)
    {
#if DEBUG_NETWORK_ISSUES
        float addedTime = Time.time + Math.Max(0, debugPacketLag + (UnityEngine.Random.value * 2 * debugPacketJitter) - debugPacketJitter) / 1000f;
        debugPendingOutgoingPackets.Add(new Tuple<float, Packet>(addedTime, CoconUtils.BuildPacket(serializablePacketData, packetFlags)));
#else
        CoconUtils.SendPacket(serverPeer, serializablePacketData, packetFlags);
#endif
    }
    
#if DEBUG_NETWORK_ISSUES

    private void Update()
    {
        // Handle packets received after lag and jitter
        while (debugPendingIncomingPackets.Count > 0 && debugPendingIncomingPackets[0].Item1 <= Time.time)
        {
            if (!isDesynchronyzed)
            {
                HandleMessage(debugPendingIncomingPackets[0].Item2);
            }
            debugPendingIncomingPackets.RemoveAt(0);
        }
        
        // Send packets after lag and jitter
        while (debugPendingOutgoingPackets.Count > 0 && debugPendingOutgoingPackets[0].Item1 <= Time.time)
        {
            CoconUtils.SendPacket(serverPeer, debugPendingOutgoingPackets[0].Item2);
            debugPendingOutgoingPackets.RemoveAt(0);
        }
    }

    public enum NetworkIssueType
    {
        Desync,
        Lag,
        Jitter,
        Drop,
    }
    
    private bool isDesynchronyzed; // simule une désynchronisation totale entre le serveur et le client
    private int debugPacketLag; // le lag simulé du jeu (ms)
    private int debugPacketJitter; // le jitter additionnel simulé du jeu (ms)
    private static int debugPacketDrop; // le pourcentage de packet drop
    private List<Tuple<float, Packet>> debugPendingIncomingPackets = new List<Tuple<float, Packet>>(); // Les packets en attente de réception (et le temps d'attente)
    private List<Tuple<float, Packet>> debugPendingOutgoingPackets = new List<Tuple<float, Packet>>(); // Les packets en attente d'envoi (et le temps d'attente)

    public void UpdateNetworkIssue(NetworkIssueType issueType, bool isAdded = true)
    {
        switch (issueType)
        {
            case NetworkIssueType.Desync:
                isDesynchronyzed = !isDesynchronyzed;
                break;
            case NetworkIssueType.Lag:
                debugPacketLag = Math.Clamp(debugPacketLag + (isAdded ? 1 : -1) * NetworkConstants.LAG_INCREMENTAL_VALUE, 0, NetworkConstants.LAG_MAX_VALUE);
                break;
            case NetworkIssueType.Jitter:
                debugPacketJitter = Math.Clamp(debugPacketJitter + (isAdded ? 1 : -1) * NetworkConstants.JITTER_INCREMENTAL_VALUE, 0, NetworkConstants.JITTER_MAX_VALUE);
                break;
            case NetworkIssueType.Drop:
                debugPacketDrop = Math.Clamp(debugPacketDrop + (isAdded ? 1 : -1) * NetworkConstants.DROP_INCREMENTAL_VALUE, 0, NetworkConstants.DROP_MAX_VALUE);
                break;
        }
    }
    
    private static int InterceptCallback(ref Event @event, ref Address address1, IntPtr receiveddata, int receiveddatalength)
    {
        if (UnityEngine.Random.Range(0, 100) < debugPacketDrop)
            return 1; // Oupsie on a perdu un paquet

        return 0;
    }
    
    void OnGUI() {
        GUILayout.BeginArea(new Rect(10, 10, Screen.width, Screen.height));
        GUILayout.Label($"{nameof(isDesynchronyzed)} : {isDesynchronyzed}\n" +
                                    $"{nameof(debugPacketLag)} : {debugPacketLag}ms\n" +
                                    $"{nameof(debugPacketJitter)} : {debugPacketJitter}ms\n" +
                                    $"{nameof(debugPacketDrop)} : {debugPacketDrop}%");
        GUILayout.EndArea();
    }
#endif
}