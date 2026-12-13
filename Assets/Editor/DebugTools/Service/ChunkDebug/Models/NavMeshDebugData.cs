using UnityEngine;

namespace Editor.DebugTools.Service.ChunkDebug.Models
{
    public sealed class NavMeshDebugData
    {
        public Vector3 TilePosition;

        public NavMeshDebugVertex[] Vertices;
        public NavMeshDebugTriangle[] Triangles;

        public NavMeshDebugRegion[] Regions;
        public NavMeshDebugConnection[] Connections;

        public int TileState;
    }
}