using Microsoft.EntityFrameworkCore;

namespace PlanetCoreNative.API.CodeBase
{
    internal static class BasicData
    {
       
        internal static DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext>? DBOptions { get; set; }
        internal static async Task InitializeAsync(string planetCoreNativeDBConncetionString)
        {
            DBOptions = new DbContextOptionsBuilder<DAL.ORM.PlanetCoreNativeDbContext>()
                .UseSqlServer(
                        planetCoreNativeDBConncetionString
                        , sqlServerOptions =>
                                sqlServerOptions.CommandTimeout((int)TimeSpan.FromMinutes(1).TotalSeconds)
                    )
                .Options;
        }
       
    }
}
