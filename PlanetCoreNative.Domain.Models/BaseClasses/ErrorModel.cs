using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.BaseClasses
{
    public class ErrorModel
    {
        public ErrorModel()
        {
            Message = string.Empty;
        }
        public Guid? Id { get; set; }
        public string Message { get; set; }
        //public bool ShowToUser { get; set; }
    }
}
