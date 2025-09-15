using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Proposals.Get
{
    public class ProposalSummaryOption
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal VotesPercentage { get; set; }
    }
}
