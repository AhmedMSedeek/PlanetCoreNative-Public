using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class TransactionMessage
    {
        public TransactionMessageType Type { get; set; }
        
        // PlainText
        public string Mime_Type { get; set; }
        public PlaintextMessageContent Content { get; set; }

        // Encrypted
        public string Encrypted_Hex { get; set; }
        public List<EncryptedMessageCurveDecryptorSet> Curve_Decryptor_Sets { get; set; }
    }
}
