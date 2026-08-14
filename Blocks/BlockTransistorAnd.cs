namespace SimpleTransistors
{
    public class BlockTransistorAnd : BlockTransistorBase
    {
        public override TileEntityPowered CreateTileEntity(Chunk chunk)
        {
            return new TileEntityTransistorAnd(chunk);
        }
    }
}