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
    // Can be sent by both part
    SC_DebugStringPacket = 0x0000,
    
    // Sent by client part
    C_PlayerNamePacket = 0x0100,
    C_PlayerReadyPacket = 0x0101,
    C_PlayerInputsPacket = 0x0102,
    
    // Sent by server part
    S_PlayerInitSyncPacket = 0x0200,
    S_PlayerConnectionPacket = 0x0201,
    S_PlayerDisconnectionPacket = 0x0202,
    S_ServerStateChangePacket = 0x0203,
    S_PlayersReadyCountPacket = 0x0204,
    S_PlayerSpawnPacket = 0x0205,
    S_PlayerStatePacket = 0x0206,
    S_UpdatePlayersStatesPacket = 0x0207,
    S_AddItemToCashRegisterPacket = 0x0208,
    S_AddItemToPlayerPacket = 0x0209,
    S_ItemDepositPacket = 0x020A,
    S_PlayerAttackPacket = 0x020B,
    S_LeaderboardPacket = 0x020C,
}

public abstract class SerializablePacketData
{
    public abstract OpCode OpCode { get; }

    public abstract void Serialize(List<byte> buffer);
    public abstract void Deserialize(List<byte> buffer, ref int offset);
}

#region SHARED_PACKETS

/// <summary>
/// Simple debug packet with a string
/// <value>OpCode => SC_DebugString</value>
/// </summary>
public class DebugStringPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.SC_DebugStringPacket;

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

#endregion

#region FROM_CLIENT_PACKETS

/// <summary>
/// Packet sent by a client after connection to set up its name
/// <value>OpCode => C_PlayerNamePacket</value>
/// </summary>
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

/// <summary>
/// Packet sent by a client when it clicks on the "Ready" button
/// <value>OpCode => C_PlayerReadyPacket</value>
/// </summary>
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

/// <summary>
/// Packet sent by a client with all its inputs
/// <value>OpCode => C_PlayerInputsPacket</value>
/// </summary>
public class PlayerInputPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.C_PlayerInputsPacket;
    public uint PlayerId { get; set; }
    public Vector2 Inputs { get; set; }
    public bool IsInteracting { get; set; }
    public bool IsAttacking { get; set; }
    public bool IsDashing { get; set; }
    public uint InputIndex { get; set; }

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
        CoconUtils.SerializeU32(buffer, InputIndex);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Inputs = CoconUtils.DeserializeVector2(buffer, ref offset);
        
        Byte inputByte = CoconUtils.DeserializeByte(buffer, ref offset);
        IsInteracting = (inputByte & (1 << 4)) != 0;
        IsAttacking = (inputByte & (1 << 5)) != 0;
        IsDashing = (inputByte & (1 << 6)) != 0;
        PlayerId = (uint)(inputByte & 15);
        InputIndex = CoconUtils.DeserializeU32(buffer, ref offset);
    }
}

#endregion

#region FROM_SERVER_PACKETS

/// <summary>
/// Packet sent after a client has been connected to server to give its playerId and other data to sync it with server state
/// <value>OpCode => S_PlayerInitSyncPacket</value>
/// </summary>
public class PlayerInitSyncPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayerInitSyncPacket;
    
    public uint PlayerId { get; set; }
    public ServerStateType ServerStateType { get; set; }
    public List<PlayerSpawnPacketData> PlayersSpawnData { get; set; } = new List<PlayerSpawnPacketData>();
    public ReadyPlayersCountPacketData ReadyPlayersCount { get; set; } = new ReadyPlayersCountPacketData();
    public LeaderboardPacketData Leaderboard { get; set; } = new LeaderboardPacketData();
    

    public override void Serialize(List<byte> buffer)
    {
        Byte value = (byte)((byte)PlayerId << 4);
        value |= (byte)ServerStateType;
        CoconUtils.SerializeByte(buffer, value);
        CoconUtils.SerializeByte(buffer, (byte)PlayersSpawnData.Count);
        foreach (PlayerSpawnPacketData player in PlayersSpawnData)
        {
            player.Serialize(buffer);
        }
        ReadyPlayersCount.Serialize(buffer);
        Leaderboard.Serialize(buffer);
    }
    
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Byte value = CoconUtils.DeserializeByte(buffer, ref offset);
        PlayerId = (uint)(value >> 4);
        ServerStateType = (ServerStateType)(value & 15);
        byte count = CoconUtils.DeserializeByte(buffer, ref offset);
        for (int i = 0; i < count; i++)
        {
            PlayerSpawnPacketData spawnPacket = new PlayerSpawnPacketData();
            spawnPacket.Deserialize(buffer, ref offset);
            PlayersSpawnData.Add(spawnPacket);
        }
        ReadyPlayersCount.Deserialize(buffer, ref offset);
        Leaderboard.Deserialize(buffer, ref offset);
    }
}

