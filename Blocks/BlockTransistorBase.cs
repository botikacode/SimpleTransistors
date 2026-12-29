using UnityEngine;

namespace SimpleTransistors
{
    public abstract class BlockTransistorBase : BlockPowered
    {
        public virtual Color LedOnColor { get { return new Color(0f, 0.85f, 0.75f); } }  // turquoise
        public virtual Color LedOffColor { get { return new Color(1f, 0.55f, 0f); } }    // amber

        private const string CmdTake = "take";
        private const int RemoveConditionFlag = 8;

        // TODO: this mod's own Localization.csv entries aren't resolving yet,
        // reusing a vanilla key as a stopgap.
        private const string CmdRemoveCondition = "remove";

        protected BlockTransistorBase()
        {
            this.HasTileEntity = true;
        }

        public abstract override TileEntityPowered CreateTileEntity(Chunk chunk);

        public override void OnBlockAdded(WorldBase _world, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue, PlatformUserIdentifierAbs _addedByPlayer)
        {
            base.OnBlockAdded(_world, _chunk, _blockPos, _blockValue, _addedByPlayer);
            if (!(_world.GetTileEntity(_blockPos) is TileEntityTransistorBase))
            {
                TileEntityTransistorBase tileEntityTransistor = this.CreateTileEntity(_chunk) as TileEntityTransistorBase;
                tileEntityTransistor.SetDisableModifiedCheck(true);
                tileEntityTransistor.localChunkPos = World.toBlock(_blockPos);
                if (_addedByPlayer != null)
                {
                    tileEntityTransistor.SetOwner(_addedByPlayer);
                }
                tileEntityTransistor.InitializePowerData();
                _chunk.AddTileEntity(tileEntityTransistor);
                tileEntityTransistor.SetDisableModifiedCheck(false);
                if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
                {
                    tileEntityTransistor.SetModified();
                }
            }
        }

        public override bool HasBlockActivationCommands(WorldBase _world, BlockValue _blockValue, Vector3i _blockPos, EntityAlive _entityFocusing)
        {
            return true;
        }

        public override BlockActivationCommand[] GetBlockActivationCommands(WorldBase _world, BlockValue _blockValue, Vector3i _blockPos, EntityAlive _entityFocusing)
        {
            TileEntityTransistorBase tileEntity = _world.GetTileEntity(_blockPos) as TileEntityTransistorBase;
            bool hasCondition;

            if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
            {
                TransistorBase transistor = tileEntity != null ? tileEntity.GetPowerItem() as TransistorBase : null;
                hasCondition = transistor != null && transistor.HasConditionalSources;
            }
            else
            {
                hasCondition = tileEntity != null && tileEntity.HasConditionalSourcesForUI;
            }

            bool ownsClaim = _world.IsMyLandProtectedBlock(_blockPos, _world.GetGameManager().GetPersistentLocalPlayer());

            this.cmds[0].enabled = hasCondition && ownsClaim;
            this.cmds[1].enabled = (ownsClaim && this.TakeDelay > 0f);
            return this.cmds;
        }

        public override bool OnBlockActivated(string _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player)
        {
            if (_commandName == CmdRemoveCondition)
            {
                BlockValue newValue = _blockValue;
                newValue.meta = (byte)(newValue.meta | RemoveConditionFlag);
                _world.SetBlockRPC(_blockPos, newValue);
                return true;
            }
            if (_commandName == CmdTake)
            {
                base.takeItemWithTimer(_blockPos, _blockValue, _player, this.TakeDelay);
                return true;
            }
            return false;
        }

        public override void OnBlockValueChanged(WorldBase _world, Chunk _chunk, Vector3i _blockPos, BlockValue _oldBlockValue, BlockValue _newBlockValue)
        {
            base.OnBlockValueChanged(_world, _chunk, _blockPos, _oldBlockValue, _newBlockValue);

            bool flagWasJustSet = (_oldBlockValue.meta & RemoveConditionFlag) == 0
                && (_newBlockValue.meta & RemoveConditionFlag) != 0;
            if (!flagWasJustSet)
            {
                return;
            }

            if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
            {
                return;
            }

            TileEntityTransistorBase tileEntity = _world.GetTileEntity(_blockPos) as TileEntityTransistorBase;
            TransistorBase transistor = tileEntity != null ? tileEntity.GetPowerItem() as TransistorBase : null;
            if (transistor != null && transistor.HasConditionalSources)
            {
                transistor.RemoveAllConditionalSources();
                if (tileEntity != null)
                {
                    tileEntity.SetModified();
                    tileEntity.DrawWires();
                }
            }

            BlockValue clearedValue = _newBlockValue;
            clearedValue.meta = (byte)(clearedValue.meta & ~RemoveConditionFlag);
            _world.SetBlockRPC(_blockPos, clearedValue);
        }

        private new BlockActivationCommand[] cmds = new BlockActivationCommand[]
        {
            new BlockActivationCommand(CmdRemoveCondition, "x", true, false, null),
            new BlockActivationCommand(CmdTake, "hand", false, false, null)
        };

        public override void OnBlockEntityTransformAfterActivated(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, BlockEntityData _ebcd)
        {
            base.OnBlockEntityTransformAfterActivated(_world, _blockPos, _blockValue, _ebcd);
            TileEntityTransistorBase te = _world.GetTileEntity(_blockPos) as TileEntityTransistorBase;
            if (te != null) te.RefreshLed();
        }
    }
}