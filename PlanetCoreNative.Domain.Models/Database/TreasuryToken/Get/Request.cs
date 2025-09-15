using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get
{
    public class Request : BaseClasses.Get.Request
    {
        public List<Guid>? TreasuriesIds { get; set; }
    }
}
