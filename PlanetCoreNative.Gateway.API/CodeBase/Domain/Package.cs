namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class Package
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.Package.Get.GetList.Response?> GetListAsync(List<Guid>? ids, int skip, int take, List<Guid>? packageTypesIds, List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>? OrderFields, Models.BaseClasses.Response response)
        {
            var poolsRequest = new PlanetCoreNative.Domain.Models.Database.Package.Get.GetList.Request()
            {
                Ids = ids,
                Skip = skip,
                Take = take,
                PackageTypeIds = packageTypesIds,
                OrderFields = OrderFields,
                Timestamp = DateTime.Now
            };
            var packageService = new PlanetCoreNative.Domain.BLL.Database.Package.Service(BasicData.DBOptions);
            var packagesResponse = await packageService.GetListAsync(poolsRequest);
            if (packagesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Packages Response is NULL"
                });
                return null;
            }
            else if (!packagesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(packagesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Packages Response is not successfull"
                });
                return null;
            }
            return packagesResponse;
        }
    }
}
