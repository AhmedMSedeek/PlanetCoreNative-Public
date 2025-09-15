using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Proposals.Get
{
    public class ProposalSummary
    {
        public ProposalSummary()
        {
            Options = new List<ProposalSummaryOption>();
        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int TotalNumberOfVotes { get; set; }
        public decimal TotalVotesPercentages { get; set; }
        public List<ProposalSummaryOption> Options { get; set; }
    }
}
