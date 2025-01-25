using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Enum used to determine what kind of packet we're sending
/// Can be casted as UInt16, so it allows 65 536 differents opcodes
/// Naming : S means it's sent by server, C means it's sent by client, and SC by both
/// </summary>
public enum OpCode : UInt16
{
    SC_DebugString = 0x0000,
    C_PlayerPositionPacket = 0x0001,
}

public abstract class SerializablePacketData
{
    public abstract OpCode OpCode { get; }

    public abstract void Serialize(List<byte> buffer);
    public abstract void Deserialize(List<byte> buffer, ref int offset);
}

public class DebugStringPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.SC_DebugString;

    public string DebugString { get; set; }
    
    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeString(buffer, DebugString);
    }

    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        DebugString = CoconUtils.DeserializeString(buffer, ref offset);
    }
}

public class PlayerPositionPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.C_PlayerPositionPacket;

    public Vector3 Position { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeVector3(buffer, Position);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Position = CoconUtils.DeserializeVector3(buffer, ref offset);
    }
}