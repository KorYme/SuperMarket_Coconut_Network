using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using ENet6; // Make sure ENet 6 is referenced in your Unity project.
using UnityEngine;

public class ENetServer : MonoBehaviour
{
    private Host serverHost; // The ENet server host
    private bool isRunning;  // Flag to track the server status

    private void Start()
    {
        StartServer();
    }

    private void Update()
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

    private void StartServer()
    {
        if (!Library.Initialize())
        {
            Debug.LogError("Failed to initialize ENet.");
            return;
        }

        serverHost = new Host();

        Address address = Address.BuildAny(AddressType.IPv6);
        address.Port = NetworkConstants.NETWORK_PORT;

        try
        {
            Debug.Log("Attempting to create server host...");
            Debug.Log($"AddressType: {AddressType.IPv4}, Port: {address.Port}, PeerLimit: 16, ChannelLimit: 2");

            serverHost.Create(AddressType.Any, address, 16, 2, 0, 0); // Create a server with 16 peers and 2 channels
            isRunning = true;
            Debug.Log($"Server started on port {address.Port}.");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Failed to start the server: {ex.Message}");
            Library.Deinitialize();
        }
    }

    private void PollEvents()
    {
        ENet6.Event netEvent;
        while (serverHost.Service(0, out netEvent) > 0) // Poll for events
        {
            switch (netEvent.Type)
            {
                case ENet6.EventType.Connect:
                    Debug.Log($"Client connected: ID {netEvent.Peer.ID}");
                    DebugStringPacketData debugStringPacketData = new DebugStringPacketData()
                    {
                        DebugString = $"You're peer {netEvent.Peer.ID}",
                    };
                    Packet packet = CoconUtils.BuildPacket(debugStringPacketData);
                    netEvent.Peer.Send(0, ref packet);
                    break;

                case ENet6.EventType.Disconnect:
                    Debug.Log($"Client disconnected: ID {netEvent.Peer.ID}");
                    break;

                case ENet6.EventType.Receive:
                    Debug.Log($"Received data on channel {netEvent.ChannelID}");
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
    
    private void HandleMessage(List<byte> content)
    {
        int offset = 0;
        OpCode opCode = (OpCode)CoconUtils.DeserializeU16(content, ref offset);
        switch (opCode)
        {
            case OpCode.SC_DebugString:
                DebugStringPacketData debugStringPacketData = new();
                debugStringPacketData.Deserialize(content, ref offset);
                Debug.Log(debugStringPacketData.DebugString);
                break;
        }
    }
}
