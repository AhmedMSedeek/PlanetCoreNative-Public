using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get.GetList
{
    public class TreasuryToken
    {
        public Guid Id { get; set; }
        public Guid TreasuryId { get; set; }
        public Guid TokenId { get; set; }
        public string Amount { get; set; }
        public int Order { get; set; }
    }
}
