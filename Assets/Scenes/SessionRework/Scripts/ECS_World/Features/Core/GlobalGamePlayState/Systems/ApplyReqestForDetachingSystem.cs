using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.CommonComponents;
using Zenject;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.GlobalGamePlayState.Systems
{
    public class ApplyReqestForDetachingSystem : ISystem
    {
        public World World { get; set; }

        private Filter _filter;
        private Stash<RequestForDetatch> _requestStash;
        private Stash<DetachedFromUnityWorldTag> _detachedFromUnityWorldTagStash;
        
        public ApplyReqestForDetachingSystem(World world)
        {
            World = world;
        }
        
        public void OnAwake()
        {
            _filter = World.Filter
                .Without<RequestForDetatch>()
                .Build();
            
            _detachedFromUnityWorldTagStash =World.GetStash<DetachedFromUnityWorldTag>();
            _requestStash = World.GetStash<RequestForDetatch>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in _filter)
            {
                _detachedFromUnityWorldTagStash.Set(entity);
                _requestStash.Remove(entity);
            }
        }
        
        public void Dispose()
        {
            
        }

    }
}