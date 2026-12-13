using Editor.DebugTools.DTO;
using Editor.DebugTools.Service.ChunkDebug.Models;
using UnityEngine;

namespace Editor.DebugTools.Service.ChunkDebug
{
public static class NavMeshDebugMapper
{
    public static NavMeshDebugData Map(NavTilePayload payload)
    {
        NavMeshDebugData result = new()
        {
            TilePosition = new Vector3(
                payload.CoordinateX,
                0,
                payload.CoordinateZ
            ),

            TileState = payload.TileState,

            Vertices = new NavMeshDebugVertex[payload.Vertices.Length],
            Triangles = new NavMeshDebugTriangle[payload.Triangles.Length],

            Regions = new NavMeshDebugRegion[payload.Regions.Length],
            Connections = new NavMeshDebugConnection[payload.Connections.Length]
        };

        for (int i = 0; i < payload.Vertices.Length; i++)
        {
            NavTileVertex vertex = payload.Vertices[i];

            result.Vertices[i] = new NavMeshDebugVertex
            {
                Position = new Vector3(vertex.X, vertex.Y, vertex.Z)
            };
        }

        for (int i = 0; i < payload.Triangles.Length; i++)
        {
            NavTileTriangle triangle = payload.Triangles[i];

            result.Triangles[i] = new NavMeshDebugTriangle
            {
                A = triangle.A,
                B = triangle.B,
                C = triangle.C,
                RegionId = FindRegionId(payload.Regions, i)
            };
        }

        for (int i = 0; i < payload.Regions.Length; i++)
        {
            NavTileRegion region = payload.Regions[i];

            result.Regions[i] = new NavMeshDebugRegion
            {
                RegionId = region.RegionId,
                FirstTriangle = region.FirstTriangle,
                TriangleCount = region.TriangleCount
            };
        }

        for (int i = 0; i < payload.Connections.Length; i++)
        {
            NavTileConnection connection = payload.Connections[i];

            result.Connections[i] = new NavMeshDebugConnection
            {
                TriangleA = connection.TriangleA,
                EdgeA = connection.EdgeA,
                TriangleB = connection.TriangleB,
                EdgeB = connection.EdgeB
            };
        }

        return result;
    }

    private static int FindRegionId(NavTileRegion[] regions, int triangleIndex)
    {
        for (int i = 0; i < regions.Length; i++)
        {
            NavTileRegion region = regions[i];

            if (triangleIndex >= region.FirstTriangle &&
                triangleIndex < region.FirstTriangle + region.TriangleCount)
            {
                return region.RegionId;
            }
        }

        return -1;
    }
}
}