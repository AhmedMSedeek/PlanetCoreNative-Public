using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class PublicKey
    {
        public PublicKeyType Key_Type { get; set; }
        public string key_hex { get; set; }
    }
}
