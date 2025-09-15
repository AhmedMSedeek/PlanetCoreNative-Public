using Microsoft.EntityFrameworkCore;

namespace PlanetCoreNative.Domain.Tests.Agents.Workers.DataSynchronizer
{
    [TestClass]
    public class Service
    {
        [TestMethod]
        public async Task SyncDatabaseDataAsync()
        {
            var service = new Domain.BLL.Agents.Workers.DataSynchronizer.Service(CodeBase.BasicData.PlanetCoreNativeDBContextOptions);
            var cancellationTokenSource = new CancellationTokenSource();
            await service.SyncDatabaseDataAsync(cancellationTokenSource.Token);
        }
    }
}