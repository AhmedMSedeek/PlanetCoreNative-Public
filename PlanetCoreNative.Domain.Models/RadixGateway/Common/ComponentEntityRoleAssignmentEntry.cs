using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class ComponentEntityRoleAssignmentEntry
    {
        public RoleKey Role_Key { get; set; }
        public RoleAssignment Assignment { get; set; }
        public List<RoleKey> Updater_Roles { get; set; }
    }
}
