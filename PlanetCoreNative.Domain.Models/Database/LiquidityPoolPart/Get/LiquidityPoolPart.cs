using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get
{
    public class LiquidityPoolPart
    {
        public Guid Id { get; set; }
        public Guid LiquidityPoolId { get; set; }
        public Guid LiquidityPoolPartTypeId { get; set; }
        public Guid TokenId { get; set; }
        public string Amount { get; set; }
        public int Order { get; set; }
    }
}
