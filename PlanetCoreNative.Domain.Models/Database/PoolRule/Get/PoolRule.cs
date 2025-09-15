using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.PoolRule.Get
{
    public class PoolRule
    {
        public Guid Id { get; set; }
        public Guid LiquidityPoolId { get; set; }
        public Guid PoolRuleTypeId { get; set; }
        public string PoolRuleTypeName { get; set; }
        public int Order { get; set; }
        public FeeRule? FeeRule { get; set; }
    }
}
