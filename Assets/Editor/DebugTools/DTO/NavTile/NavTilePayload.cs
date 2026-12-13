namespace Editor.DebugTools.DTO
{
    public struct NavTilePayload
    {
        public float CoordinateX;
        public float CoordinateZ;

        public int TileState;

        public NavTileVertex[] Vertices;
        public NavTileTriangle[] Triangles;

        public NavTileRegion[] Regions;
        public NavTileConnection[] Connections;

    }
}