/// <summary>
/// Packet sent to all clients when an other client connected to server
/// <value>OpCode => S_PlayerConnectionPacket</value>
/// </summary>
public class PlayerConnectionPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayerConnectionPacket;
    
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

/// <summary>
/// Packet sent to all clients when an other client disconnected from server
/// <value>OpCode => S_PlayerDisconnectionPacket</value>
/// </summary>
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

/// <summary>
/// Packet sent to all clients when the server enters a new state
/// <value>OpCode => S_ServerStateChangePacket</value>
/// </summary>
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

/// <summary>
/// Packet sent to all clients when a client clicks on the "Ready" button
/// <value>OpCode => S_PlayersReadyCountPacket</value>
/// </summary>
public class ReadyPlayersCountPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayersReadyCountPacket;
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

/// <summary>
/// Packet sent to all clients used to spawn a new player on client side with its initial state
/// <value>OpCode => S_PlayersSpawnPacket</value>
/// </summary>
public class PlayerSpawnPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayerSpawnPacket;
    
    public string PlayerName { get; set; }
    public int MaterialId { get; set; }
    public PlayerStatePacketData InitialState { get; set; } = new PlayerStatePacketData();

    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeString(buffer, PlayerName);
        CoconUtils.SerializeByte(buffer, (byte)MaterialId);
        InitialState.Serialize(buffer);
    }
    
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        PlayerName = CoconUtils.DeserializeString(buffer, ref offset);
        MaterialId = CoconUtils.DeserializeByte(buffer, ref offset);
        InitialState.Deserialize(buffer, ref offset);
    }
}

/// <summary>
/// Packet sent with all state data for a single player
/// <value>OpCode => S_PlayerStatePacket</value>
/// </summary>
public class PlayerStatePacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayerStatePacket;

    // Can contain a maximum of 16 players
    public uint PlayerId { get; set; } // Between 0 and 15
    public Vector3 Position { get; set; } // Can be optimized with a Vector2
    public Vector3 MoveDir { get; set; } // Can be optimized with a Vector2 or even 4 bits
    public Quaternion Rotation { get; set; } // Could be removed and recompute client side
    public uint InputIndex { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        CoconUtils.SerializeByte(buffer, (byte)PlayerId);
        CoconUtils.SerializeVector3(buffer, Position);
        CoconUtils.SerializeVector3(buffer, MoveDir);
        CoconUtils.SerializeQuaternion(buffer, Rotation);
        CoconUtils.SerializeU32(buffer, InputIndex);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        PlayerId = CoconUtils.DeserializeByte(buffer, ref offset);
        Position = CoconUtils.DeserializeVector3(buffer, ref offset);
        MoveDir = CoconUtils.DeserializeVector3(buffer, ref offset);
        Rotation = CoconUtils.DeserializeQuaternion(buffer, ref offset);
        InputIndex = CoconUtils.DeserializeU32(buffer, ref offset);
    }

    public bool Compare(PlayerStatePacketData other, float errorMargin = NetworkConstants.MAX_PREDICTION_ERROR)
    {
        return Position.x - other.Position.x <= errorMargin
            && Position.y - other.Position.y <= errorMargin
            && Position.z - other.Position.z <= errorMargin
            && Rotation.x - other.Rotation.x <= errorMargin
            && Rotation.y - other.Rotation.y <= errorMargin
            && Rotation.z - other.Rotation.z <= errorMargin;
    }
}

