using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class ErrorResponse : BaseResponse
    {
        public string Message { get; set; }
        public int Code { get; set; }
        public GatewayError Details { get; set; }
        public string Trace_Id { get; set; }
    }
}
