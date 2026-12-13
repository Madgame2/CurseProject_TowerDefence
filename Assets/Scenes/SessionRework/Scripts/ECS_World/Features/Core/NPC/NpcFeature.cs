using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Systems;
using Zenject;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC
{
    public static class NpcFeature
    {
        public static void AddFeature(World world, SystemsGroup group, DiContainer container)
        {   
            AddSystems(world, group, container);
        }

        private static void AddSystems(World world, SystemsGroup group, DiContainer container)
        {
            group.AddSystem(container.Instantiate<SpawnUnityViewSystem>());
            group.AddSystem(container.Instantiate<SyncNpcVelocityStatesWithUnityViewSystem>());
            group.AddSystem(container.Instantiate<SyncNpcWithUnityWorldSystem>());
            group.AddSystem(container.Instantiate<NpcDespawnSystem>());
        }
    }
}