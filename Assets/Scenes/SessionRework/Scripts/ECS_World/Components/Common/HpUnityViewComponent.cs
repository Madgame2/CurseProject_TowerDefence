using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.Services.HelthPoints;

namespace Scenes.SessionRework.Scripts.ECS_World.Components.Common
{
    public struct HpUnityViewComponent : IComponent
    {
        public IHealthPointView HealthPointView;
    }
}