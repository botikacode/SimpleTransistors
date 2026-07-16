namespace SimpleTransistors
{
    public abstract class TileEntityTransistorBase : TileEntityPoweredTrigger
    {
        private bool hasConditionalSourcesCached;

        protected TileEntityTransistorBase(Chunk _chunk) : base(_chunk)
        {
        }

        public bool HasConditionalSourcesForUI
        {
            get { return this.hasConditionalSourcesCached; }
        }

        public void SetHasConditionalSourcesCached(bool value)
        {
            this.hasConditionalSourcesCached = value;
        }

        public override void write(PooledBinaryWriter _bw, TileEntity.StreamModeWrite _eStreamMode)
        {
            base.write(_bw, _eStreamMode);
            if (_eStreamMode == TileEntity.StreamModeWrite.ToClient)
            {
                TransistorBase transistor = this.GetPowerItem() as TransistorBase;
                bool value = transistor != null && transistor.HasConditionalSources;
                _bw.BaseStream.WriteByte((byte)(value ? 1 : 0));
            }
        }

        public override void read(PooledBinaryReader _br, TileEntity.StreamModeRead _eStreamMode)
        {
            base.read(_br, _eStreamMode);
            if (_eStreamMode == TileEntity.StreamModeRead.FromServer)
            {
                this.hasConditionalSourcesCached = _br.ReadBoolean();
            }
        }
    }
}