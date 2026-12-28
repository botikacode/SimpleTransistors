namespace SimpleTransistors
{
    public class BlockTransistorMemory : BlockTransistorBase
    {
        public override TileEntityPowered CreateTileEntity(Chunk chunk)
        {
            return new TileEntityTransistorMemory(chunk);
        }
    }
}