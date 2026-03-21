using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheAutumn.Content.Tiles;

namespace TheAutumn.Common.Systems
{
    internal class BiomeTileCounts : ModSystem
    {
        public int AutumnTiles { get; private set; }

        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            #region Things from my mod that i commented out. dw about them, just figured id keep them in here in case you need it :3
            //Main.SceneMetrics.SandTileCount += tileCounts[ModContent.TileType<Gutsand>()];
            //Main.SceneMetrics.SandTileCount += tileCounts[ModContent.TileType<Quicksand>()];
            //Main.SceneMetrics.SandTileCount += tileCounts[ModContent.TileType<Ebonquicksand>()];
            //Main.SceneMetrics.SandTileCount += tileCounts[ModContent.TileType<Crimquicksand>()];
            //Main.SceneMetrics.SandTileCount += tileCounts[ModContent.TileType<Pearlquicksand>()];
            //Main.SceneMetrics.SandTileCount += tileCounts[ModContent.TileType<Gutquicksand>()];
            //Main.SceneMetrics.EvilTileCount += tileCounts[ModContent.TileType<Ebonquicksand>()];
            //Main.SceneMetrics.BloodTileCount += tileCounts[ModContent.TileType<Crimquicksand>()];
            //Main.SceneMetrics.HolyTileCount += tileCounts[ModContent.TileType<Pearlquicksand>()];
            //Main.SceneMetrics.SnowTileCount += tileCounts[ModContent.TileType<PowderedSnow>()];
            //Main.SceneMetrics.SnowTileCount += tileCounts[ModContent.TileType<FrozenLava>()];
            //Main.SceneMetrics.JungleTileCount += tileCounts[ModContent.TileType<CorrosionJungleGrass>()];
            //Main.SceneMetrics.EvilTileCount += tileCounts[ModContent.TileType<NyxStone>()];
            //Main.SceneMetrics.BloodTileCount += tileCounts[ModContent.TileType<AresStone>()];
            //Main.SceneMetrics.HolyTileCount += tileCounts[ModContent.TileType<HelioStone>()];
            //Main.SceneMetrics.EvilTileCount += tileCounts[ModContent.TileType<MossyNyxStone>()];
            //Main.SceneMetrics.BloodTileCount += tileCounts[ModContent.TileType<MossyAresStone>()];
            //Main.SceneMetrics.HolyTileCount += tileCounts[ModContent.TileType<MossyHelioStone>()];
            #endregion

            AutumnTiles = tileCounts[ModContent.TileType<AutumnGrass>()];
            //you can use a '+' after this to add more tiles. below is an example. putting this here for you incase you need to add more tiles
            //tileCounts[ModContent.TileType<THEUWUBLOCK>()] +
            //tileCounts[ModContent.TileType<THEOWOBLOCK>()];
        }
    }
}
