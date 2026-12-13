using Scenes.SessionRework.Scripts.ECS_World.Features.Core.Projectiles.Services.ProjectileController.Interfaces;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.Projectiles.Services.ProjectileController.Base.Stateless
{
    public abstract class StatelessProjectileController : IProjectileController
    {
        public abstract void ProcessHit(Scellecs.Morpeh.Entity projectileEntity, Scellecs.Morpeh.Entity hitEntity);
        public abstract void ProcessHit(Scellecs.Morpeh.Entity projectileEntity);

        public abstract void ProcessDespawn(Scellecs.Morpeh.Entity projectileEntity);
    }
}