using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheAutumn.Content.Tiles
{
	public class StickySilk : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;

			Main.tileBlendAll[Type] = true;
			Main.tileMergeDirt[Type] = true;

			DustType = DustID.Dirt;
			AddMapEntry(new Color(211, 168, 132));
		}
	}
}