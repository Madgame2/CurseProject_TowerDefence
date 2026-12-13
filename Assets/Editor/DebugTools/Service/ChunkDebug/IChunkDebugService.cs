using System.Threading.Tasks;
using Editor.DebugTools.Service.ChunkDebug.Models;
using UnityEngine;

namespace Editor.DebugTools.Service.ChunkDebug
{
    public interface IChunkDebugService
    {
        Task<NavMeshDebugData> GetNavMeshAsync(Vector2Int chunk);
        Task<NavContoursDebugData> GetContoursAsync(Vector2Int chunk);
    }
}