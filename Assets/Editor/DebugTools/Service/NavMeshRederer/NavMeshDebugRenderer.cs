
using System.Collections.Generic;
using Editor.DebugTools.Service.ChunkDebug.Models;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Editor.DebugTools.Service.NavMeshRederer
{
public class NavMeshDebugRenderer : System.IDisposable
    {
        private NavMeshDebugData _data;

        // Кэшируем центры треугольников, чтобы не рассчитывать их
        // при каждой перерисовке Scene View.
        private Vector3[] _triangleCenters;
        private bool[] _validTriangles;

        // Кэш цветов регионов.
        private readonly Dictionary<int, Color> _regionColors = new();

        // Настройки визуализации.
        public bool ShowPolygons { get; set; } = true;
        public bool ShowEdges { get; set; } = true;
        public bool ShowConnections { get; set; } = true;

        public float SurfaceOffset { get; set; } = 0.025f;
        public float ConnectionOffset { get; set; } = 0.12f;

        public float EdgeWidth { get; set; } = 1.5f;
        public float ConnectionWidth { get; set; } = 3.5f;

        public NavMeshDebugRenderer()
        {
            SceneView.duringSceneGui += OnSceneGUI;
        }

        public void SetData(NavMeshDebugData result)
        {
            if (result == null)
            {
                Clear();
                return;
            }

            _data = result;

            BuildCache();

            SceneView.RepaintAll();
        }

        public void Clear()
        {
            _data = null;

            _triangleCenters = null;
            _validTriangles = null;

            _regionColors.Clear();

            SceneView.RepaintAll();
        }

        private void BuildCache()
        {
            _regionColors.Clear();

            if (_data.Vertices == null || _data.Triangles == null)
                return;

            int triangleCount = _data.Triangles.Length;

            _triangleCenters = new Vector3[triangleCount];
            _validTriangles = new bool[triangleCount];

            for (int i = 0; i < triangleCount; i++)
            {
                NavMeshDebugTriangle triangle = _data.Triangles[i];

                if (!TryGetVertices(triangle, out Vector3 a, out Vector3 b, out Vector3 c))
                    continue;

                _triangleCenters[i] = (a + b + c) / 3f;
                _validTriangles[i] = true;

                GetRegionColor(triangle.RegionId);
            }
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

                if (ShowPolygons)
                    DrawPolygons();

                if (ShowEdges)
                    DrawEdges();

                if (ShowConnections)
                    DrawConnections();
            }
            finally
            {
                Handles.color = previousColor;
                Handles.zTest = previousZTest;
            }
        }

        private void DrawPolygons()
        {
            if (_data.Triangles == null || _data.Vertices == null)
                return;

            for (int i = 0; i < _data.Triangles.Length; i++)
            {
                if (!_validTriangles[i])
                    continue;

                NavMeshDebugTriangle triangle = _data.Triangles[i];

                if (!TryGetVertices(
                        triangle,
                        out Vector3 a,
                        out Vector3 b,
                        out Vector3 c))
                    continue;

                Color color = GetRegionColor(triangle.RegionId);

                color.a = 0.25f;

                Handles.color = color;

                Handles.DrawAAConvexPolygon(a, b, c);
            }
        }

        private void DrawEdges()
        {
            if (_data.Triangles == null)
                return;

            for (int i = 0; i < _data.Triangles.Length; i++)
            {
                if (!_validTriangles[i])
                    continue;

                NavMeshDebugTriangle triangle = _data.Triangles[i];

                if (!TryGetVertices(
                        triangle,
                        out Vector3 a,
                        out Vector3 b,
                        out Vector3 c))
                    continue;

                Color color = GetRegionColor(triangle.RegionId);

                color.a = 0.9f;

                Handles.color = color;

                Handles.DrawAAPolyLine(
                    EdgeWidth,
                    a,
                    b,
                    c,
                    a
                );
            }
        }

        private void DrawConnections()
        {
            if (_data.Connections == null)
                return;

            for (int i = 0; i < _data.Connections.Length; i++)
            {
                NavMeshDebugConnection connection = _data.Connections[i];

                int triangleA = connection.TriangleA;
                int triangleB = connection.TriangleB;

                if (!IsValidTriangle(triangleA) ||
                    !IsValidTriangle(triangleB))
                    continue;

                Vector3 centerA =
                    _triangleCenters[triangleA] +
                    Vector3.up * (SurfaceOffset + ConnectionOffset);

                Vector3 centerB =
                    _triangleCenters[triangleB] +
                    Vector3.up * (SurfaceOffset + ConnectionOffset);

                NavMeshDebugTriangle a = _data.Triangles[triangleA];
                NavMeshDebugTriangle b = _data.Triangles[triangleB];

                // Внутреннее соединение региона.
                // Между разными регионами используем другой цвет.
                bool sameRegion = a.RegionId == b.RegionId;

                Color connectionColor = sameRegion
                    ? new Color(0.1f, 0.95f, 0.8f, 1f)
                    : new Color(1f, 0.55f, 0.15f, 1f);

                Handles.color = connectionColor;

                // Основная линия от центра полигона к центру другого.
                Handles.DrawAAPolyLine(
                    ConnectionWidth,
                    centerA,
                    centerB
                );

                // Маркеры центров полигонов.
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
            }
        }

        private bool IsValidTriangle(int index)
        {
            return _validTriangles != null &&
                   index >= 0 &&
                   index < _validTriangles.Length &&
                   _validTriangles[index];
        }

        private bool TryGetVertices(
            NavMeshDebugTriangle triangle,
            out Vector3 a,
            out Vector3 b,
            out Vector3 c)
        {
            a = default;
            b = default;
            c = default;

            if (triangle.A < 0 || triangle.A >= _data.Vertices.Length ||
                triangle.B < 0 || triangle.B >= _data.Vertices.Length ||
                triangle.C < 0 || triangle.C >= _data.Vertices.Length)
                return false;

            a = _data.Vertices[triangle.A].Position;
            b = _data.Vertices[triangle.B].Position;
            c = _data.Vertices[triangle.C].Position;

            Vector3 offset = Vector3.up * SurfaceOffset;

            a += offset;
            b += offset;
            c += offset;

            return true;
        }

        private Color GetRegionColor(int regionId)
        {
            if (_regionColors.TryGetValue(regionId, out Color cached))
                return cached;

            if (regionId < 0)
                return new Color(0.5f, 0.5f, 0.5f);

            // Золотое сечение позволяет получать разные цвета
            // для большого количества регионов.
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