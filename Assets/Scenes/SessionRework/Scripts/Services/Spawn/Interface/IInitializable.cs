namespace Scenes.SessionRework.Scripts.Services.Spawn.Interface
{
    public interface IInitializable<TArgs>
    {
        void Initialize(TArgs args);
    }
}