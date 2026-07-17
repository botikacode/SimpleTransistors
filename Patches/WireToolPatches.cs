using HarmonyLib;

namespace SimpleTransistors
{
    [HarmonyPatch(typeof(TileEntityPowered), "SetParentWithWireTool")]
    public class TileEntityPowered_SetParentWithWireTool_Patch
    {
        static bool Prefix(TileEntityPowered __instance, IPowered newParentTE, int wiringEntityID)
        {
            if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
            {
                return true;
            }
            TransistorBase transistor = __instance.GetPowerItem() as TransistorBase;
            if (transistor == null)
            {
                return true;
            }
            if (transistor.Parent == null)
            {
                return true;
            }
            if (!transistor.CanAddConditionalSource)
            {
                Log.Warning("[SimpleTransistors] Transistor already has " + TransistorBase.MaxConditionalSources + " conditional sources, rejecting extra connection");
                return false;
            }
            transistor.AddConditionalSource(newParentTE.GetPowerItem());
            __instance.SetModified();
            __instance.DrawWires();
            return false;
        }
    }

    [HarmonyPatch(typeof(NetPackageWireActions), "ProcessPackage")]
    public class NetPackageWireActions_ProcessPackage_Patch
    {
        static bool Prefix(NetPackageWireActions __instance, World _world, GameManager _callbacks)
        {
            if (__instance.currentOperation != NetPackageWireActions.WireActions.SetParent)
            {
                return true;
            }
            TileEntityPowered childTE = __instance.GetPoweredTileEntity(_world, __instance.tileEntityPosition);
            TransistorBase transistor = childTE != null ? childTE.GetPowerItem() as TransistorBase : null;
            if (transistor == null || transistor.Parent == null)
            {
                return true;
            }
            TileEntityPowered parentTE = __instance.GetPoweredTileEntity(_world, __instance.wireChildren[0]);
            PowerItem parentPowerItem = parentTE != null ? parentTE.GetPowerItem() : null;
            if (parentPowerItem == null || !transistor.CanAddConditionalSource)
            {
                return false;
            }
            transistor.AddConditionalSource(parentPowerItem);
            if (childTE != null)
            {
                childTE.CreateWireDataFromPowerItem();
                childTE.SendWireData();
                childTE.SetModified();
                childTE.DrawWires();
            }
            return false;
        }
    }
}