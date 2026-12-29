using System.Collections.Generic;

namespace SimpleTransistors
{
    public abstract class TileEntityTransistorBase : TileEntityPoweredTrigger
    {
        private static readonly Vector3i EmptySlot = new Vector3i(0, -9999, 0);

        // Cached positions of the conditional sources, synced server->client
        // over the ToClient/FromServer channel. The client never has its own
        // PowerItem instance (see TileEntityPowered.InitializePowerData,
        // which only populates PowerItem when IsServer), so both UI code and
        // wire-drawing code on a remote client must read these cached
        // positions instead of GetPowerItem().
        private Vector3i cachedConditionalSourceAPos = EmptySlot;
        private Vector3i cachedConditionalSourceBPos = EmptySlot;

        // Our own separate wire visuals for the conditional connections -
        // never mixed into vanilla's own currentWireNodes list, since
        // DrawWires() clears and rebuilds THAT list from wireDataList every
        // time it runs. See WireVisualPatches for how this is populated.
        public readonly List<IWireNode> ConditionalWireNodes = new List<IWireNode>();

        protected TileEntityTransistorBase(Chunk _chunk) : base(_chunk)
        {
        }

        public bool HasConditionalSourcesForUI
        {
            get { return this.cachedConditionalSourceAPos.y != -9999 || this.cachedConditionalSourceBPos.y != -9999; }
        }

        public Vector3i CachedConditionalSourceAPos
        {
            get { return this.cachedConditionalSourceAPos; }
        }

        public Vector3i CachedConditionalSourceBPos
        {
            get { return this.cachedConditionalSourceBPos; }
        }

        public override void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
        {
            base.write(_bw, _eStreamMode);
            if (_eStreamMode == StreamModeWrite.ToClient)
            {
                TransistorBase transistor = this.GetPowerItem() as TransistorBase;
                Vector3i posA = (transistor != null && transistor.ConditionalSourceA != null) ? transistor.ConditionalSourceA.Position : EmptySlot;
                Vector3i posB = (transistor != null && transistor.ConditionalSourceB != null) ? transistor.ConditionalSourceB.Position : EmptySlot;
                // StreamUtils.Write has its own small overload set (Vector3i,
                // Vector3, etc.), separate from PooledBinaryWriter's own
                // 19-overload Write() group (the one needing a
                // ReadOnlySpan<T> reference we don't have) - so this should
                // compile without the BaseStream.WriteByte workaround we
                // needed for the old single-bool version. Vanilla itself
                // calls this exact pattern (StreamUtils.Write(_bw,
                // somePosition) with a PooledBinaryWriter) in
                // TileEntityPowered.write, so it's a safe bet, but not
                // independently verified from OUR project - watch for a
                // CS0518 here on first compile.
                StreamUtils.Write(_bw, posA);
                StreamUtils.Write(_bw, posB);
            }
        }

        public override void read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
        {
            base.read(_br, _eStreamMode);
            if (_eStreamMode == StreamModeRead.FromServer)
            {
                this.cachedConditionalSourceAPos = StreamUtils.ReadVector3i(_br);
                this.cachedConditionalSourceBPos = StreamUtils.ReadVector3i(_br);
                this.wiresDirty = true;
                this.DrawWires();
            }
        }

        public void SetCachedConditionalSourcePositions(Vector3i posA, Vector3i posB)
        {
            this.cachedConditionalSourceAPos = posA;
            this.cachedConditionalSourceBPos = posB;
        }

        public void RefreshLed()
        {
            this.RefreshLed(this.IsPowered, this.IsTriggered);
        }

        public void RefreshLed(bool powered, bool on)
        {
            BlockTransistorBase blk = this.block as BlockTransistorBase;
            if (blk == null) return;
            TransistorLed.Apply(this.ToWorldPos(), powered, on, blk.LedOnColor, blk.LedOffColor);
        }
    }
}