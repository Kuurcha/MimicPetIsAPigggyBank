using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace MimicPetIsAPigggyBank.Items
{
    internal class OrnateShadowKeyProjectile : GlobalProjectile
    {
        private static string itemName = "OrnateShadowKey";
        private static int id = ItemID.Search.GetId(itemName);

        public override void AI(Projectile projectile)
        {
            //if (Main.dedServ)
            //{
            //    return;
            //}

            bool isShadowMimic = projectile.type == ProjectileID.ShadowMimic;

            if (isShadowMimic)
            {
                if (PlayerInput.Triggers.JustPressed.MouseRight)
                {
                    Point mouseWorld = Main.MouseWorld.ToPoint();
                    Rectangle hitbox = projectile.Hitbox;
                    hitbox.Inflate(8, 8);
                    bool mouseOnChestHitbox = hitbox.Contains(mouseWorld);
                    if (hitbox.Contains(mouseWorld))
                    {
                        PiggyBankHelper.OpenPiggyBank();
                    }



                }


            }
        }
    }
}
