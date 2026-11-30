using Verse;

namespace VanillaFurnitureExpandedFactory
{
	[StaticConstructorOnStartup]
	public static class Startup
	{
		static Startup()
		{
			if (ModsConfig.OdysseyActive)
			{
				InternalDefOf.HeavyBridge.affordances.Add(InternalDefOf.FactoryFloor);
			}
		}
	}
}
