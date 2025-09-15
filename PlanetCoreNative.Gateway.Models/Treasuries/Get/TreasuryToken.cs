using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Treasuries.Get
{
    public class TreasuryToken
    {
        public Guid Id { get; set; }
        public Guid TokenId { get; set; }
        public string TokenResourceAddress { get; set; }
        public string TokenName { get; set; }
        public string TokenSymbol { get; set; }
        public string TokenIconURL { get; set; }
        public string Amount { get; set; }
    }
}
