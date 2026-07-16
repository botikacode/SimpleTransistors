namespace SimpleTransistors
{
    public class TileEntityTransistorOr : TileEntityTransistorBase
    {
        public TileEntityTransistorOr(Chunk _chunk) : base(_chunk)
        {
        }

        public override PowerItem CreatePowerItem()
        {
            return new TransistorOr { TriggerType = PowerTrigger.TriggerTypes.Switch };
        }
    }
}