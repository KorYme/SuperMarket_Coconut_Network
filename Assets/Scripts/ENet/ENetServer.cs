using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using ENet6;
using UnityEngine;
using Event = ENet6.Event;
using EventType = ENet6.EventType;
// Make sure ENet 6 is referenced in your Unity project.

public class ENetServer : MessageHandler
{
    public class ClientData
    {
        public uint PeerId { get; set; }
        public Peer Peer { get; set; }
    }
    
    public event Action<uint> OnClientConnected;
    public event Action<uint> OnClientDisconnected;
    
    private Dictionary<uint, ClientData> clientsData = new Dictionary<uint, ClientData>();
    
    private Host serverHost; // The ENet server host
    private bool isRunning;  // Flag to track the server status

    private void FixedUpdate()
    {
        if (isRunning)
        {
            PollEvents();
        }
    }

    private void OnDestroy()
    {
        StopServer();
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
        return isRunning;
    }
    
    private void StopServer()
    {
        if (isRunning)
        {
            serverHost.Dispose();
            Library.Deinitialize();
            isRunning = false;
            Debug.Log("Server stopped.");
        }
    }
    
    private void PollEvents()
    {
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
                    Debug.Log($"Received data on channel {netEvent.ChannelID} by peer {netEvent.Peer.ID}");
                    byte[] content = new byte[netEvent.Packet.Length];
                    Marshal.Copy(netEvent.Packet.Data, content, 0, netEvent.Packet.Length);
                    HandleMessage(content.ToList());
                    netEvent.Packet.Dispose(); // Free up the packet memory
                    break;

                default:
                    Debug.Log($"Other event received: {netEvent.Type}");
                    break;
            }
        }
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
            PeerId = clientPeer.ID, 
            Peer = clientPeer
        });
        OnClientConnected?.Invoke(clientPeer.ID);

        {
            PlayerConnectionPacketData data = new PlayerConnectionPacketData()
            {
                PlayerId = clientPeer.ID,
            };
            CoconUtils.SendPacket(clientPeer, data, PacketFlags.Reliable);
        }

        {
            SetPlayersPositionPacketData data = PlayersManager.Instance.GetCurrentPlayerPositionData();
            CoconUtils.SendPacket(clientPeer, data, PacketFlags.Reliable);
        }

        PlayerMovement playerMovement = PlayersManager.Instance.AddNewPlayer(clientPeer.ID);
        if (playerMovement)
        {
            PlayerSpawnPacketData data = new PlayerSpawnPacketData()
            {
                InitialPosition = new PlayerPositionPacketData()
                {
                    PlayerId = clientPeer.ID,
                    Position = new Vector2(playerMovement.transform.position.x, playerMovement.transform.position.z)
                }
            };
            foreach (var kvp in clientsData)
            {
                CoconUtils.SendPacket(kvp.Value.Peer, data);
            }
        }
    }
    
    private void OnClientDisconnection(Peer clientPeer)
    {
        Debug.Log($"Client disconnected: ID {clientPeer.ID}");
        clientsData.Remove(clientPeer.ID);
        OnClientDisconnected?.Invoke(clientPeer.ID);
    }

    public void SendPacketToAllPeers(SerializablePacketData serializablePacketData, PacketFlags packetFlags = PacketFlags.None)
    {
        foreach (var kvp in clientsData)
        {
            CoconUtils.SendPacket(kvp.Value.Peer, serializablePacketData, packetFlags);
        }
    }
}
