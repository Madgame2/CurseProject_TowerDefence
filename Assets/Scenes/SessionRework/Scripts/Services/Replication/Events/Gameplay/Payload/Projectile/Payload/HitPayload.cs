using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GameServer.Domain.SessionWorld.Interfaces.ReplicationService.Models.Gameplay.Payload.Projectile.Payload
{

    public struct HitPayload
    {
        public uint TargetId;
        public Vector3 WorldPosition;
        public Quaternion WorldRotation;

        public int GetSize()
        {
            return 4 + sizeof(float)*3+ sizeof(float)*4;
        }

        public int WriteTo(Span<byte> destination)
        {
            if (destination.Length < GetSize())
                throw new ArgumentException("Destination buffer is too small.");

            BinaryPrimitives.WriteUInt32LittleEndian(
                destination.Slice(0, 4),
                TargetId);

            BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(4, 4), BitConverter.SingleToInt32Bits(WorldPosition.x));
            BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(8, 4), BitConverter.SingleToInt32Bits(WorldPosition.y));
            BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(12, 4), BitConverter.SingleToInt32Bits(WorldPosition.z));
            
            BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(16, 4), BitConverter.SingleToInt32Bits(WorldRotation.x));
            BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(20, 4), BitConverter.SingleToInt32Bits(WorldRotation.y));
            BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(24, 4), BitConverter.SingleToInt32Bits(WorldRotation.z));
            BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(28, 4), BitConverter.SingleToInt32Bits(WorldRotation.w));
            
            return GetSize();
        }

        public int ReadFrom(ReadOnlySpan<byte> source)
        {
            if (source.Length < GetSize())
                throw new ArgumentException("Source buffer is too small.");

            TargetId = BinaryPrimitives.ReadUInt32LittleEndian(
                source.Slice(0, 4));
            
            WorldPosition.x = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(source.Slice(4, 4)));
            WorldPosition.y = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(source.Slice(8, 4)));
            WorldPosition.z = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(source.Slice(12, 4)));
            
            WorldRotation.x = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(source.Slice(16, 4)));
            WorldRotation.y = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(source.Slice(20, 4)));
            WorldRotation.z = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(source.Slice(24, 4)));
            WorldRotation.w = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(source.Slice(28, 4)));

            return GetSize();
        }
    }
}
