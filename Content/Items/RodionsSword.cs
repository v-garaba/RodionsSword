using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace RodionsSword.Content.Items
{
    public class RodionsSword : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 1000;
            Item.height = 1000;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 10;
            Item.useAnimation = 20;
            Item.damage = 3600;
            Item.knockBack = 554.5f;
            Item.DamageType = DamageClass.Melee;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.buyPrice(platinum: 5);
            Item.UseSound = SoundID.Item105;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FallenStar, 1)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}