using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using TheAutumn.Common.Systems;

namespace TheAutumn.Common.Globals
{
    public class AutumnWorld : ModSystem
    {
        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            float AutumnStrength = ModContent.GetInstance<BiomeTileCounts>().AutumnTiles / 350f;

            if (AutumnStrength != 0)
            {
                AutumnStrength = Math.Min(AutumnStrength, 1f);

                int sunR = backgroundColor.R;
                int sunG = backgroundColor.G;
                int sunB = backgroundColor.B;
                byte readableSunR = 190;
                byte readableSunG = 127;
                byte readableSunB = 0;
                sunR -= (int)((byte.MaxValue - readableSunR) * AutumnStrength / 1.6f * (backgroundColor.R / 255f));
                sunG -= (int)((byte.MaxValue - readableSunG) * AutumnStrength / 1.6f * (backgroundColor.G / 255f));
                sunB -= (int)((byte.MaxValue - readableSunB) * AutumnStrength / 1.6f * (backgroundColor.B / 255f));

                sunR = Utils.Clamp(sunR, 15, 255);
                sunG = Utils.Clamp(sunG, 15, 255);
                sunB = Utils.Clamp(sunB, 15, 255);
                backgroundColor.R = (byte)sunR;
                backgroundColor.G = (byte)sunG;
                backgroundColor.B = (byte)sunB;

                int backgroundColorAverage = (int)((backgroundColor.R + backgroundColor.G + backgroundColor.B) / 2.70f);
                byte readableTint_R = 190;
                byte readableTint_G = 127;
                byte readableTint_B = 0;
                int tileTint_R = (byte)((byte.MaxValue - readableTint_R) * AutumnStrength * (backgroundColorAverage / 255f));
                int tileTint_G = (byte)((byte.MaxValue - readableTint_G) * AutumnStrength * (backgroundColorAverage / 255f));
                int tileTint_B = (byte)((byte.MaxValue - readableTint_B) * AutumnStrength * (backgroundColorAverage / 255f));
                tileTint_R = (int)(tileTint_R - (AutumnStrength * 7f));
                tileTint_G = (int)(tileTint_G - (AutumnStrength * 7f));
                tileTint_B = (int)(tileTint_B - (AutumnStrength * 7f));

                tileColor.R = (byte)Math.Clamp(tileColor.R <= tileTint_R ? 1 : tileColor.R - tileTint_R, AutumnStrength * 15f, 255f);
                tileColor.G = (byte)Math.Clamp(tileColor.G <= tileTint_G ? 1 : tileColor.G - tileTint_G, AutumnStrength * 15f, 255f);
                tileColor.B = (byte)Math.Clamp(tileColor.B <= tileTint_B ? 1 : tileColor.B - tileTint_B, AutumnStrength * 15f, 255f);
            }
        }
    }
}
