using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheAutumn.Content.Tiles
{
	public class Mulch : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;

			Main.tileBlendAll[Type] = true;
			Main.tileMergeDirt[Type] = true;

			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true;

			DustType = DustID.Dirt;
			AddMapEntry(new Color(97, 58, 53));
		}
	}
}