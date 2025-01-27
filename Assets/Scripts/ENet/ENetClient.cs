using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ENet6;
using Debug = UnityEngine.Debug;
using Event = ENet6.Event;
using EventType = ENet6.EventType;

public class ENetClient : MessageHandler
{
    private Host enetHost;
    public Peer? serverPeer;

    /// <summary>
    /// ClientID received after connection, should be between 0 and 15, if it equals MAX_PLAYERS_NUMBER no connection yet 
    /// </summary>
    public uint ClientID { get; set; } = NetworkConstants.MAX_PLAYERS_NUMBER;
    
    public event Action OnClientConnected;
    public event Action OnClientDisconnected;

    private void OnApplicationQuit()
    {
        Debug.Log("Client Application Quit");
        if (serverPeer.HasValue)
        {
            Debug.Log("Disconnect Now");
            serverPeer.Value.DisconnectNow(0);
        }
        enetHost?.Dispose();
        Library.Deinitialize();
        Debug.Log("Client stopped.");
    }
    
    public bool Connect(string addressString)
    {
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

        void OnConnectionWithServer(PlayerConnectionPacketData data)
        {
            OnPlayerConnectPacketReceived -= OnConnectionWithServer;
            ClientID = data.PlayerId;
        }
        OnPlayerConnectPacketReceived += OnConnectionWithServer;
        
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
                        OnClientConnected?.Invoke();
                        return true;
                    default:
                        OnPlayerConnectPacketReceived -= OnConnectionWithServer;
                        Debug.Log($"No connection to server with event type {evt.Type}");
                        return false;
                }
            }
        }
        OnPlayerConnectPacketReceived -= OnConnectionWithServer;
        
        if (serverPeer.Value.State != PeerState.Connected)
        {
            Debug.LogError("Connection to \"" + addressString + "\" failed");
            return false;
        }
        
        Debug.Log($"No connection to server due to 5s timeout.");
        return false;
    }

    public void PollEvents()
    {
        if (!serverPeer.HasValue || serverPeer.Value.State != PeerState.Connected) return;
        while (enetHost.Service(0, out Event evt) > 0) // Poll for events
        {
            Debug.Log("Event received of type : " + evt.Type);
            switch (evt.Type)
            {
                case EventType.Disconnect:
                    OnClientDisconnected?.Invoke();
                    serverPeer = null;
                    break;

                case EventType.Receive:
                    byte[] content = new byte[evt.Packet.Length];
                    Marshal.Copy(evt.Packet.Data, content, 0, evt.Packet.Length);
                    HandleMessage(content.ToList());
                    evt.Packet.Dispose(); // Free up the packet memory
                    break;
            }
        }
    }

    public void SendPacket(SerializablePacketData serializablePacketData, PacketFlags packetFlags = PacketFlags.None)
    {
        CoconUtils.SendPacket(serverPeer, serializablePacketData, packetFlags);
    }
}