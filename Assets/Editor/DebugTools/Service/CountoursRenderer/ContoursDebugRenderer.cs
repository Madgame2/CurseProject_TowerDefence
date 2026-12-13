using System;
using System.Collections.Generic;
using Editor.DebugTools.Service.ChunkDebug.Models;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Editor.DebugTools.Service.CountoursRenderer
{
    public class ContoursDebugRenderer : IDisposable
    {
        private const int NoRegion = int.MinValue;

        private NavContoursDebugData _data;

        // Кэш геометрии контуров.
        // Последняя вершина каждого массива повторяет первую,
        // чтобы полилиния была замкнутой.
        private Vector3[][] _contourPolylines;

        private Vector3[] _contourCenters;

        private bool[] _validContours;

        private int[] _contourRegionIds;

        // Центры регионов используются для отображения соединений.
        private readonly Dictionary<int, Vector3> _regionCenters = new();

        // Кэш цветов регионов.
        private readonly Dictionary<int, Color> _regionColors = new();

        // Настройки визуализации.
        public bool ShowEdges { get; set; } = true;

        public bool ShowVertices { get; set; } = true;

        public bool ShowLabels { get; set; } = true;

        public bool ShowConnections { get; set; } = true;

        public float SurfaceOffset { get; set; } = 0.05f;

        public float ConnectionOffset { get; set; } = 0.12f;

        public float EdgeWidth { get; set; } = 5f;

        public float ConnectionWidth { get; set; } = 3f;

        public float VertexMarkerSize { get; set; } = 0.3f;
        public float VertexOutlineScale { get; set; } = 1.8f;
        public float VertexCenterScale { get; set; } = 0.3f;

        public ContoursDebugRenderer()
        {
            SceneView.duringSceneGui += OnSceneGUI;
        }

        public void SetData(NavContoursDebugData data)
        {
            if (data == null)
            {
                Clear();
                return;
            }

            _data = data;

            BuildCache();

            SceneView.RepaintAll();
        }

        public void Clear()
        {
            _data = null;

            _contourPolylines = null;
            _contourCenters = null;
            _validContours = null;
            _contourRegionIds = null;

            _regionCenters.Clear();
            _regionColors.Clear();

            SceneView.RepaintAll();
        }

        private void BuildCache()
        {
            _regionColors.Clear();
            _regionCenters.Clear();

            int contourCount = _data.Contours?.Length ?? 0;

            _contourPolylines = new Vector3[contourCount][];
            _contourCenters = new Vector3[contourCount];

            _validContours = new bool[contourCount];
            _contourRegionIds = new int[contourCount];

            for (int i = 0; i < contourCount; i++)
                _contourRegionIds[i] = NoRegion;

            if (_data.Vertices == null || contourCount == 0)
                return;

            BuildContourRegionMap();

            // Временные аккумуляторы центров регионов.
            var regionCenterSums = new Dictionary<int, Vector3>();
            var regionVertexCounts = new Dictionary<int, int>();

            for (int i = 0; i < contourCount; i++)
            {
                NavContourDebugData contour = _data.Contours[i];

                if (!TryBuildContourPolyline(
                        contour,
                        out Vector3[] points,
                        out Vector3 center))
                {
                    continue;
                }

                _contourPolylines[i] = points;
                _contourCenters[i] = center;
                _validContours[i] = true;

                int regionId = _contourRegionIds[i];

                if (regionId == NoRegion)
                    continue;

                GetRegionColor(regionId);

                // Центр региона вычисляем по всем вершинам
                // принадлежащих ему контуров.
                if (!regionCenterSums.TryGetValue(
                        regionId,
                        out Vector3 sum))
                {
                    sum = Vector3.zero;
                    regionCenterCountsAdd(regionVertexCounts, regionId);
                }

                int count = regionVertexCounts[regionId];

                // points содержит повтор первой вершины в конце,
                // поэтому учитываем только исходные вершины.
                sum += center * contour.VertexCount;

                regionCenterSums[regionId] = sum;

                regionVertexCounts[regionId] = count + contour.VertexCount;
            }

            foreach (var pair in regionCenterSums)
            {
                int regionId = pair.Key;
                int vertexCount = regionVertexCounts[regionId];

                if (vertexCount <= 0)
                    continue;

                _regionCenters[regionId] =
                    pair.Value / vertexCount;
            }
        }

        private static void regionCenterCountsAdd(
            Dictionary<int, int> counts,
            int regionId)
        {
            counts.Add(regionId, 0);
        }

        private void BuildContourRegionMap()
        {
            if (_data.Regions == null)
                return;

            for (int i = 0; i < _data.Regions.Length; i++)
            {
                NavContourRegionDebugData region = _data.Regions[i];

                if (region.FirstContour < 0 ||
                    region.ContourCount < 0 ||
                    region.FirstContour > _contourRegionIds.Length - region.ContourCount)
                {
                    continue;
                }

                int end = region.FirstContour + region.ContourCount;

                for (int contourIndex = region.FirstContour;
                     contourIndex < end;
                     contourIndex++)
                {
                    // Если диапазоны пересекаются, оставляем
                    // первое назначение.
                    if (_contourRegionIds[contourIndex] != NoRegion)
                        continue;

                    _contourRegionIds[contourIndex] = region.RegionId;
                }
            }
        }

        private bool TryBuildContourPolyline(
            NavContourDebugData contour,
            out Vector3[] points,
            out Vector3 center)
        {
            points = null;
            center = default;

            if (contour.VertexCount < 2)
                return false;

            if (contour.FirstVertex < 0 ||
                contour.FirstVertex > _data.Vertices.Length - contour.VertexCount)
            {
                return false;
            }

            // +1 необходим для замыкания контура.
            points = new Vector3[contour.VertexCount + 1];

            Vector3 sum = Vector3.zero;

            for (int i = 0; i < contour.VertexCount; i++)
            {
                Vector3 position =
                    _data.Vertices[contour.FirstVertex + i].Position;

                if (!IsFinite(position))
                {
                    points = null;
                    return false;
                }

                points[i] = position;
                sum += position;
            }

            points[contour.VertexCount] = points[0];

            center = sum / contour.VertexCount;

            return true;
        }

        private static bool IsFinite(Vector3 position)
        {
            return
                !float.IsNaN(position.x) &&
                !float.IsNaN(position.y) &&
                !float.IsNaN(position.z) &&
                !float.IsInfinity(position.x) &&
                !float.IsInfinity(position.y) &&
                !float.IsInfinity(position.z);
        }

        private void OnSceneGUI(SceneView sceneView)
        {
            if (_data == null)
                return;

            if (Event.current.type != EventType.Repaint)
                return;

            Color previousColor = Handles.color;
            CompareFunction previousZTest = Handles.zTest;

            try
            {
                Handles.zTest = CompareFunction.LessEqual;

                if (ShowEdges)
                    DrawEdges();

                if (ShowVertices)
                    DrawVertices();

                if (ShowLabels)
                    DrawLabels();

                if (ShowConnections)
                    DrawConnections();
            }
            finally
            {
                Handles.color = previousColor;
                Handles.zTest = previousZTest;
            }
        }

        private void DrawEdges()
        {
            if (_contourPolylines == null)
                return;

            for (int i = 0; i < _contourPolylines.Length; i++)
            {
                if (!_validContours[i])
                    continue;

                Vector3[] points = _contourPolylines[i];

                Color regionColor = GetRegionColor(
                    _contourRegionIds[i]);

                // Сначала рисуем тёмную обводку.
                Handles.color = new Color(0f, 0f, 0f, 0.95f);

                Handles.DrawAAPolyLine(
                    EdgeWidth + 3f,
                    points
                );

                // Поверх неё рисуем цвет региона.
                Handles.color = regionColor;

                Handles.DrawAAPolyLine(
                    EdgeWidth,
                    points
                );
            }
        }

        private void DrawVertices()
        {
            if (_data.Vertices == null || _validContours == null)
                return;

            for (int i = 0; i < _data.Contours.Length; i++)
            {
                if (!_validContours[i])
                    continue;

                NavContourDebugData contour = _data.Contours[i];

                Color regionColor = GetRegionColor(
                    _contourRegionIds[i]);

                for (int j = 0; j < contour.VertexCount; j++)
                {
                    int vertexIndex = contour.FirstVertex + j;

                    Vector3 position =
                        _data.Vertices[vertexIndex].Position +
                        Vector3.up * SurfaceOffset;

                    float size =
                        HandleUtility.GetHandleSize(position) *
                        VertexMarkerSize;

                    // 1. Чёрная внешняя обводка.
                    Handles.color = Color.black;

                    Handles.SphereHandleCap(
                        0,
                        position,
                        Quaternion.identity,
                        size * VertexOutlineScale,
                        EventType.Repaint
                    );

                    // 2. Основной цветной маркер.
                    Handles.color = regionColor;

                    Handles.SphereHandleCap(
                        0,
                        position,
                        Quaternion.identity,
                        size,
                        EventType.Repaint
                    );

                    // 3. Светлая центральная точка.
                    Handles.color = Color.white;

                    Handles.SphereHandleCap(
                        0,
                        position,
                        Quaternion.identity,
                        size * VertexCenterScale,
                        EventType.Repaint
                    );
                }
            }
        }

        private void DrawLabels()
        {
            if (_data.Contours == null)
                return;

            // Подписи регионов.
            foreach (var pair in _regionCenters)
            {
                int regionId = pair.Key;

                Vector3 position =
                    pair.Value +
                    Vector3.up * (SurfaceOffset * 2f);

                Handles.color = GetRegionColor(regionId);

                Handles.Label(
                    position,
                    $"Region {regionId}"
                );
            }

            // Подписи контуров.
            for (int i = 0; i < _data.Contours.Length; i++)
            {
                if (!_validContours[i])
                    continue;

                NavContourDebugData contour = _data.Contours[i];

                Vector3 position =
                    _contourPolylines[i][0] +
                    Vector3.up * (SurfaceOffset * 2f);

                Handles.color = Color.white;

                Handles.Label(
                    position,
                    $"Contour {i} | Type {contour.TypeCode}"
                );
            }
        }

        private void DrawConnections()
        {
            if (_data.Connections == null)
                return;

            for (int i = 0; i < _data.Connections.Length; i++)
            {
                NavContourConnectionDebugData connection =
                    _data.Connections[i];

                // Предположение: FaceA и FaceB содержат RegionId.
                // Если это индексы другой структуры Faces,
                // здесь потребуется отдельное разрешение индексов.
                if (!TryGetRegionCenter(
                        connection.FaceA,
                        out Vector3 centerA))
                {
                    continue;
                }

                if (!TryGetRegionCenter(
                        connection.FaceB,
                        out Vector3 centerB))
                {
                    continue;
                }

                centerA += Vector3.up *
                           (SurfaceOffset + ConnectionOffset);

                centerB += Vector3.up *
                           (SurfaceOffset + ConnectionOffset);

                Handles.color =
                    connection.FaceA == connection.FaceB
                        ? new Color(0.1f, 0.95f, 0.8f, 1f)
                        : new Color(1f, 0.55f, 0.15f, 1f);

                Handles.DrawAAPolyLine(
                    ConnectionWidth,
                    centerA,
                    centerB
                );

                float markerSizeA =
                    HandleUtility.GetHandleSize(centerA) * 0.035f;

                float markerSizeB =
                    HandleUtility.GetHandleSize(centerB) * 0.035f;

                Handles.SphereHandleCap(
                    0,
                    centerA,
                    Quaternion.identity,
                    markerSizeA,
                    EventType.Repaint
                );

                Handles.SphereHandleCap(
                    0,
                    centerB,
                    Quaternion.identity,
                    markerSizeB,
                    EventType.Repaint
                );

                Handles.Label(
                    (centerA + centerB) * 0.5f,
                    $"Clearance: {connection.SharedClearance}"
                );
            }
        }

        private bool TryGetRegionCenter(
            int regionId,
            out Vector3 center)
        {
            return _regionCenters.TryGetValue(
                regionId,
                out center);
        }

        private Color GetRegionColor(int regionId)
        {
            if (regionId == NoRegion || regionId < 0)
                return new Color(0.5f, 0.5f, 0.5f);

            if (_regionColors.TryGetValue(
                    regionId,
                    out Color cached))
            {
                return cached;
            }

            float hue = Mathf.Repeat(
                regionId * 0.61803398875f,
                1f
            );

            Color color = Color.HSVToRGB(
                hue,
                0.7f,
                0.95f
            );

            _regionColors.Add(regionId, color);

            return color;
        }

        public void Dispose()
        {
            SceneView.duringSceneGui -= OnSceneGUI;

            Clear();
        }
    }
}