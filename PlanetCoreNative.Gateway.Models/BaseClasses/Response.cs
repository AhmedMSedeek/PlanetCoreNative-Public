using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.BaseClasses
{
    public class Response
    {
        public Response()
        {
            Errors = new List<ErrorModel>();
        }
        public bool Success { get; set; }
        public DateTime Timestamp { get; set; }
        public List<ErrorModel> Errors { get; set; }
    }
}
