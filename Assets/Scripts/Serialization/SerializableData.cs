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
    S_PlayerStatePacket = 0x0001,
    S_UpdatePlayersStatesPacket = 0x0002,
    C_PlayerInputsPacket = 0x0003,
    S_PlayersSpawnPacket = 0x0004,
    S_PlayerConnectionPacket = 0x0005,
    S_PlayerDisconnectionPacket = 0x0006,
    S_ItemSpawnPacket = 0x0007,
    S_ItemDepositPacket = 0x0008,
    S_AddItemToCashRegisterPacket = 0x0009,
    C_PlayerReadyPacket = 0x000A,
    S_ServerStateChangePacket = 0x000B,
    S_PlayerAttackPacket = 0x000C,
    C_PlayerNamePacket = 0x000D,
    S_ReadyPlayersCountPacket = 0x000E,
    S_LeaderboardPacket = 0x000F,
    S_PlaySoundPacket = 0x0010,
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

public class PlayerStatePacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayerStatePacket;

    // Can contain a maximum of 16 players
    public uint PlayerId { get; set; } // Between 0 and 15
    public Vector3 Position { get; set; }
    public Vector3 MoveDir { get; set; }
    public Quaternion Rotation { get; set; }
    public uint MaterialId { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeByte(buffer, (byte)PlayerId);
        CoconUtils.SerializeVector3(buffer, Position);
        CoconUtils.SerializeVector3(buffer, MoveDir);
        CoconUtils.SerializeQuaternion(buffer, Rotation);
        CoconUtils.SerializeByte(buffer, (byte)MaterialId);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        PlayerId = CoconUtils.DeserializeByte(buffer, ref offset);
        Position = CoconUtils.DeserializeVector3(buffer, ref offset);
        MoveDir = CoconUtils.DeserializeVector3(buffer, ref offset);
        Rotation = CoconUtils.DeserializeQuaternion(buffer, ref offset);
        MaterialId = CoconUtils.DeserializeByte(buffer, ref offset);
    }
}

public class UpdatePlayersStatesPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_UpdatePlayersStatesPacket;
    
    // Can contain a maximum of 16 players
    public List<PlayerStatePacketData> InitialStates { get; set; } = new List<PlayerStatePacketData>();

    public override void Serialize(List<byte> buffer)
    {
        byte numberOfStates = (byte)InitialStates.Count;
        CoconUtils.SerializeByte(buffer, numberOfStates);
        for (int i = 0; i < numberOfStates; i++)
        {
            InitialStates[i].Serialize(buffer);
        }
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        byte numberOfStates = CoconUtils.DeserializeByte(buffer, ref offset);
        InitialStates = new List<PlayerStatePacketData>();
        for (int i = 0; i < numberOfStates; i++)
        {
            PlayerStatePacketData statePacket = new PlayerStatePacketData();
            statePacket.Deserialize(buffer, ref offset);
            InitialStates.Add(statePacket);
        }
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
            inputByte |= 1 << 4;
        }
        if (IsAttacking)
        {
            inputByte |= 1 << 5;
        }
        if (IsDashing)
        {
            inputByte |= 1 << 6;
        }
        inputByte |= (byte)(PlayerId & 15);
        CoconUtils.SerializeByte(buffer, inputByte);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Inputs = CoconUtils.DeserializeVector2(buffer, ref offset);
        
        Byte inputByte = CoconUtils.DeserializeByte(buffer, ref offset);
        IsInteracting = (inputByte & (1 << 4)) != 0;
        IsAttacking = (inputByte & (1 << 5)) != 0;
        IsDashing = (inputByte & (1 << 6)) != 0;
        PlayerId = (uint)(inputByte & 15);
    }
}

public class PlayerSpawnPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayersSpawnPacket;
    
    public PlayerStatePacketData InitialState { get; set; }
    public string PlayerName { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        InitialState.Serialize(buffer);
        CoconUtils.SerializeString(buffer, PlayerName);
    }
    
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        PlayerStatePacketData statePacket = new PlayerStatePacketData();
        statePacket.Deserialize(buffer, ref offset);
        InitialState = statePacket;
        PlayerName = CoconUtils.DeserializeString(buffer, ref offset);
    }
}

public class PlayerConnectionPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayerConnectionPacket;
    
    public uint PlayerId { get; set; }
    public ServerStateType ServerStateType { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        Byte value = (byte)((byte)PlayerId << 4);
        value |= (byte)ServerStateType;
        CoconUtils.SerializeByte(buffer, value);
    }
    
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Byte value = CoconUtils.DeserializeByte(buffer, ref offset);
        PlayerId = (uint)(value >> 4);
        ServerStateType = (ServerStateType)(value & 15);
    }
}

public class PlayerDisconnectionPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayerDisconnectionPacket;
    
    public uint PlayerId { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeByte(buffer, (byte)PlayerId);
    }
    
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        PlayerId = CoconUtils.DeserializeByte(buffer, ref offset);
    }
}

public class ItemSpawnPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_ItemSpawnPacket;

    public uint PlayerId { get; set; }
    public ItemSpawner.ItemType ItemId { get; set; }
    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeByte(buffer, (byte)PlayerId);
        CoconUtils.SerializeByte(buffer, (byte)ItemId);
    }

    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        PlayerId = CoconUtils.DeserializeByte(buffer, ref offset);
        ItemId = (ItemSpawner.ItemType)CoconUtils.DeserializeByte(buffer, ref offset);
    }
}

