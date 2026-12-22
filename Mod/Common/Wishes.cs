using System;
using System.Collections.Generic;
using System.Text;

using XRL;
using XRL.Wish;

namespace UD_DLC_PricklePigs.Mod
{
    [HasWishCommand]
    public static class Wishes
    {
        public static ModInfo ThisMod => ModManager.GetMod(typeof(Wishes).Assembly);

        [WishCommand("gimme da rings")]
        public static bool GimmeDaRingsWish()
        {
            try
            {
                The.Player.ReceiveObject("UD Gold Ring", 4, BonusModChance: 0, SetModNumber: 0);
                The.Player.ReceiveObject("Carbide Cestus", 4, BonusModChance: 0, SetModNumber: 0);
                return true;
            }
            catch (Exception x)
            {
                ThisMod.Error($"{nameof(GimmeDaRingsWish)} failed: {x}");
                return false;
            }
        }

        [WishCommand("gimme da dawgs")]
        public static bool GimmeDaDawgsWish()
        {
            try
            {
                The.Player.ReceiveObject("UD_HotHound", 5, BonusModChance: 0, SetModNumber: 0);
                The.Player.ReceiveObject("UD_HotHound_w_ChunkySauce", 5, BonusModChance: 0, SetModNumber: 0);
                return true;
            }
            catch (Exception x)
            {
                ThisMod.Error($"{nameof(GimmeDaDawgsWish)} failed: {x}");
                return false;
            }
        }
    }
}
