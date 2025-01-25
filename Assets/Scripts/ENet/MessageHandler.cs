using System;
using System.Collections.Generic;
using UnityEngine;

public class MessageHandler : MonoBehaviour
{
    public event Action<DebugStringPacketData> OnDebugStringPacketReceived;
    public event Action<PlayerPositionPacketData> OnPlayerPositionPacketReceived;
    public event Action<ConnectionPlayersPositionPacketData> OnConnectionPlayersPositionPacketReceived;
    public event Action<PlayerInputPacketData> OnPlayerInputPacketReceived;
    public event Action<PlayerSpawnPacketData> OnPlayerSpawnPacketDataPacketReceived;

    protected void HandleMessage(List<byte> content)
    {
        int offset = 0;
        OpCode opCode = (OpCode)CoconUtils.DeserializeU16(content, ref offset);
        Debug.Log("Handling message with opcode : " + opCode);
        switch (opCode)
        {
            case OpCode.SC_DebugString:
            {
                OnPackageReceived(content, ref offset, OnDebugStringPacketReceived);
                break;
            }
            case OpCode.SC_PlayerPositionPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerPositionPacketReceived);
                break;
            }
            case OpCode.S_ConnectionPlayersPositionPacket:
            {
                OnPackageReceived(content, ref offset, OnConnectionPlayersPositionPacketReceived);
                break;
            }
            case OpCode.C_PlayerInputsPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerInputPacketReceived);
                break;
            }
            case OpCode.S_PlayersSpawnPacket:
            {
                OnPackageReceived(content, ref offset, OnPlayerSpawnPacketDataPacketReceived);
                break;
            }
        }
    }

    private void OnPackageReceived<T>(List<byte> content, ref int offset, Action<T> callback) where T : SerializablePacketData, new()
    {
        T packetData = new();
        packetData.Deserialize(content, ref offset);
        callback?.Invoke(packetData);
    }
}
