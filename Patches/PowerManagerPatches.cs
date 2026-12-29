using System.Collections.Generic;
using HarmonyLib;

namespace SimpleTransistors
{
    [HarmonyPatch(typeof(PowerManager), "AddPowerNode")]
    public class PowerManager_AddPowerNode_Patch
    {
        // Maps each Transistor variant's block name to a factory that
        // creates a fresh instance of the matching TransistorBase subclass.
        private static readonly Dictionary<string, System.Func<TransistorBase>> VariantFactories =
            new Dictionary<string, System.Func<TransistorBase>>
            {
                { "transistorOr", () => new TransistorOr() },
                { "transistorNor", () => new TransistorNor() },
                { "transistorXor", () => new TransistorXor() },
                { "transistorAnd", () => new TransistorAnd() },
                { "transistorNand", () => new TransistorNand() },
                { "transistorMemory", () => new TransistorMemory() },
            };

        private static Dictionary<int, System.Func<TransistorBase>> factoryByBlockId;

        static void Prefix(ref PowerItem node, PowerItem parent)
        {
            if (node.GetType() != typeof(PowerTrigger))
            {
                return;
            }

            EnsureFactoryMapBuilt();

            System.Func<TransistorBase> factory;
            if (!factoryByBlockId.TryGetValue(node.BlockID, out factory))
            {
                return;
            }

            PowerTrigger source = (PowerTrigger)node;
            TransistorBase replacement = factory();

            replacement.BlockID = source.BlockID;
            replacement.Position = source.Position;
            replacement.Children = source.Children;

            replacement.TriggerType = source.TriggerType;
            replacement.TriggerPowerDelay = source.TriggerPowerDelay;
            replacement.TriggerPowerDuration = source.TriggerPowerDuration;
            replacement.isTriggered = source.isTriggered;
            replacement.isActive = source.isActive;
            replacement.delayStartTime = source.delayStartTime;
            replacement.powerTime = source.powerTime;
            replacement.lastTriggered = source.lastTriggered;
            replacement.lastPowerTime = source.lastPowerTime;
            replacement.parentTriggered = source.parentTriggered;

            node = replacement;
        }

        private static void EnsureFactoryMapBuilt()
        {
            if (factoryByBlockId != null)
            {
                return;
            }
            factoryByBlockId = new Dictionary<int, System.Func<TransistorBase>>();
            foreach (var pair in VariantFactories)
            {
                Block block = Block.GetBlockByName(pair.Key, false);
                if (block != null)
                {
                    factoryByBlockId[block.blockID] = pair.Value;
                }
            }
        }
    }

    [HarmonyPatch(typeof(PowerManager), "SavePowerManager")]
    public class PowerManager_SavePowerManager_Patch
    {
        static void Postfix()
        {
            TransistorLinkStorage.Save();
        }
    }

    [HarmonyPatch(typeof(PowerManager), "LoadPowerManager")]
    public class PowerManager_LoadPowerManager_Patch
    {
        static void Postfix()
        {
            TransistorLinkStorage.Load();
        }
    }

    [HarmonyPatch(typeof(TileEntityPoweredTrigger), "Activate", new System.Type[] { typeof(bool), typeof(bool) })]
    public class TileEntityPoweredTrigger_Activate_Patch
    {
        static void Postfix(TileEntityPoweredTrigger __instance, object[] __args)
        {
            TileEntityTransistorBase te = __instance as TileEntityTransistorBase;
            if (te == null) return;
            te.RefreshLed((bool)__args[0], (bool)__args[1]);
        }
    }
}