namespace SimpleTransistors
{
    public class BlockTransistorNand : BlockTransistorBase
    {
        public override TileEntityPowered CreateTileEntity(Chunk chunk)
        {
            return new TileEntityTransistorNand(chunk);
        }
    }
}