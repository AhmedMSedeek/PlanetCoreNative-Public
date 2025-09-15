using PlanetCoreNative.Domain.Models.RadixGateway.Common;
using Singulink.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace PlanetCoreNative.ConsoleApp.CodeBase
{
    internal static class Exchange
    {
        internal static async Task ConstructMigrationManifestAsync()
        {
            var gatewayClient = new PlanetCoreNative.Shared.CodeBase.RadixGatewayClient("https://mainnet.radixdlt.com/");

			var addresses = new List<string>();

            var jsonString = @"[

				]";
            var jArray = Newtonsoft.Json.Linq.JArray.Parse(jsonString);
            foreach (var jObject in jArray)
            {
                addresses.Add(jObject["address"].ToString());
            }

            string command = "";

            foreach (var address in addresses)
            {
                var request = new Domain.Models.RadixGateway.State.Entity.Details.Request();
                request.Addresses.Add(address);
                var response = await gatewayClient.SendAPIRequestAsync<BaseResponse, Domain.Models.RadixGateway.State.Entity.Details.SuccessResponse, ErrorResponse>("state/entity", "details", request, CancellationToken.None);
                var successResponse = (Domain.Models.RadixGateway.State.Entity.Details.SuccessResponse)response;
                foreach (var resource in successResponse.Items[0].Fungible_Resources.Items)
                {
					if (resource.Vaults.Items[0].Amount != "0")
						command += $"CALL_METHOD Address(\"{address}\") \"withdraw\" Address(\"{resource.Resource_Address}\") Decimal(\"{resource.Vaults.Items[0].Amount}\");";
                }
            }

           
        }
    }
}
