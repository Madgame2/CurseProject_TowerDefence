using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.Despawn.Systems;
using Zenject;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.Despawn
{
    public static class DespawnFeature
    {
        public static void AddFeature(World world, SystemsGroup group, DiContainer container)
        {
            AddSystems(world, group, container);
        }

        private static void AddSystems(World world, SystemsGroup group, DiContainer container)
        {
            group.AddSystem(container.Instantiate<DespawnSystem>());
        }
    }
}