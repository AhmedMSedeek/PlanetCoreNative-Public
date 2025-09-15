using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Token.Get.GetList
{
    public class Token
    {
        public Guid Id { get; set; }
        public string ResourceAddress { get; set; }
        public int Order { get; set; }
        public string? Name { get; set; }
        public string? Symbol { get; set; }
        public string? IconURL { get; set; }
        public string TotalLiquidity { get; set; }
    }
}
