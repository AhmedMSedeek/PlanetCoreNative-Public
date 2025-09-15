using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Token.Get.GetList
{
    public class Response : Get.Response, IGetListResponse
    {
        public List<Token>? Tokens { get; set; }
        public int? TotalItemsCount { get; set; }
    }
}
