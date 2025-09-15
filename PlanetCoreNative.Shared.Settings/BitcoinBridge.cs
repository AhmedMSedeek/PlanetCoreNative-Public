using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Settings
{
    public static class BitcoinBridge
    {
        public static int BitcoinRequiredConfirmations = 6;
        public static decimal BitcoinTransactionFee
        {
            get
            {
                if (DateTime.UtcNow >= new DateTime(2023, 9, 11))
                    return 0.00020000M;
                else
                    return 0.00010000M;
            }
        }
    }
}
