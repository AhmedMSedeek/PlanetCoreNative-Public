using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.TokenPrice.Get.GetList
{
    public class TokenPrice
    {
        public Guid Id { get; set; }
        public Guid TokenId { get; set; }
        public Guid ReferenceTokenId { get; set; }
        public Guid PriceSourceId { get; set; }
        public Guid? LiquidityPoolId { get; set; }
        public Guid TokenPriceCalculationMethodId { get; set; }
        public string Price { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}
