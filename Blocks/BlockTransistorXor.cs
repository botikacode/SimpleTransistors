namespace SimpleTransistors
{
    public class BlockTransistorXor : BlockTransistorBase
    {
        public override TileEntityPowered CreateTileEntity(Chunk chunk)
        {
            return new TileEntityTransistorXor(chunk);
        }
    }
}