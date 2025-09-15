namespace PlanetCoreNative.Web.CodeBase
{
    internal static class RadixGateway
    {
        internal static async Task<List<(string ResourceAddress, List<string> NFIds)>?> GetUserNFTsDataAsync(List<string> UserAddresses)
        {
            var gatewayClient = new Shared.CodeBase.RadixGatewayClient(Shared.Settings.RadixGateway.GatewayURL);
            var request = new Domain.Models.RadixGateway.State.Entity.Details.Request()
            {
                Addresses = UserAddresses
            };
            var response = await gatewayClient.SendAPIRequestAsync<Domain.Models.RadixGateway.Common.BaseResponse, Domain.Models.RadixGateway.State.Entity.Details.SuccessResponse, Domain.Models.RadixGateway.Common.ErrorResponse>("state/entity", "details", request, CancellationToken.None);
            if (response == null || !(response is Domain.Models.RadixGateway.State.Entity.Details.SuccessResponse))
                return null;

            var successResponse = response as Domain.Models.RadixGateway.State.Entity.Details.SuccessResponse;
            if (!successResponse.Items.Any())
                return null;

            var nftsIds = successResponse.Items
                                            .SelectMany(i =>
                                                i.Non_Fungible_Resources.Items
                                                    .Select(nfi =>
                                                        (nfi.Resource_Address,
                                                            nfi.Vaults.Items
                                                                .SelectMany(v =>
                                                                    v.Items
                                                                ).ToList()
                                                        )
                                                    )
                                            )
                                            .ToList();

            return nftsIds;
        }
    }
}
