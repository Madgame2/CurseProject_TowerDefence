using System;
using System.Threading.Tasks;
using Common.Services.Net.Interfaces;
using Editor.DebugTools.Contracts;
using Editor.DebugTools.DTO;
using Editor.DebugTools.Service.ChunkDebug.Models;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Zenject;

namespace Editor.DebugTools.Service.ChunkDebug
{
    public class ChunkDebugService : IChunkDebugService
    {
        [Inject] private readonly INetworkClient _networkClient;
        
        public async Task<NavMeshDebugData> GetNavMeshAsync(Vector2Int chunk)
        {
            var response = await _networkClient.SendRequestByTCP(
                "Debug/GetNavMesh",
                new GetNavMeshArgs(chunk.x, chunk.y)
            );

            if (response.Code != 200)
                throw new Exception($"GetNavMesh failed. Code: {response.Code}");

            if (response.Data is not JObject json)
                throw new InvalidCastException(
                    $"Expected JObject, but received {response.Data?.GetType().FullName ?? "null"}");

            NavTilePayload payload = json.ToObject<NavTilePayload>();

            return NavMeshDebugMapper.Map(payload);
        }

        public async Task<NavContoursDebugData> GetContoursAsync(Vector2Int chunk)
        {
            var response = await _networkClient.SendRequestByTCP(
                "Debug/GetNavAres",
                new GetNavMeshArgs(chunk.x, chunk.y)
            );

            if (response.Code != 200)
                throw new Exception($"GetNavAreas failed. Code: {response.Code}");

            if (response.Data is not JObject json)
                throw new InvalidCastException(
                    $"Expected JObject, but received {response.Data?.GetType().FullName ?? "null"}");

            NavContoursPayload payload = json.ToObject<NavContoursPayload>();

            if (payload == null)
                throw new InvalidCastException("Failed to deserialize NavContoursPayload.");

            return NavContoursDebugMapper.Map(payload);
        }
    }
}