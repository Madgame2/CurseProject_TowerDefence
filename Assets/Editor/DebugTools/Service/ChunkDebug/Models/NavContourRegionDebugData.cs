using System;

namespace Editor.DebugTools.Service.ChunkDebug.Models
{
    [Serializable]
    public struct NavContourRegionDebugData
    {
        public int RegionId;

        public int FirstContour;

        public int ContourCount;
    }
}