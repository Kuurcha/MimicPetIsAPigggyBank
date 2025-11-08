using Microsoft.Xna.Framework.Graphics;
using MimicPetIsAPigggyBank.Items;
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
        public static Texture2D ornateShadowKeyTexture;
        public override void Load()
        {
            IL_Player.HandleBeingInChestRange += ChestSkipCheckRange;

        }

        private static void ChestSkipCheckRange(ILContext il)
        {
            if (Main.dedServ)
            {
                return;
            }
            try
            {
                ILCursor c = new ILCursor(il);
                ILLabel jumpTarget = null;

                if (c.TryGotoNext(MoveType.After,
                        [
                            i => i.MatchCall<Player>("IsInInteractionRangeToMultiTileHitbox"),
                            i => i.MatchBrtrue(out jumpTarget)
                        ]
                    )
                )
                {

                    c.Emit(OpCodes.Ldarg_0);
                    c.EmitDelegate<Func<Player, bool>>((player) =>
                    {
                        var modPlayer = player.GetModPlayer<OrnateShadowKeyOperatorPlayer>();
                        if (modPlayer.HasShadowChestBeenOpened != null && modPlayer.HasShadowChestBeenOpened.Value)
                            return true;
                        return false;

                    });
                    c.Emit(OpCodes.Brtrue_S, jumpTarget);
                }

                if (c.TryGotoNext(MoveType.After,
                     [
                         i => i.MatchCall<Tile>("active"),
                         i => i.MatchBrtrue(out jumpTarget)
                     ]
                    )
                )
                {

                    c.Emit(OpCodes.Ldarg_0);
                    c.EmitDelegate<Func<Player, bool>>((player) =>
                    {
                        var modPlayer = player.GetModPlayer<OrnateShadowKeyOperatorPlayer>();
                        if (modPlayer.HasShadowChestBeenOpened != null && modPlayer.HasShadowChestBeenOpened.Value)
                            return true;
                        return false;

                    });

                    c.Emit(OpCodes.Brtrue_S, jumpTarget);
                }

            }
            catch (Exception e)
            {

                MonoModHooks.DumpIL(ModContent.GetInstance<MimicPetIsAPigggyBank>(), il);
            }
        }

    }
}
