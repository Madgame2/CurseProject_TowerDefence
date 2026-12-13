using System;

namespace Editor.DebugTools.Service.ChunkDebug.Models
{
    [Serializable]
    public struct NavContourDebugData
    {
        public int FirstVertex;

        public int VertexCount;

        public int TypeCode;
    }
}