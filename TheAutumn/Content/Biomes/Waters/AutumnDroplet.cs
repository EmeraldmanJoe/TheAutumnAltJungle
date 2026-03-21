using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheAutumn.Content.Biomes.Waters
{
	public class AutumnDroplet : ModGore
	{
		public override void SetStaticDefaults() {
			ChildSafety.SafeGore[Type] = true;
			GoreID.Sets.LiquidDroplet[Type] = true;

			// Rather than copy in all the droplet specific gore logic, this gore will pretend to be another gore to inherit that logic.
			UpdateType = GoreID.WaterDrip;
		}
	}
}
