namespace SimpleTransistors
{
    public class TileEntityTransistorNand : TileEntityTransistorBase
    {
        public TileEntityTransistorNand(Chunk _chunk) : base(_chunk)
        {
        }

        public override PowerItem CreatePowerItem()
        {
            return new TransistorNand { TriggerType = PowerTrigger.TriggerTypes.Switch };
        }
    }
}