using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace VanillaFurnitureExpandedFactory
{
    [HarmonyPatch(typeof(GridsUtility), nameof(GridsUtility.GetAffordances))]
    public static class GridsUtility_GetAffordances_Patch
    {
        private static readonly Dictionary<TerrainDef, List<TerrainAffordanceDef>> substructureWithFactoryFloor = [];

        public static void Postfix(IntVec3 c, Map map, ref List<TerrainAffordanceDef> __result)
        {
            var foundation = map.terrainGrid.FoundationAt(c);
            if (foundation is null || map.terrainGrid.TopTerrainAt(c) != InternalDefOf.VFEF_FactoryFloor || foundation.IsSubstructure is false) return;
            if (!substructureWithFactoryFloor.TryGetValue(foundation, out var affordances))
            {
                affordances = new List<TerrainAffordanceDef>(foundation.affordances) { InternalDefOf.FactoryFloor };
                substructureWithFactoryFloor.Add(foundation, affordances);
            }
            __result = affordances;
        }
    }
}