public class ItemDepositPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_ItemDepositPacket;
    public uint PlayerId { get; set; }
    public bool IsItemCorrect { get; set; }
    public uint CashRegisterRemovedFromId { get; set; }
    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeByte(buffer, (byte)PlayerId);
        Byte boolByte = 0;
        if (IsItemCorrect)
        {
            boolByte |= 1 << 0;
        }
        CoconUtils.SerializeByte(buffer, boolByte);
        CoconUtils.SerializeByte(buffer, (byte)CashRegisterRemovedFromId);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        PlayerId = CoconUtils.DeserializeByte(buffer, ref offset);
        Byte boolByte = CoconUtils.DeserializeByte(buffer, ref offset);
        IsItemCorrect = (boolByte & (1 << 0)) != 0;
        CashRegisterRemovedFromId = CoconUtils.DeserializeByte(buffer, ref offset);
    }
}

public class AddItemToCashRegisterPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_AddItemToCashRegisterPacket;
    public uint CashRegisterId { get; set; }
    public ItemSpawner.ItemType ItemId { get; set; }
    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeByte(buffer, (byte)CashRegisterId);
        CoconUtils.SerializeByte(buffer, (byte)ItemId);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        CashRegisterId = CoconUtils.DeserializeByte(buffer, ref offset);
        ItemId = (ItemSpawner.ItemType)CoconUtils.DeserializeByte(buffer, ref offset);
    }
}

public class PlayerReadyPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.C_PlayerReadyPacket;
    
    public uint PlayerId { get; set; }
    public bool IsReady { get; set; }
    
    public override void Serialize(List<byte> buffer)
    {
        Byte value = (byte)((byte)PlayerId << 4);
        if (IsReady)
            value |= 1 << 3;
        CoconUtils.SerializeByte(buffer, value);
    }
    
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Byte value = CoconUtils.DeserializeByte(buffer, ref offset);
        PlayerId = (uint)(value >> 4);
        IsReady = (value & (1 << 3)) != 0;
    }
}

public class ServerStateChangePacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_ServerStateChangePacket;
    
    public ServerStateType PreviousServerState { get; set; }
    
    public ServerStateType CurrentServerState { get; set; }
    
    public override void Serialize(List<byte> buffer)
    {
        Byte value = (byte)((byte)PreviousServerState << 4);
        value |= (byte)CurrentServerState;
        CoconUtils.SerializeByte(buffer, value);
    }
    
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Byte value = CoconUtils.DeserializeByte(buffer, ref offset);
        PreviousServerState = (ServerStateType)(value >> 4);
        CurrentServerState = (ServerStateType)(value & 15);
    }
}

public class PlayerAttackPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayerAttackPacket;

    public uint AttackingPlayerId { get; set; }
    public uint AttackedPlayerId { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeByte(buffer, (byte)AttackingPlayerId);
        CoconUtils.SerializeByte(buffer, (byte)AttackedPlayerId);
    }

    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        AttackingPlayerId = CoconUtils.DeserializeByte(buffer, ref offset);
        AttackedPlayerId = CoconUtils.DeserializeByte(buffer, ref offset);
    }
}

public class PlayerNamePacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.C_PlayerNamePacket;

    public uint PlayerID { get; set; }
    public string PlayerName { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeByte(buffer, (byte)PlayerID);
        CoconUtils.SerializeString(buffer, PlayerName);
    }

    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        PlayerID = CoconUtils.DeserializeByte(buffer, ref offset);
        PlayerName = CoconUtils.DeserializeString(buffer, ref offset);
    }
}

public class ReadyPlayersCountPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_ReadyPlayersCountPacket;
    public uint NumberOfPlayers { get; set; }
    public uint NumberOfReadyPlayers { get; set; }
    public override void Serialize(List<byte> buffer)
    {
        // 4 bits for the number of players, 4 bits for the number of ready players
        Byte value = (byte)((byte)NumberOfPlayers << 4);
        value |= (byte)NumberOfReadyPlayers;
        CoconUtils.SerializeByte(buffer, value);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Byte value = CoconUtils.DeserializeByte(buffer, ref offset);
        NumberOfPlayers = (uint)(value >> 4);
        NumberOfReadyPlayers = (uint)(value & 15);
    }
}

public class LeaderboardData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_LeaderboardPacket;

    public class PlayerScoreData
    {
        public string PlayerName { get; set; }
        public int PlayerScore { get; set; }
    }
    
    public List<PlayerScoreData> PlayerScores { get; set; } = new List<PlayerScoreData>();

    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeByte(buffer, (byte)PlayerScores.Count);
        for (int i = 0; i < PlayerScores.Count; i++)
        {
            CoconUtils.SerializePlayerScoreData(buffer, PlayerScores[i]);
        }
    }

    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        uint count = CoconUtils.DeserializeByte(buffer, ref offset);
        PlayerScores = new List<PlayerScoreData>();
        for (int i = 0; i < count; i++)
        {
            PlayerScores.Add(CoconUtils.DeserializePlayerScoreData(buffer, ref offset));
        }
    }
}

public class PlaySoundPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlaySoundPacket;
    public SoundManager.SoundType SoundType { get; set; }
    public bool ShouldStopOtherSounds { get; set; }
    public bool ShouldLoop { get; set; }
    public override void Serialize(List<byte> buffer)
    {
        Byte value = (byte)((byte)SoundType << 4);
        if (ShouldStopOtherSounds)
            value |= 1 << 3;
        if (ShouldLoop)
            value |= 1 << 2;
        CoconUtils.SerializeByte(buffer, value);

    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Byte value = CoconUtils.DeserializeByte(buffer, ref offset);
        SoundType = (SoundManager.SoundType)(uint)(value >> 4);
        ShouldStopOtherSounds = (value & (1 << 3)) != 0;
        ShouldLoop = (value & (1 << 2)) != 0;
    }
}