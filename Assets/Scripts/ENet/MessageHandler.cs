using System;
using System.Collections.Generic;
using UnityEngine;

public class MessageHandler : MonoBehaviour
{
    public event Action<DebugStringPacketData> OnDebugStringPacketReceived;
    public event Action<PlayerPositionPacketData> OnPlayerPositionPacketReceived;

    protected void HandleMessage(List<byte> content)
    {
        int offset = 0;
        OpCode opCode = (OpCode)CoconUtils.DeserializeU16(content, ref offset);
        Debug.Log("Handling message with opcode : " + opCode);
        switch (opCode)
        {
            case OpCode.SC_DebugString:
                DebugStringPacketData debugStringPacketData = new();
                debugStringPacketData.Deserialize(content, ref offset);
                OnDebugStringPacketReceived?.Invoke(debugStringPacketData);
                break;
            case OpCode.C_PlayerPositionPacket:
                PlayerPositionPacketData playerPositionPacketData = new();
                playerPositionPacketData.Deserialize(content, ref offset);
                Debug.Log(playerPositionPacketData.Position.x);
                OnPlayerPositionPacketReceived?.Invoke(playerPositionPacketData);
                break;
        }
    }
}
