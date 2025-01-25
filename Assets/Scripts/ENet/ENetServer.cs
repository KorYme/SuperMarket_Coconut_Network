using System; // Make sure ENet 6 is referenced in your Unity project.
using ENet6;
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

        Address address = ENet6.Address.BuildAny(AddressType.IPv4);
        address.Port = NetworkConstants.NETWORK_PORT; // Set the port to 9947

        try
        {
            Debug.Log("Attempting to create server host...");
            Debug.Log($"AddressType: {AddressType.IPv4}, Port: {address.Port}, PeerLimit: 16, ChannelLimit: 2");

            serverHost.Create(AddressType.IPv4, address, 16, 2, 0, 0); // Create a server with 16 peers and 2 channels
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
                    break;

                case ENet6.EventType.Disconnect:
                    Debug.Log($"Client disconnected: ID {netEvent.Peer.ID}");
                    break;

                case ENet6.EventType.Receive:
                    Debug.Log($"Received data on channel {netEvent.ChannelID}");
                    netEvent.Packet.Dispose(); // Free up the packet memory
                    break;

                default:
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
}
