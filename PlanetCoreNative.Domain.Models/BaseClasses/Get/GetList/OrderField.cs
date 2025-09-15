using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList
{
    public class OrderField
    {
        public OrderField()
        {
            FieldName = string.Empty;
            OrderType = string.Empty;
        }
        public string FieldName { get; set; }
        public string OrderType { get; set; }
    }
}
