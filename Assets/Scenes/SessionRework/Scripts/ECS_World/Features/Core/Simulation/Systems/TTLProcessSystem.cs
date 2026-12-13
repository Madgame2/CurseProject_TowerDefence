using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Features.Coponents;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Systems
{
    public class TTLProcessSystem: IFixedSystem
    {
        public World World { get; set; }

        private Filter _filter;
        private Stash<TTLComponent> _ttlStash;

        public TTLProcessSystem(World world)
        {
            World = world;
        }

        public void OnAwake()
        {
            _filter = World.Filter
                .With<TTLComponent>()
                .Build();
            
            _ttlStash = World.GetStash<TTLComponent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in _filter)
            {
                ref var ttlComponent = ref _ttlStash.Get(entity);
                
                ttlComponent.TTL -= deltaTime;
            }
        }
        
        public void Dispose()
        {
            
        }
    }
}