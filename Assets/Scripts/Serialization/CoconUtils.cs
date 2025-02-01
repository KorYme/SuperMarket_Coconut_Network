using System;
using System.Collections.Generic;
using UnityEngine;

public static class CoconUtils
{
    public static void SendPacket(ENet6.Peer? peer, ENet6.Packet packet)
    {
        if (peer.HasValue && peer.Value.IsSet)
        {
            peer.Value.Send(0, ref packet);
        }
    }
    
    public static void SendPacket(ENet6.Peer? peer, SerializablePacketData serializablePacketData, ENet6.PacketFlags packetFlags = ENet6.PacketFlags.Reliable)
    {
        SendPacket(peer, BuildPacket(serializablePacketData, packetFlags));
    }
    
    public static ENet6.Packet BuildPacket(SerializablePacketData serializablePacketData, ENet6.PacketFlags packetFlags = ENet6.PacketFlags.Reliable)
    {
        ENet6.Packet packet = new ENet6.Packet();
        List<byte> buffer = new List<byte>();
        CoconUtils.SerializeU16(buffer, (UInt16)serializablePacketData.OpCode);
        serializablePacketData.Serialize(buffer);
        packet.Create(buffer.ToArray(), buffer.Count, packetFlags);
        return packet;
    }
    
    public static void SerializeByte(List<byte> buffer, Byte value)
    {
        buffer.Add(value);
    }
    
