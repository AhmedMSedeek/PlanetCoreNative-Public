using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.FeeRuleType.Get
{
    public class FeeRuleType
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
        public int Order { get; set; }
        public bool IsDefaultSelection { get; set; }
    }
}
