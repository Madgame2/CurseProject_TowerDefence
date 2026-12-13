using System;
using GameServer.Contracts.UDP.Tools;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.Network.DTO.EntityStates.State.Npc
{
    public struct HpcState
    {
        private const int PACKET_SIZE = sizeof(uint) + sizeof(float) * 3 + sizeof(float) * 4 + sizeof(float) * 3 + sizeof(float);

        public uint ObjectId;
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Velocity;
        public float CurentHp;


        public readonly int GetSize() => PACKET_SIZE;

        public readonly int WriteTo(Span<byte> span)
        {
            int offset = 0;

            SerializeTools.WriteUInt32(span, ref offset, ObjectId);
            SerializeTools.WriteVector3(span, ref offset, Position);
            SerializeTools.WriteQuaternion(span, ref offset, Rotation);
            SerializeTools.WriteVector3(span, ref offset, Velocity);
            SerializeTools.WriteSingle(span, ref offset, CurentHp);

            return offset;
        }

        public int ReadFrom(ReadOnlySpan<byte> slice)
        {
            int offset = 0;

             ObjectId = DeserializeTools.ReadUInt32(slice, ref offset);
             Position = DeserializeTools.ReadVector3(slice, ref offset);
             Rotation = DeserializeTools.ReadQuaternion(slice, ref offset);
             Velocity = DeserializeTools.ReadVector3(slice, ref offset);
             CurentHp = DeserializeTools.ReadSingle(slice, ref offset);
            
            return offset;
        }
    }
}