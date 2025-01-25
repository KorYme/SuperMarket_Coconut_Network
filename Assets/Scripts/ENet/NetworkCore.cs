using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using ENet6;
using UnityEngine;
using Event = ENet6.Event;
using EventType = ENet6.EventType;

public class NetworkCore : MonoBehaviour
{
    private Host enetHost;
    private Peer? serverPeer;
    public bool IsConnectedToServer { get; private set; }

    void Start()
    {
        if (!Library.Initialize())
            throw new Exception("Failed to initialize ENet");

        Connect("localhost");
    }
    private void OnApplicationQuit()
    {
        Library.Deinitialize();
    }
    
    public bool Connect(string addressString)
    {
        Address address = new Address();
        if (!address.SetHost(AddressType.IPv6, addressString))
        {
            Debug.LogError("failed to resolve \"" + addressString + "\"");
            return false;
        }

        Debug.Log("connecting to " + address.GetIP());

        address.Port = NetworkConstants.NETWORK_PORT;

        // On recréé l'host à la connexion pour l'avoir en IPv4 / IPv6 selon l'adresse
        if (enetHost != null)
            enetHost.Dispose();

        enetHost = new Host();
        enetHost.Create(AddressType.Any,1, 0);
        serverPeer = enetHost.Connect(address, 0);

        return true;
        //
        // // On laisse la connexion se faire pendant un maximum de 50 * 100ms = 5s
        // for (uint i = 0; i < 60; ++i)
        // {
        //     if (enetHost.Service(1000, out ENet6.Event evt) > 0)
        //     {
        //         switch (evt.Type)
        //         {
        //             case ENet6.EventType.Connect:
        //                 Debug.Log("Connected to server");
        //                 return true;
        //             default:
        //                 Debug.Log($"No connection to server with event type {evt.Type}");
        //                 return false;
        //         }
        //         // Nous avons un événement, la connexion a soit pu s'effectuer (ENET_EVENT_TYPE_CONNECT) soit échoué (ENET_EVENT_TYPE_DISCONNECT)
        //     }
        // }
        //
        // if (serverPeer.Value.State != PeerState.Connected)
        // {
        //     Debug.LogError("connection to \"" + addressString + "\" failed");
        //     return false;
        // }
        //
        // Debug.Log($"No connection to server due to 5s timeout.");
        // return false;
    }

    void FixedUpdate()
    {
        if (enetHost.Service(0, out Event evt) > 0)
        {
            do
            {
                switch (evt.Type)
                {
                    case EventType.None:
                        Debug.Log("?");
                        break;

                    case EventType.Connect:
                        Debug.Log("Connect");
                        IsConnectedToServer = true;
                        break;

                    case EventType.Disconnect:
                        Debug.Log("Disconnect");
                        IsConnectedToServer = false;
                        serverPeer = null;
                        break;

                    case EventType.Receive:
                        Debug.Log("Receive");
                        if (!IsConnectedToServer) break;
                        
                        byte[] content = new byte[evt.Packet.Length];
                        Marshal.Copy(evt.Packet.Data, content, 0, evt.Packet.Length);
                        HandleMessage(content.ToList());
                        evt.Packet.Dispose();
                        DebugStringPacketData debugStringPacketData = new DebugStringPacketData()
                        {
                            DebugString = $"I received my peerId",
                        };
                        Packet packet = CoconUtils.BuildPacket(debugStringPacketData);
                        serverPeer?.Send(0, ref packet);
                        break;

                    case EventType.Timeout:
                        Debug.Log("Timeout");
                        break;
                }
            }
            while (enetHost.CheckEvents(out evt) > 0);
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
