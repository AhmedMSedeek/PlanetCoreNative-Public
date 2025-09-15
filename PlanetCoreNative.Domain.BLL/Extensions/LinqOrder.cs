using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Extensions
{
    public static class LinqOrder
    {
        public static IOrderedQueryable<T>? ApplyOrderFields<T>(this IQueryable<T> items, List<OrderField> orderFields)
        {
            IOrderedQueryable<T>? orderedItems = null;
            for (int i = 0; i < orderFields.Count; i++)
            {
                var sortField = orderFields[i];
                if (i == 0)
                {
                    if (sortField.OrderType.Trim().ToLower() == "asc")
                        orderedItems = items.OrderBy(e => EF.Property<object>(e, sortField.FieldName));
                    else if (sortField.OrderType.Trim().ToLower() == "desc")
                        orderedItems = items.OrderByDescending(e => EF.Property<object>(e, sortField.FieldName));
                }
                else
                {
                    if (sortField.OrderType.Trim().ToLower() == "asc")
                        orderedItems = orderedItems.ThenBy(e => EF.Property<object>(e, sortField.FieldName));
                    else if (sortField.OrderType.Trim().ToLower() == "desc")
                        orderedItems = orderedItems.ThenByDescending(e => EF.Property<object>(e, sortField.FieldName));
                }
            }
            return orderedItems;
        }
    }
}
