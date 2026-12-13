using System;
using GameServer.Contracts.ServerMessages.Navigation.NavCountours;

namespace Editor.DebugTools.Service.ChunkDebug.Models
{
    [Serializable]
    public sealed class NavContoursPayload
    {
        public int ChunkX;
        public int ChunkZ;

        public NavContourRegionDto[] Regions;
        public NavContourDto[] Contours;
        public NavContourVertexDto[] Vertices;
        public NavContourConnectionDto[] Connections;
    }
}