namespace MimicPetIsAPigggyBank.Items
{
    //internal class OrnateShadowKeyModdedProjectile : ModProjectile
    //{

    //    public override void SetStaticDefaults()
    //    {
    //        ProjectileID.Sets.IsInteractable[Type] = true;
    //    }

    //    public override void SetDefaults()
    //    {
    //        Projectile.CloneDefaults(ProjectileID.ShadowMimic);
    //        AIType = ProjectileID.ShadowMimic;
    //    }

    //    public override void AI()
    //    {

    //        base.AI();
    //    }

    //    private int TryInteracting()
    //    {
    //        Player player = Main.LocalPlayer;

    //        bool HoveringVanillaInteractable =
    //            Main.HoveringOverAnNPC ||
    //            Main.HoverItem.type > ItemID.None ||
    //             player.mouseInterface;

    //        if (HoveringVanillaInteractable)
    //            return -1;

    //        bool isMimicTooFar = Vector2.Distance(player.Center, base.Center) > 250f;

    //        if (isMimicTooFar)
    //            return -1;

    //        Point mouseWorld = Main.MouseWorld.ToPoint();
    //        Rectangle hitbox = projectile.Hitbox;
    //        hitbox.Inflate(8, 8);
    //        bool mouseOnChestHitbox = hitbox.Contains(mouseWorld);

    //    }
    //}
}
