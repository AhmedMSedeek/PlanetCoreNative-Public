using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Tests.Agents.Workers.TradesValuesCalculator
{
    [TestClass]
    public class Service
    {
        [TestMethod]
        public async Task SyncDatabaseDataAsync()
        {
            var service = new Domain.BLL.Agents.Workers.TradesValuesCalculator.Service(CodeBase.BasicData.PlanetCoreNativeDBContextOptions);
            var cancellationTokenSource = new CancellationTokenSource();
            await service.CalculateTradesValuesAsync(cancellationTokenSource.Token);
        }
    }
}
