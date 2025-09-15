using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.PoolRules
{
    public class PoolRuleSummary
    {
        public Guid Id { get; set; }
        public Guid PoolRuleTypeId { get; set; }
        public string PoolRuleTypeName { get; set; }
        public int Order { get; set; }
        public FeeRules.FeeRuleSummary? FeeRule { get; set; }
    }
}
