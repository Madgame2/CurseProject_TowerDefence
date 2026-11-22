using Scenes.SessionRework.Scripts.Services.Replication.Events.Spawn.Payload;
using Scenes.SessionRework.Scripts.Services.Replication.Models;
using Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Spawn.Modules.Base;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Spawn.Modules
{
    public class NpcSpawnModule : ISpawnModule
    {
        public ObjectType ObjectType => ObjectType.Npc;
        public void Spawn(uint objectId, SpawnPayload payload)
        {
            var npcSpawnPayload = payload.npcPayload;
            
            var npcView = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            
            npcView.transform.position = npcSpawnPayload.Position;
            npcView.transform.rotation = npcSpawnPayload.Rotation;
        }
    }
}