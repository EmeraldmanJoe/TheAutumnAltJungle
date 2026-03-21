using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheAutumn.Common.Systems;

namespace TheAutumn.Content.Biomes
{
    public class SurfaceAutumn : ModBiome
    {
        public override string BackgroundPath => base.BackgroundPath;
        //public override string MapBackground => BackgroundPath;
        public override int Music => MusicLoader.GetMusicSlot(Mod, "Assets/Music/SeleneLikesThisPlaceHolderMusic"); //"What If 'Every Planet We Reach Was Dead' was on the first album?" is the song
        public override string BestiaryIcon => base.BestiaryIcon;
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;
        //public override ModWaterStyle WaterStyle => ModContent.Find<ModWaterStyle>("TheAutumn/AutumnWaterStyle");

        public override bool IsBiomeActive(Player player)
        {
            return ModContent.GetInstance<BiomeTileCounts>().AutumnTiles > 140 && (player.ZoneOverworldHeight); //the player.ZoneOverworldHeight is to prevent the surface biome activating underground
        }
        public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle
        {
            get
            {
                return ModContent.GetInstance<SurfaceAutumnBackgroundStyle>(); //you can find the backgrounds in Assets/Textures/Backgrounds
            }
        }
        public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle
        {
            get
            {
                return ModContent.GetInstance<UndergroundAutumnBackgroundStyle>();
            }
        }
    }
}