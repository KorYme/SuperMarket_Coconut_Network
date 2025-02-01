using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public class MessageHandler : MonoBehaviour
{
    public event Action<DebugStringPacketData> OnDebugStringPacketReceived;
    public event Action<PlayerNamePacketData> OnPlayerNamePacketReceived;
    public event Action<PlayerReadyPacketData> OnPlayerReadyPacketReceived;
    public event Action<PlayerInputPacketData> OnPlayerInputPacketReceived;
    public event Action<PlayerInitSyncPacketData> OnPlayerInitSyncPacketReceived;
    public event Action<PlayerConnectionPacketData> OnPlayerConnectionPacketReceived;
    public event Action<PlayerDisconnectionPacketData> OnPlayerDisconnectionPacketReceived;
    public event Action<ServerStateChangePacketData> OnServerStateChangePacketReceived;
    public event Action<ReadyPlayersCountPacketData> OnReadyPlayersCountPacketReceived;
    public event Action<PlayerSpawnPacketData> OnPlayerSpawnPacketReceived;
    public event Action<PlayerStatePacketData> OnPlayerStatePacketReceived;
    public event Action<UpdatePlayersStatesPacketData> OnUpdatePlayersStatesPacketReceived;
    public event Action<AddItemToCashRegisterPacketData> OnAddItemToCashRegisterPacketReceived;
    public event Action<AddItemToPlayerPacketData> OnAddItemToPlayerPacketReceived;
    public event Action<ItemDepositPacketData> OnItemDepositPacketReceived;
    public event Action<PlayerAttackPacketData> OnPlayerAttackPacketReceived;
    public event Action<LeaderboardPacketData> OnLeaderboardPacketReceived;

    protected virtual void OnDestroy()
    {
        OnDebugStringPacketReceived = null;
        OnPlayerNamePacketReceived = null;
        OnPlayerReadyPacketReceived = null;
        OnPlayerInputPacketReceived = null;
        OnPlayerInitSyncPacketReceived = null;
        OnPlayerConnectionPacketReceived = null;
        OnPlayerDisconnectionPacketReceived = null;
        OnServerStateChangePacketReceived = null;
        OnReadyPlayersCountPacketReceived = null;
        OnPlayerSpawnPacketReceived = null;
        OnPlayerStatePacketReceived = null;
        OnUpdatePlayersStatesPacketReceived = null;
        OnAddItemToCashRegisterPacketReceived = null;
        OnAddItemToPlayerPacketReceived = null;
        OnItemDepositPacketReceived = null;
        OnPlayerAttackPacketReceived = null;
        OnLeaderboardPacketReceived = null;
    }
    
    protected void HandleMessage(ENet6.Packet packet)
    {
        // Turn packet content into List<byte> for deserialization
        byte[] byteArray = new byte[packet.Length];
        Marshal.Copy(packet.Data, byteArray, 0, packet.Length);
        List<byte> content = byteArray.ToList();
        
        // Read Packet content 
        int offset = 0;
        OpCode opCode = (OpCode)CoconUtils.DeserializeU16(content, ref offset);
        // Debug.Log("Handling message with opcode : " + opCode);
        switch (opCode)
        {
            case OpCode.SC_DebugStringPacket:
            {
                OnPackageReceived(content, ref offset, OnDebugStringPacketReceived);
                break;
            }
            case OpCode.C_PlayerNamePacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerNamePacketReceived);
                break;
            }
            case OpCode.C_PlayerReadyPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerReadyPacketReceived);
                break;
            }
            case OpCode.C_PlayerInputsPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerInputPacketReceived);
                break;
            }
            case OpCode.S_PlayerInitSyncPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerInitSyncPacketReceived);
                break;
            }
            case OpCode.S_PlayerConnectionPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerConnectionPacketReceived);
                break;
            }
            case OpCode.S_PlayerDisconnectionPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerDisconnectionPacketReceived);
                break;
            }
            case OpCode.S_ServerStateChangePacket:
            {
                OnPackageReceived(content, ref offset, OnServerStateChangePacketReceived);
                break;
            }
            case OpCode.S_ReadyPlayersCountPacket:
            {
                OnPackageReceived(content, ref offset, OnReadyPlayersCountPacketReceived);
                break;
            }
            case OpCode.S_PlayerSpawnPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerSpawnPacketReceived);
                break;
            }
            case OpCode.S_PlayerStatePacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerStatePacketReceived);
                break;
            }
            case OpCode.S_UpdatePlayersStatesPacket:
            {
                OnPackageReceived(content, ref offset, OnUpdatePlayersStatesPacketReceived);
                break;
            }
            case OpCode.S_AddItemToCashRegisterPacket:
            {
                OnPackageReceived(content, ref offset, OnAddItemToCashRegisterPacketReceived);
                break;
            }
            case OpCode.S_AddItemToPlayerPacket:
            {
                OnPackageReceived(content, ref offset, OnAddItemToPlayerPacketReceived);
                break;
            }
            case OpCode.S_ItemDepositPacket:
            {
                OnPackageReceived(content, ref offset, OnItemDepositPacketReceived);
                break;
            }
            case OpCode.S_PlayerAttackPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerAttackPacketReceived);
                break;
            }
            case OpCode.S_LeaderboardPacket:
            {
                OnPackageReceived(content, ref offset, OnLeaderboardPacketReceived);
                break;
            }
        }
        packet.Dispose(); // Free up the packet memory
    }

    private void OnPackageReceived<T>(List<byte> content, ref int offset, Action<T> callback) where T : SerializablePacketData, new()
    {
        T packetData = new();
        packetData.Deserialize(content, ref offset);
        callback?.Invoke(packetData);
    }
}