/// <summary>
/// Packet sent to all clients with state data for all players
/// <value>OpCode => S_UpdatePlayersStatesPacket</value>
/// </summary>
public class UpdatePlayersStatesPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_UpdatePlayersStatesPacket;
    
    // Can contain a maximum of 16 players
    public List<PlayerStatePacketData> States { get; set; } = new List<PlayerStatePacketData>();

    public override void Serialize(List<byte> buffer)
    {
        byte numberOfStates = (byte)States.Count;
        CoconUtils.SerializeByte(buffer, numberOfStates);
        for (int i = 0; i < numberOfStates; i++)
        {
            States[i].Serialize(buffer);
        }
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        byte numberOfStates = CoconUtils.DeserializeByte(buffer, ref offset);
        States = new List<PlayerStatePacketData>();
        for (int i = 0; i < numberOfStates; i++)
        {
            PlayerStatePacketData statePacket = new PlayerStatePacketData();
            statePacket.Deserialize(buffer, ref offset);
            States.Add(statePacket);
        }
    }
}

/// <summary>
/// Packet sent to all clients when an item spawns on a cashregister
/// <value>OpCode => S_AddItemToCashRegisterPacket</value>
/// </summary>
public class AddItemToCashRegisterPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_AddItemToCashRegisterPacket;
    public uint CashRegisterId { get; set; }
    public ItemSpawner.ItemType ItemId { get; set; }
    public override void Serialize(List<byte> buffer)
    {
        Byte value = (byte)(CashRegisterId << 5);
        value |= (byte)ItemId;
        CoconUtils.SerializeByte(buffer, value);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Byte value = CoconUtils.DeserializeByte(buffer, ref offset);
        CashRegisterId = (uint)(value >> 5);
        ItemId = (ItemSpawner.ItemType)(value & 31);
    }
}

/// <summary>
/// Packet sent to all clients when a player has taken an item on a stand
/// <value>OpCode => S_AddItemToPlayerPacket</value>
/// </summary>
public class AddItemToPlayerPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_AddItemToPlayerPacket;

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

/// <summary>
/// Packet sent to all clients when a player deliver an item to a cashregister
/// <value>OpCode => S_ItemDepositPacket</value>
/// </summary>
public class ItemDepositPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_ItemDepositPacket;
    public uint PlayerId { get; set; }
    public bool IsItemCorrect { get; set; }
    public uint CashRegisterRemovedFromId { get; set; }
    public override void Serialize(List<byte> buffer)
    {
        Byte boolByte = (byte)PlayerId;
        if (IsItemCorrect)
        {
            boolByte |= 1 << 4;
        }
        CoconUtils.SerializeByte(buffer, boolByte);
        CoconUtils.SerializeByte(buffer, (byte)CashRegisterRemovedFromId);
    }
    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Byte boolByte = CoconUtils.DeserializeByte(buffer, ref offset);
        PlayerId = (uint)(boolByte & 15);
        IsItemCorrect = (boolByte & (1 << 4)) != 0;
        CashRegisterRemovedFromId = CoconUtils.DeserializeByte(buffer, ref offset);
    }
}

/// <summary>
/// Packet sent to all clients when a players attacks an other player, making them switch items
/// <value>OpCode => S_PlayerAttackPacket</value>
/// </summary>
public class PlayerAttackPacketData : SerializablePacketData
{
    public override OpCode OpCode => OpCode.S_PlayerAttackPacket;

    public uint AttackingPlayerId { get; set; }
    public uint AttackedPlayerId { get; set; }

    public override void Serialize(List<byte> buffer)
    {
        Byte value = (byte)(AttackingPlayerId << 4);
        value |= (byte)AttackedPlayerId;
        CoconUtils.SerializeByte(buffer, value);
    }

    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        Byte value = CoconUtils.DeserializeByte(buffer, ref offset);
        AttackingPlayerId = (uint)(value >> 4);
        AttackedPlayerId = (uint)(value & 15);
    }
}

/// <summary>
/// Packet sent to all clients with all the score of the just finished game
/// <value>OpCode => S_LeaderboardPacket</value>
/// </summary>
public class LeaderboardPacketData : SerializablePacketData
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
            CoconUtils.SerializeI32(buffer, PlayerScores[i].PlayerScore);
            CoconUtils.SerializeString(buffer, PlayerScores[i].PlayerName);
        }
    }

    public override void Deserialize(List<byte> buffer, ref int offset)
    {
        uint count = CoconUtils.DeserializeByte(buffer, ref offset);
        PlayerScores = new List<PlayerScoreData>();
        for (int i = 0; i < count; i++)
        {
            PlayerScores.Add(new PlayerScoreData()
            {
                PlayerScore = CoconUtils.DeserializeI32(buffer, ref offset),
                PlayerName = CoconUtils.DeserializeString(buffer, ref offset),
            });
        }
    }
}

#endregion