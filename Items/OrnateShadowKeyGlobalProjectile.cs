using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace MimicPetIsAPigggyBank.Items
{
    internal class OrnateShadowKeyGlobalProjectile : GlobalProjectile
    {
        private static string itemName = "OrnateShadowKey";
        private static int id = ItemID.Search.GetId(itemName);
        //public static bool shouldShowIcon = false;
        public override void AI(Projectile projectile)
        {
            if (Main.dedServ)
            {
                return;
            }

            bool isShadowMimic = projectile.type == ProjectileID.ShadowMimic;
            if (isShadowMimic)
            {
                Player player = Main.LocalPlayer;

                bool HoveringVanillaInteractable =
                    Main.HoveringOverAnNPC ||
                    Main.HoverItem.type > ItemID.None ||
                     player.mouseInterface;

                if (HoveringVanillaInteractable)
                    return;

                bool isMimicTooFar = Vector2.Distance(player.Center, projectile.Center) > 250f;

                if (isMimicTooFar)
                    return;

                Point mouseWorld = Main.MouseWorld.ToPoint();
                Rectangle hitbox = projectile.Hitbox;
                hitbox.Inflate(8, 8);
                bool mouseOnChestHitbox = hitbox.Contains(mouseWorld);


                var modPlayer = player.GetModPlayer<OrnateShadowKeyOperatorPlayer>();
                modPlayer.IsInterceptingAShadowMimic = mouseOnChestHitbox;

                if (mouseOnChestHitbox && PlayerInput.Triggers.JustPressed.MouseRight)
                {
                    if (hitbox.Contains(mouseWorld))
                    {
                        PiggyBankHelper.OpenPiggyBank();
                    }
                }


            }
        }







    }
}
