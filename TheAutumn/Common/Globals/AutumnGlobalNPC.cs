using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using TheAutumn.Content.Biomes;

namespace TheAutumn.Common.Globals
{
    internal class AutumnGlobalNPC : GlobalNPC
    {
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.Player.InModBiome<SurfaceAutumn>())
            {
                pool.Clear();
            }
            if (spawnInfo.Player.InModBiome<UndergroundAutumn>())
            {
                pool.Clear();
            }
        }
    }
}
