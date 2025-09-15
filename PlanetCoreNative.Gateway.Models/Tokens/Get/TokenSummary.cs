using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Tokens.Get
{
    public class TokenSummary
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Symbol { get; set; }
        public string ResourceAddress { get; set; }
        public string? IconURL { get; set; }
    }
}
