using Singulink.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Logic.Swap.GetSwapAmounts
{
    public class Response : BaseClasses.Response
    {
        public List<SwapInputAmount>? InputAmounts { get; set; }
        public double OutputAmount { get; set; }
    }
}
