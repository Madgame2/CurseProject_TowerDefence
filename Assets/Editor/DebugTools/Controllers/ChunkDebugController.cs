using System;
using System.Threading.Tasks;
using Editor.DebugTools.Service.ChunkDebug;
using Editor.DebugTools.Service.ChunkDebug.Models;
using Editor.DebugTools.Service.CountoursRenderer;
using Editor.DebugTools.Service.NavMeshRederer;
using UnityEngine;

namespace Editor.DebugTools
{
    public class ChunkDebugController : IDisposable
    {
        private readonly IChunkDebugService service;
        private readonly NavMeshDebugRenderer renderer;
        private readonly ContoursDebugRenderer contoursRenderer;


        public bool IsBusy { get; private set; }

        public string Status { get; private set; } = "Ready";

        public ChunkDebugController(IChunkDebugService service)
        {
            this.service = service
                           ?? throw new ArgumentNullException(nameof(service));

            renderer = new NavMeshDebugRenderer();
            contoursRenderer = new ContoursDebugRenderer();

        }
        
        
        public async Task RequestNavMeshAsync(Vector2Int chunk)
        {
            if (IsBusy)
                return;

            IsBusy = true;
            Status = "Requesting NavMesh...";

            try
            {
                NavMeshDebugData result =
                    await service.GetNavMeshAsync(chunk);

                renderer.SetData(result);

                Status = "NavMesh received successfully.";
            }
            catch (Exception exception)
            {
                Status = $"Error: {exception.Message}";
                Debug.LogException(exception);
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void Clear()
        {
            renderer.Clear();
            Status = "Visualization cleared.";
        }

        public void Dispose()
        {
            renderer.Dispose();
            contoursRenderer.Dispose();
        }

        public async Task RequestContoursAsync(Vector2Int chunk)
        {
            if (IsBusy)
                return;

            IsBusy = true;
            Status = "Requesting contours...";

            try
            {
                NavContoursDebugData result =
                    await service.GetContoursAsync(chunk);

                contoursRenderer.SetData(result);

                Status = "Contours received successfully.";
            }
            catch (Exception exception)
            {
                Status = $"Error: {exception.Message}";
                Debug.LogException(exception);
            }
            finally
            {
                IsBusy = false;
            }
        }


        public void ClearContoursVisualization()
        {
            contoursRenderer.Clear();
            Status = "Contours visualization cleared.";
        }
    }
}