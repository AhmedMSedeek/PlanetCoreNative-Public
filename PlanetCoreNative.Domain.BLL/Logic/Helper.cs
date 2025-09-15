using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;

namespace PlanetCoreNative.Domain.BLL.Logic
{
    internal static class Helper
    {
        internal static async Task HandleRequestExceptionAsync(Exception ex, Models.BaseClasses.Response response)
        {
            await Shared.CodeBase.Logger.LogErrorAsync(ex);
            response.Success = false;
            response.Errors = new List<Models.BaseClasses.ErrorModel>()
                {
                    new Models.BaseClasses.ErrorModel()
                    {
                        Message = "Unexpected Error Occured"
                        //ShowToUser = true
                    }
                };
            Logic.Helper.AddExceptionToErrors(ex, response.Errors);
            response.Timestamp = DateTime.UtcNow;
        }
        internal static void AddExceptionToErrors(Exception exception, List<Models.BaseClasses.ErrorModel> errors)
        {
            Exception? tempExeption = exception;
            while (tempExeption != null)
            {
                var error = new Models.BaseClasses.ErrorModel()
                {
                    Message = tempExeption.Message
                    //ShowToUser = false
                };
                errors.Add(error);
                tempExeption = tempExeption.InnerException;
            }
        }
        public static IQueryable<T>? TryApplyOrderFields<T>(this IQueryable<T> items, List<OrderField>? orderFields, Models.BaseClasses.Response response)
        {
            if (orderFields == null || !orderFields.Any())
                return items;    // no order to apply

            var allowedOrderTypes = new List<string> { "asc", "desc" };
            if (orderFields.Any(i => !allowedOrderTypes.Contains(i.OrderType.Trim().ToLower())))
            {
                response.Errors.Add(
                         new Models.BaseClasses.ErrorModel()
                         {
                             Message = "Unsupported order type"
                             //ShowToUser = true
                         }
                     );
                response.Success = false;
                return null;
            }
            items = Extensions.LinqOrder.ApplyOrderFields(items, orderFields);
            return items;
        }
    }
}
