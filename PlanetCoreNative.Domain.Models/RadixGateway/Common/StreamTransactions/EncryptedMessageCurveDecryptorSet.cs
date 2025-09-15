using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class EncryptedMessageCurveDecryptorSet
    {
        public PublicKey Dh_Ephemeral_Public_Key { get; set; }
        public List<EncryptedMessageDecryptor> Decryptors { get; set; }
    }
}
