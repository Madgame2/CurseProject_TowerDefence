using Scenes.SessionRework.Characters.Skadi.Projectiles.Controllers;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.Projectiles.Services.ProjectileController.Base.Stateless;
using Zenject;

namespace Scenes.SessionRework.Characters.Skadi.ExtentionMethods
{
    public static class SkadiDIContainerExtentionsMethods
    {

        public static void AddSkadiCharacter(this DiContainer container)
        {
            container.Bind<BaseArrowControllerStateless>()
                .AsSingle();

            container.Bind<StatelessProjectileController>()
                .To<BaseArrowControllerStateless>()
                .FromResolve();

            container.Bind<IInitializable>()
                .To<BaseArrowControllerStateless>()
                .FromResolve();
        }
    }
}