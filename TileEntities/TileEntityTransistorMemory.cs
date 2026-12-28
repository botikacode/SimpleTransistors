namespace SimpleTransistors
{
    public class TileEntityTransistorMemory : TileEntityTransistorBase
    {
        public TileEntityTransistorMemory(Chunk _chunk) : base(_chunk)
        {
        }

        public override PowerItem CreatePowerItem()
        {
            return new TransistorMemory { TriggerType = PowerTrigger.TriggerTypes.Switch };
        }
    }
}