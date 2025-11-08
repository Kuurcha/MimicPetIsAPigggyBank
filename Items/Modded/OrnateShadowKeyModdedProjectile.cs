using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace MimicPetIsAPigggyBank.Items.Modded
{
    internal class OrnateShadowKeyModdedProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ShadowMimic;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = Main.projFrames[ProjectileID.ShadowMimic];
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.hide = true;
        }
        public override void SetDefaults()
        {
            ProjectileID.Sets.IsInteractable[Type] = true;
            Projectile.CloneDefaults(ProjectileID.ShadowMimic);
            AIType = ProjectileID.ShadowMimic;
        }

        public override bool PreAI()
        {
            Main.NewText("PreAi happend", Color.Gray);
            TryInteracting();
            return base.PreAI();
        }


        public override void AI()
        {

            Main.NewText("Ai happend", Color.Gray);
            TryInteracting();
            base.AI();
        }

        public override void PostDraw(Color lightColor)
        {
            Main.NewText("PostDrawHappend", Color.Gray);

        }

        private void TryInteracting()
        {
            Player player = Main.LocalPlayer;

            Main.NewText("[DEBUG] TryInteracting() called.", Color.Gray);

            bool hoveringVanillaInteractable =
                Main.HoveringOverAnNPC ||
                Main.HoverItem.type > ItemID.None ||
                player.mouseInterface;

            if (hoveringVanillaInteractable)
            {
                Main.NewText("[DEBUG] Hovering over a vanilla interactable (NPC/item/UI). Aborting interaction.", Color.OrangeRed);
                return;
            }

            float distance = Vector2.Distance(player.Center, Projectile.Center);
            bool isMimicTooFar = distance > 250f;

            Main.NewText($"[DEBUG] Distance from mimic: {distance:0.00}px (Too far? {isMimicTooFar})", Color.Yellow);

            if (isMimicTooFar)
            {
                Main.NewText("[DEBUG] Player too far from mimic. No interaction possible.", Color.OrangeRed);
                return;
            }

            Point mouseWorld = Main.MouseWorld.ToPoint();
            Rectangle hitbox = Projectile.Hitbox;
            hitbox.Inflate(8, 8);

            Main.NewText($"[DEBUG] Mimic hitbox: X={hitbox.X}, Y={hitbox.Y}, W={hitbox.Width}, H={hitbox.Height}", Color.LightGreen);
            Main.NewText($"[DEBUG] Mouse world position: {mouseWorld}", Color.LightGreen);

            bool mouseOnChestHitbox = hitbox.Contains(mouseWorld);
            Main.NewText($"[DEBUG] Mouse over mimic? {mouseOnChestHitbox}", mouseOnChestHitbox ? Color.LimeGreen : Color.Red);

            var modPlayer = player.GetModPlayer<OrnateShadowKeyOperatorPlayer>();
            modPlayer.IsInterceptingAShadowMimic = mouseOnChestHitbox;
            Main.NewText($"[DEBUG] Set modPlayer.IsInterceptingAShadowMimic = {mouseOnChestHitbox}", Color.Cyan);

            if (mouseOnChestHitbox && PlayerInput.Triggers.JustPressed.MouseRight)
            {
                Main.NewText("[DEBUG] Right-click detected on mimic!", Color.LightSkyBlue);

                if (hitbox.Contains(mouseWorld))
                {
                    Main.NewText("[DEBUG] Mouse confirmed inside mimic hitbox — Opening piggy bank...", Color.GreenYellow);
                    PiggyBankHelper.OpenPiggyBank();
                }
                else
                {
                    Main.NewText("[DEBUG] Somehow clicked but not in hitbox (logic mismatch).", Color.Red);
                }
            }
            else if (mouseOnChestHitbox && !PlayerInput.Triggers.JustPressed.MouseRight)
            {
                Main.NewText("[DEBUG] Mouse is over mimic but right click not pressed.", Color.LightGray);
            }
        }

    }
}
