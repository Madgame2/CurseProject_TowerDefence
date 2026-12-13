using System;
using UnityEngine;

namespace Editor.DebugTools.Service.ChunkDebug.Models
{
    [Serializable]
    public struct NavContourVertexDebugData
    {
        public Vector3 Position;

        public int GridX;

        public int GridZ;
    }
}