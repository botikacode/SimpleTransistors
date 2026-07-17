using HarmonyLib;
using UnityEngine;

namespace SimpleTransistors
{
    /// <summary>
    /// Draws a green wire for each connected conditional source, alongside
    /// (not instead of) the normal wires vanilla DrawWires() already draws
    /// for Parent/Children.
    /// </summary>
    [HarmonyPatch(typeof(TileEntityPowered), "DrawWires")]
    public class TileEntityPowered_DrawWires_Patch
    {
        static void Postfix(TileEntityPowered __instance)
        {
            TileEntityTransistorBase transistorTE = __instance as TileEntityTransistorBase;
            if (transistorTE == null || __instance.BlockTransform == null)
            {
                return;
            }

            ReturnConditionalWireNodes(transistorTE);

            Vector3i posA;
            Vector3i posB;
            GetConditionalSourcePositions(transistorTE, out posA, out posB);

            WireManager instance = WireManager.Instance;
            bool showPulse = instance.ShowPulse;
            bool wiresShowing = instance.WiresShowing;

            AddConditionalWireIfPresent(transistorTE, posA, showPulse, wiresShowing);
            AddConditionalWireIfPresent(transistorTE, posB, showPulse, wiresShowing);
        }

        private static void GetConditionalSourcePositions(TileEntityTransistorBase transistorTE, out Vector3i posA, out Vector3i posB)
        {
            Vector3i emptySlot = new Vector3i(0, -9999, 0);
            if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
            {
                TransistorBase transistor = transistorTE.GetPowerItem() as TransistorBase;
                posA = (transistor != null && transistor.ConditionalSourceA != null) ? transistor.ConditionalSourceA.Position : emptySlot;
                posB = (transistor != null && transistor.ConditionalSourceB != null) ? transistor.ConditionalSourceB.Position : emptySlot;
            }
            else
            {
                posA = transistorTE.CachedConditionalSourceAPos;
                posB = transistorTE.CachedConditionalSourceBPos;
            }
        }

        private static void AddConditionalWireIfPresent(TileEntityTransistorBase transistorTE, Vector3i sourcePos, bool showPulse, bool wiresShowing)
        {
            if (sourcePos.y == -9999)
            {
                return;
            }

            TileEntityPowered sourceTE = GameManager.Instance.World.GetTileEntity(sourcePos) as TileEntityPowered;
            Vector3 sourceOffset = new Vector3(0.5f, 0.5f, 0.5f);
            if (sourceTE != null)
            {
                sourceOffset += sourceTE.GetWireOffset();
            }

            IWireNode wireNode = WireManager.Instance.GetWireNodeFromPool();
            wireNode.SetStartPosition(sourcePos.ToVector3());
            wireNode.SetStartPositionOffset(sourceOffset);
            wireNode.SetEndPosition(transistorTE.BlockTransform.position + Origin.position);
            wireNode.SetEndPositionOffset(transistorTE.GetWireOffset());
            wireNode.SetPulseColor(Color.red);
            wireNode.BuildMesh();
            wireNode.TogglePulse(showPulse);
            wireNode.SetVisible(wiresShowing);

            transistorTE.ConditionalWireNodes.Add(wireNode);
        }

        private static void ReturnConditionalWireNodes(TileEntityTransistorBase transistorTE)
        {
            foreach (IWireNode wireNode in transistorTE.ConditionalWireNodes)
            {
                WireManager.Instance.ReturnToPool(wireNode);
            }
            transistorTE.ConditionalWireNodes.Clear();
        }
    }

    /// <summary>
    /// Mirrors vanilla's own RemoveWires() so our conditional wire nodes are
    /// also released back to the pool when the TileEntity is removed or its
    /// chunk unloads - without this, that scenario leaks WireNode instances.
    /// </summary>
    [HarmonyPatch(typeof(TileEntityPowered), "RemoveWires")]
    public class TileEntityPowered_RemoveWires_Patch
    {
        static void Postfix(TileEntityPowered __instance)
        {
            TileEntityTransistorBase transistorTE = __instance as TileEntityTransistorBase;
            if (transistorTE == null)
            {
                return;
            }
            foreach (IWireNode wireNode in transistorTE.ConditionalWireNodes)
            {
                WireManager.Instance.ReturnToPool(wireNode);
            }
            transistorTE.ConditionalWireNodes.Clear();
        }
    }

    [HarmonyPatch(typeof(PowerManager), "RemovePowerNode")]
    public class PowerManager_RemovePowerNode_Patch
    {
        static void Prefix(PowerManager __instance, PowerItem node)
        {
            foreach (PowerTrigger trigger in __instance.PowerTriggers)
            {
                TransistorBase transistor = trigger as TransistorBase;
                if (transistor == null)
                {
                    continue;
                }

                bool wasSourceA = transistor.ConditionalSourceA == node;
                bool wasSourceB = transistor.ConditionalSourceB == node;
                if (!wasSourceA && !wasSourceB)
                {
                    continue;
                }

                if (wasSourceA)
                {
                    transistor.ConditionalSourceA = null;
                }
                if (wasSourceB)
                {
                    transistor.ConditionalSourceB = null;
                }
                if (!transistor.HasConditionalSources)
                {
                    transistor.IsTriggered = false;
                }

                if (transistor.TileEntity != null)
                {
                    transistor.TileEntity.SetModified();
                    transistor.TileEntity.DrawWires();
                }
            }
        }
    }

    // KNOWN ISSUE (not fixed, root cause not confirmed as ours): if a
    // Transistor ever had a conditional source connected and later
    // disconnected (even cleanly, via the "remove condition" UI), then
    // later gets destroyed itself, the wire that fed it from its primary
    // power source can remain visually stuck for other players until they
    // reconnect - the underlying PowerItem/electrical state is correctly
    // disconnected, this is purely a stale-mesh visual artifact. Suspected
    // to be related to a pre-existing vanilla bug in
    // TileEntityPowered.DrawWires()'s trailing cleanup loop (indexes
    // currentWireNodes[num] instead of [k]), only exposed by this mod's
    // pattern of repeated wire-node pool churn from conditional
    // connect/disconnect cycles. Investigated at length without a
    // conclusive fix - documented here rather than left silent.
}