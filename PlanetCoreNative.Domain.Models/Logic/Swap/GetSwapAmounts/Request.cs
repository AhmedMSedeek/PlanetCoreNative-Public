using Singulink.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Logic.Swap.GetSwapAmounts
{
    public class Request : BaseClasses.Request
    {
        public Guid FromTokenId { get; set; }
        public double FromAmount { get; set; }
        public Guid ToTokenId { get; set; }
    }
}
