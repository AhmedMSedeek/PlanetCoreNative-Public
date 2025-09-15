using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Package.Get.GetList
{
    public class Package
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int Order { get; set; }
        public Guid PackageTypeId { get; set; }
        public DateTime? LastSyncTimestamp { get; set; }
        public string? LastSyncTxId { get; set; }
        public DateTime CreationDate { get; set; }
        public string? Version { get; set; }
    }
}
