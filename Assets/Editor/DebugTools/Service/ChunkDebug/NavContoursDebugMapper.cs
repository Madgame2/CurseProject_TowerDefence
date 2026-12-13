using System;
using Editor.DebugTools.Service.ChunkDebug.Models;
using GameServer.Contracts.ServerMessages.Navigation.NavCountours;
using UnityEngine;

namespace Editor.DebugTools.Service.ChunkDebug
{
public static class NavContoursDebugMapper
{
    public static NavContoursDebugData Map(NavContoursPayload source)
    {
        return new NavContoursDebugData
        {
            ChunkCoordinates = new Vector2Int(
                source.ChunkX,
                source.ChunkZ),

            Regions = MapRegions(source.Regions),
            Contours = MapContours(source.Contours),
            Vertices = MapVertices(source.Vertices),
            Connections = MapConnections(source.Connections)
        };
    }

    private static NavContourRegionDebugData[] MapRegions(
        NavContourRegionDto[] source)
    {
        if (source == null || source.Length == 0)
            return Array.Empty<NavContourRegionDebugData>();

        var result = new NavContourRegionDebugData[source.Length];

        for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];

            result[i] = new NavContourRegionDebugData
            {
                RegionId = item.RegionId,
                FirstContour = item.FirstContour,
                ContourCount = item.ContourCount
            };
        }

        return result;
    }

    private static NavContourDebugData[] MapContours(
        NavContourDto[] source)
    {
        if (source == null || source.Length == 0)
            return Array.Empty<NavContourDebugData>();

        var result = new NavContourDebugData[source.Length];

        for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];

            result[i] = new NavContourDebugData
            {
                FirstVertex = item.FirstVertex,
                VertexCount = item.VertexCount,
                TypeCode = item.TypeCode
            };
        }

        return result;
    }

    private static NavContourVertexDebugData[] MapVertices(
        NavContourVertexDto[] source)
    {
        if (source == null || source.Length == 0)
            return Array.Empty<NavContourVertexDebugData>();

        var result = new NavContourVertexDebugData[source.Length];

        for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];

            result[i] = new NavContourVertexDebugData
            {
                Position = new Vector3(
                    item.X,
                    item.Y,
                    item.Z),

                GridX = item.GridX,
                GridZ = item.GridZ
            };
        }

        return result;
    }

    private static NavContourConnectionDebugData[] MapConnections(
        NavContourConnectionDto[] source)
    {
        if (source == null || source.Length == 0)
            return Array.Empty<NavContourConnectionDebugData>();

        var result = new NavContourConnectionDebugData[source.Length];

        for (int i = 0; i < source.Length; i++)
        {
            var item = source[i];

            result[i] = new NavContourConnectionDebugData
            {
                FaceA = item.FaceA,
                FaceB = item.FaceB,
                SharedClearance = item.SharedClearance,
                DirectionFromACode = item.DirectionFromACode
            };
        }

        return result;
    }
}
}