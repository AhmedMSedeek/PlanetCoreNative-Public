using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.BaseClasses.Get.GetList
{
    public interface IGetListResponse
    {
        public int? TotalItemsCount { get; set; }
    }
}
