using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Trade.Get.GetList
{
    public class Trade
    {
        public Guid Id { get; set; }
        public Guid LiquidityPoolId { get; set; }
        public string LiquidityPoolName { get; set; }
        public string LiquidityPoolComponentAddress { get; set; }
        public Guid FromTokenId { get; set; }
        public string FromTokenName { get; set; }
        public string FromTokenSymbol { get; set; }
        public string FromTokenIconURL { get; set; }
        public string FromTokenResourceAddress { get; set; }
        public string FromAmount { get; set; }
        public Guid ToTokenId { get; set; }
        public string ToTokenName { get; set; }
        public string ToTokenSymbol { get; set; }
        public string ToTokenIconURL { get; set; }
        public string ToTokenResourceAddress { get; set; }
        public string ToAmount { get; set; }
        public string TransactionHash { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
