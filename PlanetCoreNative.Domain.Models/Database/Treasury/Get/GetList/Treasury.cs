using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Treasury.Get.GetList
{
    public class Treasury
    {
        public Guid Id { get; set; }
        public Guid PackageId { get; set; }
        public string PackageName { get; set; }
        public string PackageAddress { get; set; }
        public string ComponentAddress { get; set; }
        public int Order { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
