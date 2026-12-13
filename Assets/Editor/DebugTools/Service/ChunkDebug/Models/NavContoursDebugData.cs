using System;
using UnityEngine;

namespace Editor.DebugTools.Service.ChunkDebug.Models
{
    public sealed class NavContoursDebugData
    {
        public Vector2Int ChunkCoordinates;

        public NavContourRegionDebugData[] Regions =
            Array.Empty<NavContourRegionDebugData>();

        public NavContourDebugData[] Contours =
            Array.Empty<NavContourDebugData>();

        public NavContourVertexDebugData[] Vertices =
            Array.Empty<NavContourVertexDebugData>();

        public NavContourConnectionDebugData[] Connections =
            Array.Empty<NavContourConnectionDebugData>();

        public int RegionCount => Regions.Length;

        public int ContourCount => Contours.Length;

        public int VertexCount => Vertices.Length;

        public int ConnectionCount => Connections.Length;
    }
}