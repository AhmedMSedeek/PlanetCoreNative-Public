using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Tests.CodeBase
{
    [TestClass]
    public class Initialization
    {
        [AssemblyInitialize]
        public static async Task InitializeAssemblyAsync(TestContext testContext)
        {
            var databaseFolderLocation = Path.Combine(Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(Environment.ProcessPath).FullName).FullName).FullName).FullName).FullName, "PlanetCoreNative.DAL\\Database");
            var connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={DatabaseFolder}\\PlanetCoreNativeDB.mdf;Integrated Security=True;";
            connectionString = connectionString.Replace("{DatabaseFolder}", databaseFolderLocation);

            var planetCoreNativeDBContextOptions = new DbContextOptionsBuilder<DAL.ORM.PlanetCoreNativeDbContext>()
                .UseSqlServer(
                        connectionString
                        , sqlServerOptions =>
                                sqlServerOptions.CommandTimeout((int)TimeSpan.FromHours(1).TotalSeconds)
                    )
                .Options;
            await BasicData.InitializeAsync(planetCoreNativeDBContextOptions);
        }
    }
}
