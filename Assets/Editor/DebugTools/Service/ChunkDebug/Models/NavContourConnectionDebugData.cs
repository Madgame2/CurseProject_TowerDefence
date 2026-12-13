using System;

namespace Editor.DebugTools.Service.ChunkDebug.Models
{
    [Serializable]
    public struct NavContourConnectionDebugData
    {
        public int FaceA;

        public int FaceB;

        public ushort SharedClearance;

        public int DirectionFromACode;
    }
}