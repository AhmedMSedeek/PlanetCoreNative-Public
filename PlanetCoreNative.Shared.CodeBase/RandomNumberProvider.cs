using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.CodeBase
{
    public static class RandomNumberProvider
    {
        public static double NextDouble()
        {
            ulong nextULong = BitConverter.ToUInt64(RandomNumberGenerator.GetBytes(sizeof(ulong)));
            return (nextULong >> 11) * (1.0 / (1ul << 53));
        }
    }
}
