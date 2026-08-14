namespace SimpleTransistors
{
    public class TileEntityTransistorAnd : TileEntityTransistorBase
    {
        public TileEntityTransistorAnd(Chunk _chunk) : base(_chunk)
        {
        }

        public override PowerItem CreatePowerItem()
        {
            return new TransistorAnd { TriggerType = PowerTrigger.TriggerTypes.Switch };
        }
    }
}