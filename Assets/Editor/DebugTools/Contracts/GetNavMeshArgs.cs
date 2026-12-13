namespace Editor.DebugTools.Contracts
{
    public struct GetNavMeshArgs
    {
        public int x;
        public int z;

        public GetNavMeshArgs(int x, int z)
        {
            this.x = x;
            this.z = z;
        }
    }
}