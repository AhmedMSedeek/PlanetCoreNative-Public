using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get
{
    public class Request : BaseClasses.Get.Request, IGetListRequest
    {
        public List<Guid>? Ids { get; set; }
        public List<Guid>? LiquidityPoolsIds { get; set; }
        public List<Guid>? LiquidityPoolPartTypesIds { get; set; }
        public List<Guid>? TokensIds { get; set; }
        public List<string>? LPBadgesIds { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public List<OrderField>? OrderFields { get; set; }
    }
}
