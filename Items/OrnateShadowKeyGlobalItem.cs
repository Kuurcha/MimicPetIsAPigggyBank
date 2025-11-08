using Microsoft.Xna.Framework;
using MimicPetIsAPigggyBank.Items.Modded;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MimicPetIsAPigggyBank.Items
{
    internal class OrnateShadowKeyGlobalItem : GlobalItem
    {
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {

            if (item.type == ItemID.OrnateShadowKey)
            {
                int newType = ModContent.ProjectileType<OrnateShadowKeyModdedProjectile>();
                Projectile.NewProjectile(source, position, velocity, newType, damage, knockback, player.whoAmI);


                return false;
            }

            return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }

    }
}
