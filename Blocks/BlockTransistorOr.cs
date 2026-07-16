namespace SimpleTransistors
{
    public class BlockTransistorOr : BlockTransistorBase
    {
        public override TileEntityPowered CreateTileEntity(Chunk chunk)
        {
            return new TileEntityTransistorOr(chunk);
        }
    }
}