using PlanetCoreNative.Shared.CodeBase.Extensions;
using System.Collections.Generic;

namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class LiquidityPool
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetListAsync(List<Guid>? ids, List<string>? liquidityProvidersAddresses, Models.BaseClasses.Response response)
        {
            var poolsResponse = await GetListAsync(ids, 0, int.MaxValue, null, liquidityProvidersAddresses, response);
            return poolsResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetListAsync(List<Guid>? ids, List<Guid>? liquidityTokensIds, Models.BaseClasses.Response response)
        {
            var poolsResponse = await GetListAsync(ids, 0, int.MaxValue, liquidityTokensIds, null, response);
            return poolsResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetListAsync(List<Guid>? ids, int skip, int take, Models.BaseClasses.Response response)
        {
            var poolsResponse = await GetListAsync(ids, skip, take, null, null, response);
            return poolsResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetListAsync(List<Guid>? ids, Models.BaseClasses.Response response)
        {
            var poolsResponse = await GetListAsync(ids, 0, int.MaxValue, null, null, response);
            return poolsResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetListAsync(List<Guid>? ids, int skip, int take, List<Guid>? liquidityTokensIds, List<string>? liquidityProvidersAddresses, Models.BaseClasses.Response response)
        {
            var poolsRequest = new PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Request()
            {
                Ids = ids,
                Skip = skip,
                Take = take,
                LiquidityTokensIds = liquidityTokensIds,
                LiquidityProvidersAddresses = liquidityProvidersAddresses,
                OrderFields = new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>()
                {
                    new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Timestamp = DateTime.Now
            };
            var poolsService = new PlanetCoreNative.Domain.BLL.Database.LiquidityPool.Service(BasicData.DBOptions);
            var poolsResponse = await poolsService.GetListAsync(poolsRequest);
            if (poolsResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Response is NULL"
                });
                return null;
            }
            else if (!poolsResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(poolsResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Response is not successfull"
                });
                return null;
            }
            return poolsResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetCount.Response?> GetCountAsync(Models.BaseClasses.Response response)
        {
            var poolsCountRequest = new PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetCount.Request()
            {
                Timestamp = DateTime.Now
            };
            var poolsService = new PlanetCoreNative.Domain.BLL.Database.LiquidityPool.Service(BasicData.DBOptions);
            var poolsResponse = await poolsService.GetCountAsync(poolsCountRequest);
            if (poolsResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Count Response is NULL"
                });
                return null;
            }
            else if (!poolsResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(poolsResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Count Response is not successfull"
                });
                return null;
            }
            return poolsResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetTotalValueLocked.Response?> GetTotalValueLockedAsync(Models.BaseClasses.Response response)
        {
            var poolsCountRequest = new PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetTotalValueLocked.Request()
            {
                Timestamp = DateTime.Now
            };
            var poolsService = new PlanetCoreNative.Domain.BLL.Database.LiquidityPool.Service(BasicData.DBOptions);
            var poolsResponse = await poolsService.GetTotalValueLockedAsync(poolsCountRequest);
            if (poolsResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Count Response is NULL"
                });
                return null;
            }
            else if (!poolsResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(poolsResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Count Response is not successfull"
                });
                return null;
            }
            return poolsResponse;
        }
    }
}
