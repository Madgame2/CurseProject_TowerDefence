using UnityEditor;
using UnityEngine;
using Zenject;

namespace Editor.DebugTools
{
using UnityEditor;
using UnityEngine;

public class ChunkDebugTool : EditorWindow
{
    private DiContainer debugContainer;
    private ChunkDebugController controller;
    
    private Vector2Int selectedChunk;

    private bool showNavigationSection = true;
    private bool showContoursSection = true;
    private bool showOtherToolsSection = true;

    private string statusMessage = "Ready";

    [MenuItem("Tools/Debug Tools/Chunk Debugger")]
    public static void ShowWindow()
    {
        ChunkDebugTool window = GetWindow<ChunkDebugTool>("Chunk Debugger");

        window.minSize = new Vector2(350, 400);
    }

    private void OnEnable()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;

        TryInitializeController();
    }

    private void OnDisable()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        ReleaseController();
    }
    
    
    private void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
            TryInitializeController();

        if (state == PlayModeStateChange.ExitingPlayMode)
            ReleaseController();
    }

    private void ReleaseController()
    {
        controller?.Dispose();

        controller = null;
        debugContainer = null;
    }

    private void TryInitializeController()
    {
        if (!Application.isPlaying || controller != null)
            return;

        debugContainer = new DiContainer(
            new[] { ProjectContext.Instance.Container }
        );

        debugContainer.BindChunkDebugTools();

        controller = debugContainer.Resolve<ChunkDebugController>();
    }

    private void OnGUI()
    {
        DrawHeader();

        EditorGUILayout.Space(8);

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox(
                "Запустите игру (Play Mode), чтобы использовать инструменты отладки.",
                MessageType.Info
            );

            return;
        }

        DrawChunkSettings();

        EditorGUILayout.Space(8);

        DrawNavigationTools();

        EditorGUILayout.Space(4);

        DrawContoursTools();

        EditorGUILayout.Space(4);

        DrawOtherTools();

        GUILayout.FlexibleSpace();

        DrawStatusBar();
    }

    private void DrawContoursTools()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        showContoursSection = EditorGUILayout.Foldout(
            showContoursSection,
            "Contours Debugging",
            true
        );

        if (showContoursSection)
        {
            EditorGUILayout.Space(4);

            EditorGUILayout.LabelField(
                "Navigation Contours",
                EditorStyles.boldLabel
            );

            if (GUILayout.Button("Request Contours", GUILayout.Height(30)))
            {
                RequestContours();
            }

            if (GUILayout.Button("Clear Contours Visualization"))
            {
                ClearContoursVisualization();
            }
        }

        EditorGUILayout.EndVertical();
    }

    private void ClearContoursVisualization()
    {
        if (controller == null)
        {
            statusMessage = "Controller is not initialized.";
            Repaint();
            return;
        }

        controller.ClearContoursVisualization();

        statusMessage = controller.Status;

        Repaint();
    }

    private async void RequestContours()
    {
        if (controller == null)
        {
            statusMessage = "Controller is not initialized.";
            Repaint();
            return;
        }

        if (controller.IsBusy)
            return;

        Vector2Int chunk = selectedChunk;

        statusMessage = $"Requesting contours for chunk {chunk}...";
        Repaint();

        try
        {
            await controller.RequestContoursAsync(chunk);

            statusMessage = controller.Status;
        }
        catch (System.Exception exception)
        {
            statusMessage = $"Error: {exception.Message}";
            Debug.LogException(exception);
        }
        finally
        {
            Repaint();
        }
    }

    private void DrawHeader()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        GUILayout.Label(
            "CHUNK DEBUGGER",
            EditorStyles.boldLabel
        );

        EditorGUILayout.LabelField(
            "Инструменты отладки игрового мира",
            EditorStyles.miniLabel
        );

        EditorGUILayout.EndVertical();
    }

    private void DrawChunkSettings()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        GUILayout.Label("Chunk Settings", EditorStyles.boldLabel);

        EditorGUILayout.Space(4);

        selectedChunk = EditorGUILayout.Vector2IntField(
            "Chunk Coordinates",
            selectedChunk
        );

        EditorGUILayout.EndVertical();
    }

    private void DrawNavigationTools()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        showNavigationSection = EditorGUILayout.Foldout(
            showNavigationSection,
            "Navigation",
            true
        );

        if (showNavigationSection)
        {
            EditorGUILayout.Space(4);

            EditorGUILayout.LabelField(
                "NavMesh Debugging",
                EditorStyles.boldLabel
            );

            if (GUILayout.Button("Request NavMesh", GUILayout.Height(30)))
            {
                RequestNavMesh();
            }

            if (GUILayout.Button("Clear NavMesh Visualization"))
            {
                ClearNavMeshVisualization();
            }
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawOtherTools()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        showOtherToolsSection = EditorGUILayout.Foldout(
            showOtherToolsSection,
            "Other Debug Tools",
            true
        );

        if (showOtherToolsSection)
        {
            EditorGUILayout.Space(4);

            EditorGUILayout.LabelField(
                "Дополнительные инструменты появятся здесь.",
                EditorStyles.centeredGreyMiniLabel
            );
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawStatusBar()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        EditorGUILayout.LabelField(
            "Status",
            EditorStyles.boldLabel
        );

        EditorGUILayout.LabelField(statusMessage, EditorStyles.miniLabel);

        EditorGUILayout.EndVertical();
    }

    // Navigation
    private async void RequestNavMesh()
    {
        if (controller == null)
        {
            statusMessage = "Controller is not initialized.";
            Repaint();
            return;
        }

        if (controller.IsBusy)
            return;

        statusMessage = $"Requesting NavMesh for chunk {selectedChunk}...";
        Repaint();

        try
        {
            await controller.RequestNavMeshAsync(selectedChunk);

            // Получаем результат выполнения операции.
            statusMessage = controller.Status;
        }
        catch (System.Exception exception)
        {
            statusMessage = $"Error: {exception.Message}";
            Debug.LogException(exception);
        }
        finally
        {
            Repaint();
        }
    }

    private void ClearNavMeshVisualization()
    {
        if (controller == null)
        {
            statusMessage = "Controller is not initialized.";
            Repaint();
            return;
        }

        controller.Clear();

        statusMessage = controller.Status;

        Repaint();
    }
}
}