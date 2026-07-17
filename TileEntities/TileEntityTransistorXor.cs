namespace SimpleTransistors
{
    public class TileEntityTransistorXor : TileEntityTransistorBase
    {
        public TileEntityTransistorXor(Chunk _chunk) : base(_chunk)
        {
        }

        public override PowerItem CreatePowerItem()
        {
            return new TransistorXor { TriggerType = PowerTrigger.TriggerTypes.Switch };
        }
    }
}