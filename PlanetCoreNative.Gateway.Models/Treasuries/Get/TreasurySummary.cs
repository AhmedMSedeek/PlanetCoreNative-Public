using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Treasuries.Get
{
    public class TreasurySummary
    {
        public Guid Id { get; set; }
        public string ComponentAddress { get; set; }
        public List<TreasuryChartSummaryItem> SummaryItems { get; set; }
    }
}
