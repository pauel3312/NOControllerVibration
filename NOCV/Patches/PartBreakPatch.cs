using HarmonyLib;
using NOCV.Helpers;
using NuclearOption.Networking;
using UnityEngine;

namespace NOCV.Patches;


/// <summary>
/// Adds vibrations when stuff breaks.
/// </summary>
[HarmonyPatch(typeof(UnitPart))]
public class PartBreakPatch: VibChannelUser<PartBreakPatch>
{
    /// <summary>
    /// Adds vibration to detach part.
    /// </summary>
    /// <param name="__instance"></param>
    /// <param name="velocity"></param>
    /// <param name="relativePos"></param>
    [HarmonyPrefix]
    [HarmonyPatch(nameof(UnitPart.Break))]
    // ReSharper disable once InconsistentNaming
    public static void DetachPartPrefix(UnitPart? __instance, Vector3 velocity, Vector3 relativePos)
    {
        if (!(__instance?.parentUnit.GetPlayer()?.IsLocalPlayer ?? false) || __instance.attachInfo.Valid || __instance.attachInfo.Detached) return;
        Channel!.SetVibration(0f, PluginConfig.DetachPartVibrationValue.Value, PluginConfig.DetachPartVibrationDuration.Value);
    }
}