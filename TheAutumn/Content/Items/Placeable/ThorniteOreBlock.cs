// What libraries we use in the code
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Terraria.GameContent.Creative;

namespace TheAutumn.Content.Items.Placeable // Where your code located
{
    public class ThorniteOreBlock : ModItem // Your item name (SteelShard) and type (ModItem)
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100; // How many items need for research in Journey Mode
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.ThorniteOre>());
            
            Item.width = 16; // Width of an item sprite
            Item.height = 26; // Height of an item sprite
            Item.maxStack = 9999; // How many items can be in one inventory slot
            Item.value = 0; // Item sell price in copper coins
            Item.rare = ItemRarityID.Lime; // The color of item's name in game. Check https://terraria.wiki.gg/wiki/Rarity
        }
    }
}