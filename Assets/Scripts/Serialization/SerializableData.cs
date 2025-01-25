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
    S_ConnectionPlayersPositionPacket = 0x0002,
    C_PlayerInputsPacket = 0x0003,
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

public class PlayerInputPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.C_PlayerInputsPacket;
    public uint PlayerId { get; set; }
    public Vector2 Inputs { get; set; }
    public bool IsInteracting { get; set; }
    public bool IsAttacking { get; set; }
    public bool IsDashing { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeVector2(buffer, Inputs);
        Byte inputByte = 0;
        if (IsInteracting)
        {
            inputByte |= 1 << 0;
        }
        if (IsAttacking)
        {
            inputByte |= 1 << 1;
        }
        if (IsDashing)
        {
            inputByte |= 1 << 2;
        }
        inputByte |= (byte)((byte)PlayerId << 4);

        CoconUtils.SerializeByte(buffer, inputByte);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Inputs = CoconUtils.DeserializeVector3(buffer, ref offset);
        Byte inputByte = CoconUtils.DeserializeByte(buffer, ref offset);
        IsInteracting = (inputByte & (1 << 0)) != 0;
        IsAttacking = (inputByte & (1 << 1)) != 0;
        IsDashing = (inputByte & (1 << 2)) != 0;
        PlayerId = (uint)(inputByte >> 4);
    }
}

public class ConnectionPlayersPositionPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_ConnectionPlayersPositionPacket;

    public struct PlayerInitialPosition
    {
        public uint PlayerId { get; set; } // Between 0 and 15
        public Vector2 Position { get; set; }
    }
    
    // Can contain a maximum of 16 players
    public List<PlayerInitialPosition> InitialPositions { get; set; } = new List<PlayerInitialPosition>();

    public override void Serialize(List<byte> buffer)
    {
        byte numberOfPositions = (byte)InitialPositions.Count;
        CoconUtils.SerializeByte(buffer, numberOfPositions);
        for (int i = 0; i < numberOfPositions; i++)
        {
            CoconUtils.SerializeByte(buffer, (byte)InitialPositions[i].PlayerId);
            CoconUtils.SerializeVector2(buffer, InitialPositions[i].Position);
        }
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        byte numberOfPositions = CoconUtils.DeserializeByte(buffer, ref offset);
        InitialPositions = new List<PlayerInitialPosition>();
        for (int i = 0; i < numberOfPositions; i++)
        {
            InitialPositions.Add(new()
            {
                PlayerId = CoconUtils.DeserializeByte(buffer, ref offset),
                Position = CoconUtils.DeserializeVector2(buffer, ref offset)
            });
        }
    }
}