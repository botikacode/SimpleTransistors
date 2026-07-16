namespace SimpleTransistors
{
    public class TileEntityTransistorNor : TileEntityTransistorBase
    {
        public TileEntityTransistorNor(Chunk _chunk) : base(_chunk)
        {
        }

        public override PowerItem CreatePowerItem()
        {
            return new TransistorNor { TriggerType = PowerTrigger.TriggerTypes.Switch };
        }
    }
}