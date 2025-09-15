namespace PlanetCoreNative.Gateway.API.CodeBase
{
    internal static class Helper
    {
        //internal static async Task<List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>?> ConvertToDomainOrderFieldsAsync(List<Models.BaseClasses.Get.GetList.OrderField>? orderFields)
        //{
        //    if (orderFields == null)
        //        return null;
        //    var newOrderFields = orderFields.Select(i => new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField()
        //    {
        //        FieldName = i.FieldName,
        //        OrderType = i.OrderType
        //    }).ToList();
        //    return newOrderFields;
        //}
        internal static async Task<List<Models.BaseClasses.ErrorModel>?> ConvertToAPIErrorsAsync(List<PlanetCoreNative.Domain.Models.BaseClasses.ErrorModel>? errors)
        {
            if (errors == null)
                return null;
            var newErrors = errors.Select(i => new Models.BaseClasses.ErrorModel()
            {
                Id = i.Id,
                Message = i.Message
            }).ToList();
            return newErrors;
        }
    }
}
