using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class RoleAssignment
    {
        public RoleAssignmentResolution Resolution { get; set; }
        public object Explicit_Rule { get; set; }
    }
}