    public static Byte DeserializeByte(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Byte) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeByte)}.");
        }
        return buffer[offset++];
    }
    
    public static void SerializeBool(List<byte> buffer, Boolean value)
    {
        buffer.AddRange(BitConverter.GetBytes(value));
    }
    
    public static Boolean DeserializeBool(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Boolean) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeBool)}.");
        }
        return BitConverter.ToBoolean(buffer.GetRange(offset++, 1).ToArray());
    }
    
    public static void SerializeChar(List<byte> buffer, Char value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        buffer.AddRange(bytes);
    }
    
    public static Char DeserializeChar(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Char) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeChar)}.");
        }
        byte[] bytes = buffer.GetRange(offset, sizeof(Char)).ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        offset += sizeof(Char);
        return BitConverter.ToChar(bytes);
    }
    
    public static void SerializeDouble(List<byte> buffer, Double value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        buffer.AddRange(bytes);
    }
    
    public static Double DeserializeDouble(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Double) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeDouble)}.");
        }
        byte[] bytes = buffer.GetRange(offset, sizeof(Double)).ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        offset += sizeof(Double);
        return BitConverter.ToDouble(bytes);
    }
    
    public static void SerializeI16(List<byte> buffer, Int16 value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        buffer.AddRange(bytes);
    }
    
    public static Int16 DeserializeI16(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Int16) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeI16)}.");
        }
        byte[] bytes = buffer.GetRange(offset, sizeof(Int16)).ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        offset += sizeof(Int16);
        return BitConverter.ToInt16(bytes);
    }
    
    public static void SerializeI32(List<byte> buffer, Int32 value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        buffer.AddRange(bytes);
    }
    
    public static Int32 DeserializeI32(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Int32) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeI32)}.");
        }
        byte[] bytes = buffer.GetRange(offset, sizeof(Int32)).ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        offset += sizeof(Int32);
        return BitConverter.ToInt32(bytes);
    }
    
    public static void SerializeI64(List<byte> buffer, Int64 value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        buffer.AddRange(bytes);
    }
    
    public static Int64 DeserializeI64(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Int64) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeI64)}.");
        }
        byte[] bytes = buffer.GetRange(offset, sizeof(Int64)).ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        offset += sizeof(Int64);
        return BitConverter.ToInt64(bytes);
    }
    
    public static void SerializeFloat(List<byte> buffer, Single value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        buffer.AddRange(bytes);
    }
    
    public static Single DeserializeFloat(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Single) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeFloat)}.");
        }
        byte[] bytes = buffer.GetRange(offset, sizeof(Single)).ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        offset += sizeof(Single);
        return BitConverter.ToSingle(bytes);
    }
    
    public static void SerializeU16(List<byte> buffer, UInt16 value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        buffer.AddRange(bytes);
    }
    
    public static UInt16 DeserializeU16(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(UInt16) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeU16)}.");
        }
        byte[] bytes = buffer.GetRange(offset, sizeof(UInt16)).ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        offset += sizeof(UInt16);
        return BitConverter.ToUInt16(bytes);
    }
    
    public static void SerializeU32(List<byte> buffer, UInt32 value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        buffer.AddRange(bytes);
    }
    
    public static UInt32 DeserializeU32(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(UInt32) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeU32)}.");
        }
        byte[] bytes = buffer.GetRange(offset, sizeof(UInt32)).ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        offset += sizeof(UInt32);
        return BitConverter.ToUInt32(bytes);
    }
    
    public static void SerializeU64(List<byte> buffer, UInt64 value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        buffer.AddRange(bytes);
    }
    
    public static UInt64 DeserializeU64(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(UInt64) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeU64)}.");
        }
        byte[] bytes = buffer.GetRange(offset, sizeof(UInt64)).ToArray();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        offset += sizeof(UInt64);
        return BitConverter.ToUInt64(bytes);
    }

    public static void SerializeString(List<byte> buffer, string value)
    {
        SerializeU16(buffer, (UInt16)value.Length);
        foreach (char c in value)
        {
            SerializeChar(buffer, c);
        }
    }
    
    public static String DeserializeString(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(UInt16) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeString)}.");
        }
        UInt16 strLength = DeserializeU16(buffer, ref offset);
        
        if (offset + strLength * sizeof(Char) > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeString)}. Size of string not corresponding to buffer size.");
        }
        String str = string.Empty;
        for (int i = 0; i < strLength; i++)
        {
            str += DeserializeChar(buffer, ref offset);
        }
        return str;
    }
    
    public static void SerializeVector2(List<byte> buffer, Vector2 value)
    {
        SerializeFloat(buffer, value.x);
        SerializeFloat(buffer, value.y);
    }
    
    public static Vector2 DeserializeVector2(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Single) * 2 > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeVector2)}.");
        }
        return new Vector2(DeserializeFloat(buffer, ref offset), DeserializeFloat(buffer, ref offset));
    }
    
    public static void SerializeVector3(List<byte> buffer, Vector3 value)
    {
        SerializeFloat(buffer, value.x);
        SerializeFloat(buffer, value.y);
        SerializeFloat(buffer, value.z);
    }
    
    public static Vector3 DeserializeVector3(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Single) * 3 > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeVector3)}.");
        }
        return new Vector3(DeserializeFloat(buffer, ref offset), DeserializeFloat(buffer, ref offset), DeserializeFloat(buffer, ref offset));
    }
    
    public static void SerializeQuaternion(List<byte> buffer, Quaternion value)
    {
        SerializeFloat(buffer, value.x);
        SerializeFloat(buffer, value.y);
        SerializeFloat(buffer, value.z);
        SerializeFloat(buffer, value.w);
    }
    
    public static Quaternion DeserializeQuaternion(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Single) * 4 > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeQuaternion)}.");
        }
        return new Quaternion(DeserializeFloat(buffer, ref offset), DeserializeFloat(buffer, ref offset), DeserializeFloat(buffer, ref offset), DeserializeFloat(buffer, ref offset));
    }
    
    public static void SerializeColor(List<byte> buffer, Color32 value)
    {
        SerializeByte(buffer, value.r);
        SerializeByte(buffer, value.g);
        SerializeByte(buffer, value.b);
        SerializeByte(buffer, value.a);
    }
    
    public static Color32 DeserializeColor(List<byte> buffer, ref int offset)
    {
        if (offset + sizeof(Byte) * 4 > buffer.Count)
        {
            throw new IndexOutOfRangeException($"Offset out of range. Can't deserialize in {nameof(DeserializeColor)}.");
        }
        return new Color32(DeserializeByte(buffer, ref offset), DeserializeByte(buffer, ref offset), DeserializeByte(buffer, ref offset), DeserializeByte(buffer, ref offset));
    }
    
    public static void SerializePlayerScoreData(List<byte> buffer, LeaderboardPacketData.PlayerScoreData value)
    {
        SerializeI32(buffer, value.PlayerScore);
        SerializeString(buffer, value.PlayerName);
    }
    
    public static LeaderboardPacketData.PlayerScoreData DeserializePlayerScoreData(List<byte> buffer, ref int offset)
    {
        return new LeaderboardPacketData.PlayerScoreData()
        {
            PlayerScore = DeserializeI32(buffer, ref offset),
            PlayerName = DeserializeString(buffer, ref offset),
        };
    }
}
