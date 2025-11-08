using Terraria;
using Terraria.ModLoader;

namespace MimicPetIsAPigggyBank.Items
{
    internal class OrnateShadowKeyOperatorPlayer : ModPlayer
    {
        public bool? HasShadowChestBeenOpened { get; set; }
        public bool IsInterceptingAShadowMimic { get; set; } = false;

        public override void PostUpdate()
        {
            if (Main.dedServ)
            {
                return;
            }

            //if (IsInterceptingAShadowMimic)
            //{

            //    Player player = Main.LocalPlayer;
            //    player.cursorItemIconEnabled = true;
            //    player.cursorItemIconID = ItemID.OrnateShadowKey;
            //}


            //if (HasShadowChestBeenOpened != null
            //    && HasShadowChestBeenOpened.Value
            //    && base.Player.chest != -2

            //    )
            //{
            //    HasShadowChestBeenOpened = false;
            //}


        }
    }
}
