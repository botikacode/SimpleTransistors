using System;
using System.Collections.Generic;
using HarmonyLib;

namespace SimpleTransistors
{
    [HarmonyPatch(typeof(TileEntity), "InstantiateFromRead")]
    public class TileEntity_InstantiateFromRead_Patch
    {
        // Maps each concrete BlockTransistor subclass to a factory that
        // creates the matching TileEntityTransistor subclass.
        private static readonly Dictionary<Type, Func<Chunk, TileEntityTransistorBase>> VariantFactories =
            new Dictionary<Type, Func<Chunk, TileEntityTransistorBase>>
        {
            { typeof(BlockTransistorOr), chunk => new TileEntityTransistorOr(chunk) },
            { typeof(BlockTransistorNor), chunk => new TileEntityTransistorNor(chunk) },
            { typeof(BlockTransistorXor), chunk => new TileEntityTransistorXor(chunk) },
            { typeof(BlockTransistorAnd), chunk => new TileEntityTransistorAnd(chunk) },
            { typeof(BlockTransistorNand), chunk => new TileEntityTransistorNand(chunk) },
            { typeof(BlockTransistorMemory), chunk => new TileEntityTransistorMemory(chunk) },
        };

        static void Postfix(ref TileEntity __result, PooledBinaryReader _br, StreamModeRead _eStreamMode, TileEntityType _type, Chunk _chunk)
        {
            if (_type != TileEntityType.Trigger)
            {
                return;
            }

            TileEntityPoweredTrigger source = __result as TileEntityPoweredTrigger;
            if (source == null || source.GetType() != typeof(TileEntityPoweredTrigger))
            {
                return;
            }

            Func<Chunk, TileEntityTransistorBase> factory;
            if (source.block == null || !VariantFactories.TryGetValue(source.block.GetType(), out factory))
            {
                return;
            }

            TileEntityTransistorBase replacement = factory(_chunk);

            replacement.localChunkPos = source.localChunkPos;
            replacement.isPlayerPlaced = source.isPlayerPlaced;
            replacement.PowerItemType = source.PowerItemType;
            replacement.needBlockData = source.needBlockData;
            replacement.wireDataList = source.wireDataList;
            replacement.parentPosition = source.parentPosition;
            replacement.isPowered = source.isPowered;
            replacement.activateDirty = source.activateDirty;
            replacement.wiresDirty = source.wiresDirty;
            replacement.CenteredPitch = source.CenteredPitch;
            replacement.CenteredYaw = source.CenteredYaw;
            if (_eStreamMode == StreamModeRead.FromServer)
            {
                Vector3i posA = StreamUtils.ReadVector3i(_br);
                Vector3i posB = StreamUtils.ReadVector3i(_br);
                replacement.SetCachedConditionalSourcePositions(posA, posB);
            }

            __result = replacement;
        }
    }
}