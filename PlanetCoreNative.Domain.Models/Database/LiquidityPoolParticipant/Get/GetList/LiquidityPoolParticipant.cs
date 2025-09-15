using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList
{
    public class LiquidityPoolParticipant
    {
        public Guid Id { get; set; }
        public Guid LiquidityPoolId { get; set; }
        public Guid LiquidityPoolParticipantRoleId { get; set; }
        public string BadgeId { get; set; }
        public string? AccountAddress { get; set; }
    }
}
