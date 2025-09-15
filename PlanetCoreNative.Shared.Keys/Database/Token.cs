using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Keys.Database
{
    public static class Token
    {
        public static readonly Guid UnitedStatesDollar = new Guid("42ECF2C1-7BF6-4481-8EA2-F94F63F8FEAE");

        public static readonly Guid Radix = new Guid("322A6D21-80F6-42E4-ACBB-6D856AD18FB1");

        //private static readonly Guid Radix_Stokenet = new Guid("43C0AAF3-7B41-4B11-B547-534BAD4AC1C4");
        //public static Guid Radix
        //{
        //    get
        //    {
        //        if (Settings.RadixGateway.NetworkEnvironment == "Stokenet")
        //            return Radix_Stokenet;
        //        else
        //            return Radix_Mainnet;
        //    }
        //}
    }
}
