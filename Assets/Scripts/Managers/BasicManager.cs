using System;
using System.Collections.Generic;
using ENet6;
using UnityEngine;

public abstract class BasicManager : MonoBehaviour
{
    public static List<BasicManager> AllManagers = new List<BasicManager>();
    
    public event Action<SerializablePacketData, PacketFlags> OnPacketSend;
    
    protected virtual void Awake()
    {
        AllManagers.Add(this);
    }

    protected virtual void OnDestroy()
    {
        AllManagers.Remove(this);
        OnPacketSend = null;
    }

    protected void SendPacket(SerializablePacketData data, PacketFlags flags = PacketFlags.Reliable)
    {
        OnPacketSend?.Invoke(data, flags);
    }
}
