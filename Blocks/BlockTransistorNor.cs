namespace SimpleTransistors
{
    public class BlockTransistorNor : BlockTransistorBase
    {
        public override TileEntityPowered CreateTileEntity(Chunk chunk)
        {
            return new TileEntityTransistorNor(chunk);
        }
    }
}