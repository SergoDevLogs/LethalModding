using HarmonyLib;
using UnityEngine;

namespace TestMod
{
    [HarmonyPatch(typeof(BlobAI))]
    internal class BlobColorPatch
    {
        [HarmonyPatch("DoAIInterval")]
        [HarmonyPostfix]
        static void DoAIIntervalPostfix(BlobAI __instance)
        {
            if (__instance.isEnemyDead || StartOfRound.Instance.allPlayersDead)
            {
                return;
            }
            
            if (__instance.searchForPlayers != null && __instance.searchForPlayers.inProgress)
            {
                __instance.movingTowardsTargetPlayer = true;
                return;
            }
        }
    }
}