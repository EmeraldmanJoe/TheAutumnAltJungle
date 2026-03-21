// What libraries we use in the code
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Terraria.GameContent.Creative;
using TheAutumn.Content.Items.Placeable;

namespace TheAutumn.Content.Items.Materials // Where your code located
{
    public class ThorniteBar : ModItem // Your item name (SteelShard) and type (ModItem)
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 25; // How many items need for research in Journey Mode
        }

        public override void SetDefaults()
        {
            Item.width = 22; // Width of an item sprite
            Item.height = 24; // Height of an item sprite
            Item.maxStack = 9999; // How many items can be in one inventory slot
            Item.value = 35; // Item sell price in copper coins
            Item.rare = ItemRarityID.Lime; // The color of item's name in game. Check https://terraria.wiki.gg/wiki/Rarity
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<ThorniteOreBlock>(), 4)
                .AddTile(TileID.AdamantiteForge)
                .Register();
        }
    }
}