using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.LiquidityPosition.Get
{
    public class LiquidityPosition
    {
        public Guid Id { get; set; }
        public Guid LiquidityPoolId { get; set; }
        public string LPBadgeId { get; set; }
        public string LPAmount { get; set; }
        public int Order { get; set; }
    }
}
