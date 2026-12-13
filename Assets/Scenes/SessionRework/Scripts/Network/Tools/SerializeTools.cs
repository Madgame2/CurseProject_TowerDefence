using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GameServer.Contracts.UDP.Tools
{
    public static class SerializeTools
    {

        public static void WriteUInt32(Span<byte> buffer, ref int offset, uint value)
        {
            BinaryPrimitives.WriteUInt32LittleEndian(buffer.Slice(offset), value);
            offset += sizeof(uint);
        }

        public static void WriteSingle(Span<byte> buffer, ref int offset, float value)
        {
            int bits = BitConverter.SingleToInt32Bits(value);
            BinaryPrimitives.WriteInt32LittleEndian(buffer.Slice(offset), bits);
            offset += sizeof(float);
        }

        public static void WriteVector3(Span<byte> buffer, ref int offset, Vector3 v)
        {
            WriteSingle(buffer, ref offset, v.x);
            WriteSingle(buffer, ref offset, v.y);
            WriteSingle(buffer, ref offset, v.z);
        }

        public static void WriteQuaternion(Span<byte> buffer, ref int offset, Quaternion q)
        {
            WriteSingle(buffer, ref offset, q.x);
            WriteSingle(buffer, ref offset, q.y);
            WriteSingle(buffer, ref offset, q.z);
            WriteSingle(buffer, ref offset, q.w);
        }
    }
}

