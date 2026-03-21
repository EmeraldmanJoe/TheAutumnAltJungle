using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TheAutumn.Content.Tiles
{
	public class ThorniteOre : ModTile
	{
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 775;
            Main.tileSpelunker[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileOreFinderPriority[Type] = 705;
            Main.tileMerge[ModContent.TileType<Mulch>()][Type] = true;
            HitSound = SoundID.Tink;
            DustType = DustID.BrownMoss;
            MinPick = 200;
            TileID.Sets.JungleSpecial[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            TileID.Sets.Ore[Type] = true;
            TileID.Sets.FriendlyFairyCanLureTo[Type] = true;
            // Unlike chlorophyte
            TileID.Sets.OreMergesWithMud[Type] = true;
            AddMapEntry(new Color(103, 90, 34));
        }

        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
}