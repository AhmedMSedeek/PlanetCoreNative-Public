using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Keys.API
{
    public static class Setting
    {
        public static readonly string Controller = "Setting";
        public static class Actions
        {
            public static readonly string GetList = "GetList";
        }
        public static class ApplicationVersion
        {
            public static readonly Guid Id = new Guid("2FFD854B-277A-4080-B516-EBB947F225F1");
            public static readonly string Name = "ApplicationVersion";

        }
    }
}
