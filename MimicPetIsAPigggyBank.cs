using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using Terraria;
using Terraria.ModLoader;

namespace MimicPetIsAPigggyBank
{
    // Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
    public class MimicPetIsAPigggyBank : Mod
    {

        public override void Load()
        {
            IL_Player.HandleBeingInChestRange += ChestSkipCheckRange;
        }
        // This IL editing (Intermediate Language editing) example is walked through in the guide: https://github.com/tModLoader/tModLoader/wiki/Expert-IL-Editing#example---hive-pack-upgrade
        private static void ChestSkipCheckRange(ILContext il)
        {

            try
            {
                ILCursor c = new ILCursor(il);



                //Êëàä¸ì player

                ILLabel jumpTarget = null;

                if (c.TryGotoNext(MoveType.After,
                        [
                            i => i.MatchCall<Player>("IsInInteractionRangeToMultiTileHitbox"),
                            i => i.MatchBrtrue(out jumpTarget)
                        ]
                    )
                )
                {

                    c.Emit(OpCodes.Ldc_I4_1);
                    c.Emit(OpCodes.Brtrue_S, jumpTarget);


                    //c.Emit(OpCodes.Ldarg_0);
                    //c.EmitDelegate<Func<Player, bool>>((player) =>
                    //{

                    //    return true;
                    //    //var modPlayer = player.GetModPlayer<OrnateShadowKeyOperatorPlayer>();
                    //    //if (modPlayer != null && modPlayer.HasShadowChestBeenOpened.Value)
                    //    //    return true;

                    //    //return false;
                    //});


                    //



                    //

                    //{
                    //    //c.Index++;


                    //    //
                    //c.EmitDelegate<Func<bool, Player, bool>>((returnValue, player) =>
                    //{
                    //    var modPlayer = player.GetModPlayer<OrnateShadowKeyOperatorPlayer>();
                    //    return true;
                    //    //if (modPlayer != null && modPlayer.HasShadowChestBeenOpened.Value)
                    //    //    return true;

                    //    //return false;
                    //});

                    //    //c.Emit(OpCodes.Brtrue_S, "IL_0342");

                    //}
                }

                if (c.TryGotoNext(MoveType.After,
                     [
                         i => i.MatchCall<Tile>("active"),
                         i => i.MatchBrtrue(out jumpTarget)
                     ]
                    )
                )
                {

                    c.Emit(OpCodes.Ldc_I4_1);
                    c.Emit(OpCodes.Brtrue_S, jumpTarget);
                }

            }
            catch (Exception e)
            {

                MonoModHooks.DumpIL(ModContent.GetInstance<MimicPetIsAPigggyBank>(), il);
            }


        }


        //TO DO: Potentially a bad pratice. Remake it to use IL Edit
        private void ChestRange(On_Player.orig_HandleBeingInChestRange orig, Player player)
        {

            //if (player.chest == LastOpenedBank) return;
            //if (LastOpenedBank != null) LastOpenedBank = null;

            //string state = LastOpenedBank == null ? "none" : LastOpenedBank.ToString();
            //Main.NewText($"Chest range: {state} !");

            orig.Invoke(player);
        }

        public override void Unload()
        {

            On_Player.HandleBeingInChestRange -= ChestRange;

        }
    }
}
