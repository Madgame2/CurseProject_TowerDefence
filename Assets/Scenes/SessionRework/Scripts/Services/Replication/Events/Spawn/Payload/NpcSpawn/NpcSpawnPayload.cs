using System;
using System.Buffers.Binary;
using Scenes.SessionRework.Scripts.NPC.Meta;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.Services.Replication.Events.Spawn.Payload.NpcSpawn
{
    public struct NpcSpawnPayload
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public float HP;
        public ushort PrefabId;
        public NpcType RelationshipType;

        public const int Size =
            3 * 4 +     // Vector3
            4 * 4 +     //Quaternion
            4 +         //HP
            2 +         //PreafabId
            1;          //NpcType
        
        public int ReadFrom(ReadOnlySpan<byte> source)
        {
            if (source.Length < Size)
                throw new ArgumentException("Source buffer is too small.");

            int offset = 0;

            Position = ReadVector3(source, ref offset);
            Rotation = ReadQuaternion(source, ref offset);
            HP = ReadFloat(source, ref offset);
            PrefabId = ReadUShort(source, ref offset);
            
            RelationshipType = (NpcType)source[offset++];

            return offset;
        }

        public int WriteTo(Span<byte> destination)
        {
            if (destination.Length < Size)
                throw new ArgumentException("Destination buffer is too small.");

            int offset = 0;

            WriteVector3(destination, ref offset, Position);
            WriteQuaternion(destination, ref offset, Rotation);
            WriteFloat(destination, ref offset, HP);
            WriteUShort(destination, ref offset, PrefabId);
            
            destination[offset++] = (byte)RelationshipType;

            return offset;
        }
        
        private static Vector3 ReadVector3(
            ReadOnlySpan<byte> source,
            ref int offset)
        {
            return new Vector3(
                ReadFloat(source, ref offset),
                ReadFloat(source, ref offset),
                ReadFloat(source, ref offset));
        }
        
        
        private static Quaternion ReadQuaternion(
            ReadOnlySpan<byte> source,
            ref int offset)
        {
            return new Quaternion(
                ReadFloat(source, ref offset),
                ReadFloat(source, ref offset),
                ReadFloat(source, ref offset),
                ReadFloat(source, ref offset));
        }
        
        private static float ReadFloat(
            ReadOnlySpan<byte> source,
            ref int offset)
        {
            float value = BitConverter.Int32BitsToSingle(
                BinaryPrimitives.ReadInt32LittleEndian(
                    source.Slice(offset, 4)));

            offset += 4;

            return value;
        }

        private static ushort ReadUShort(ReadOnlySpan<byte> source, ref int offset)
        {
            ushort value = BinaryPrimitives.ReadUInt16LittleEndian(source.Slice(offset, 2));

            offset += 2;

            return value;
        }
        
        private static void WriteVector3(
            Span<byte> destination,
            ref int offset,
            Vector3 value)
        {
            WriteFloat(destination, ref offset, value.x);
            WriteFloat(destination, ref offset, value.y);
            WriteFloat(destination, ref offset, value.z);
        }
        
        private static void WriteQuaternion(
            Span<byte> destination,
            ref int offset,
            Quaternion value)
        {
            WriteFloat(destination, ref offset, value.x);
            WriteFloat(destination, ref offset, value.y);
            WriteFloat(destination, ref offset, value.z);
            WriteFloat(destination, ref offset, value.w);
        }
        
        private static void WriteUShort(Span<byte> destination, ref int offset, ushort value)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(
                destination.Slice(offset, 2), value);
        }
        
        private static void WriteFloat(
            Span<byte> destination,
            ref int offset,
            float value)
        {
            BinaryPrimitives.WriteInt32LittleEndian(
                destination.Slice(offset, 4),
                BitConverter.SingleToInt32Bits(value));

            offset += 4;
        }
    }
}