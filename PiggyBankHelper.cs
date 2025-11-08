using Microsoft.Xna.Framework;
using MimicPetIsAPigggyBank.Items;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace MimicPetIsAPigggyBank
{
    public class PiggyBankHelper : ModSystem
    {

        //private static HashSet<int> _allowedPetProjectileTypes;

        //private static HashSet<int> _allowedPetItemTypes;

        //private static HashSet<int> _allowedBuffTypes;

        //public override void Load()
        //{
        //    _allowedPetProjectileTypes = new HashSet<int>();
        //    _allowedPetItemTypes = new HashSet<int>();
        //    _allowedBuffTypes = new HashSet<int>();
        //    string[] allowed = Utils.ChestPets;
        //    foreach (string internalItemName in allowed)
        //    {
        //        int itemType = ItemID.Search.GetId(internalItemName);
        //        if (itemType <= 0)
        //        {
        //            continue;
        //        }


        //        _allowedPetItemTypes.Add(itemType);


        //        Item sample = ContentSamples.ItemsByType[itemType];

        //        if (sample.shoot > 0)
        //        {
        //            int projType = sample.shoot;
        //            if (projType > 0 && Main.projPet[projType])
        //            {
        //                _allowedPetProjectileTypes.Add(projType);
        //            }
        //        }
        //    }
        //}

        public static void OpenPiggyBank()
        {
            Player Player = Main.LocalPlayer;
            var modPlayer = Main.LocalPlayer.GetModPlayer<OrnateShadowKeyOperatorPlayer>();
            if (Player.chest != -2)
            {
                Main.playerInventory = true;
                Player.chest = -2;
                modPlayer.HasShadowChestBeenOpened = true;

                Point pos = Player.Center.ToTileCoordinates();

                Player.chestX = pos.X;
                Player.chestY = pos.Y;
                Player.SetTalkNPC(-1);
                Main.SetNPCShopIndex(0);
                Main.NewText("Flag is set", Color.LightGreen);
                SoundEngine.PlaySound(in SoundID.MenuOpen);
            }
            else
            {
                Main.NewText("Flag is reset!", Color.Red);
                Player.chest = -1;
                modPlayer.HasShadowChestBeenOpened = null;
                SoundEngine.PlaySound(in SoundID.MenuClose);
            }

        }
    }
}
