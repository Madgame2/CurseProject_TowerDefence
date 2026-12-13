using Editor.DebugTools.Service.ChunkDebug;
using Zenject;

namespace Editor.DebugTools
{
    public static class DebugToolsInstallerExtensions
    {
        public static void BindChunkDebugTools(this DiContainer container)
        {
            // Services
            container.Bind<IChunkDebugService>()
                .To<ChunkDebugService>()
                .AsSingle();

            // Controllers
            container.Bind<ChunkDebugController>()
                .AsSingle();
        }
    }
}