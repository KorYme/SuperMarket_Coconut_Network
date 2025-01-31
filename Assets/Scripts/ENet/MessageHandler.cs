using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public class MessageHandler : MonoBehaviour
{
    public event Action<DebugStringPacketData> OnDebugStringPacketReceived;
    public event Action<PlayerStatePacketData> OnPlayerStatePacketReceived;
    public event Action<UpdatePlayersStatesPacketData> OnUpdatePlayersPositionPacketReceived;
    public event Action<PlayerInputPacketData> OnPlayerInputPacketReceived;
    public event Action<PlayerSpawnPacketData> OnPlayerSpawnPacketReceived;
    public event Action<PlayerConnectionPacketData> OnPlayerConnectPacketReceived;
    public event Action<PlayerDisconnectionPacketData> OnPlayerDisconnectPacketReceived;
    public event Action<ItemSpawnPacketData> OnItemSpawnPacketReceived;
    public event Action<ItemDepositPacketData> OnItemDepositPacketReceived;
    public event Action<AddItemToCashRegisterPacketData> OnAddItemToCashRegisterPacketReceived;
    public event Action<PlayerReadyPacketData> OnPlayerReadyPacketReceived;
    public event Action<ServerStateChangePacketData> OnServerStateChangePacketReceived;
    public event Action<PlayerAttackPacketData> OnPlayerAttackPacketReceived;
    public event Action<PlayerNamePacketData> OnPlayerNamePacketReceived;
    public event Action<ReadyPlayersCountPacketData> OnReadyPlayersCountPacketReceived;
    public event Action<LeaderboardData> OnLeaderboardPacketReceived;
    public event Action<PlaySoundPacketData> OnPlaySoundPacketReceived;

    protected virtual void OnDestroy()
    {
        OnDebugStringPacketReceived = null;
        OnPlayerStatePacketReceived = null;
        OnUpdatePlayersPositionPacketReceived = null;
        OnPlayerInputPacketReceived = null;
        OnPlayerSpawnPacketReceived = null;
        OnPlayerConnectPacketReceived = null;
        OnPlayerDisconnectPacketReceived = null;
        OnItemSpawnPacketReceived = null;
        OnItemDepositPacketReceived = null;
        OnAddItemToCashRegisterPacketReceived = null;
        OnPlayerReadyPacketReceived = null;
        OnServerStateChangePacketReceived = null;
        OnPlayerAttackPacketReceived = null;
        OnPlayerNamePacketReceived = null;
        OnReadyPlayersCountPacketReceived = null;
        OnLeaderboardPacketReceived = null;
        OnPlaySoundPacketReceived = null;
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
            case OpCode.SC_DebugString:
            {
                OnPackageReceived(content, ref offset, OnDebugStringPacketReceived);
                break;
            }
            case OpCode.S_PlayerStatePacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerStatePacketReceived);
                break;
            }
            case OpCode.S_UpdatePlayersStatesPacket:
            {
                OnPackageReceived(content, ref offset, OnUpdatePlayersPositionPacketReceived);
                break;
            }
            case OpCode.C_PlayerInputsPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerInputPacketReceived);
                break;
            }
            case OpCode.S_PlayersSpawnPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerSpawnPacketReceived);
                break;
            }
            case OpCode.S_PlayerConnectionPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerConnectPacketReceived);
                break;
            }
            case OpCode.S_PlayerDisconnectionPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerDisconnectPacketReceived);
                break;
            }
            case OpCode.S_ItemSpawnPacket:
            {
                OnPackageReceived(content, ref offset, OnItemSpawnPacketReceived);
                break;
            }
            case OpCode.S_ItemDepositPacket:
            {
                OnPackageReceived(content, ref offset, OnItemDepositPacketReceived);
                break;
            }
            case OpCode.S_AddItemToCashRegisterPacket:
            {
                OnPackageReceived(content, ref offset, OnAddItemToCashRegisterPacketReceived);
                break;
            }
            case OpCode.C_PlayerReadyPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerReadyPacketReceived);
                break;
            }
            case OpCode.S_ServerStateChangePacket:
            {
                OnPackageReceived(content, ref offset, OnServerStateChangePacketReceived);
                break;
            }
            case OpCode.S_PlayerAttackPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerAttackPacketReceived);
                break;
            }
            case OpCode.C_PlayerNamePacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerNamePacketReceived);
                break;
            }
            case OpCode.S_ReadyPlayersCountPacket:
            {
                OnPackageReceived(content, ref offset, OnReadyPlayersCountPacketReceived);
                break;
            }
            case OpCode.S_LeaderboardPacket:
            {
                OnPackageReceived(content, ref offset, OnLeaderboardPacketReceived);
                break;
            }
            case OpCode.S_PlaySoundPacket:
            {
                OnPackageReceived(content, ref offset, OnPlaySoundPacketReceived);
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
