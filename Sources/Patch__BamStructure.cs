using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;


namespace BamStructure
{
    [HarmonyPatch(typeof(ListerBuildings), nameof(ListerBuildings.AllBuildingsColonistOfDef))]
    public class Patch_JobGiver_UseStylingStationAutomatic_TryGiveJob_BamStructure
    {
        static bool Prefix(ListerBuildings __instance, ThingDef def, ref List<Building> __result)
        {
            if (def == ThingDefOf.StylingStation)
            {
                __result = __instance.AllBuildingsColonistOfClass<Building_StylingStation>().ToList<Building>();
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(ListerThings), nameof(ListerThings.ThingsMatching))]
    public class Patch_ListerThings_ThingsMatching_BamStructure
    {
        static void Postfix(ListerThings __instance,ThingRequest req, ref List<Thing> __result)
        {
            if (req.singleDef != ThingDefOf.StylingStation)
                return;

            List<Thing> result = __result != null? new List<Thing>(__result): new List<Thing>();

            foreach (Thing thing in __instance.AllThings)
            {
                if (thing?.def?.thingClass == typeof(Building_StylingStation) && !result.Contains(thing)) {result.Add(thing);}
            }
            __result = result;
        }
    }
}
