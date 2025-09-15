using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList
{
    public interface IGetListRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }
        public List<OrderField>? OrderFields { get; set; }
    }
}
