using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class EncryptedMessageDecryptor
    {
        public string Public_Key_Fingerprint_Hex { get; set; }
        public string AES_Wrapped_Key_Hex { get; set; }
    }
}
