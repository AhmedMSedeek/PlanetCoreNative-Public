using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Agents
{
    public class ManagerAgent
    {
        protected DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext> PlanetCoreNativeDBContextOptions { get; set; }
        private Workers.DataSynchronizer.Agent DataSynchronizerAgent { get; set; }
        private Workers.TokensPricesUpdater.Agent TokensPricesUpdaterAgent { get; set; }
        private Workers.TradesValuesCalculator.Agent TradesValuesCalculatorAgent { get; set; }
        public ManagerAgent(DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext> planetCoreNativeDBContextOptions)
        {
            PlanetCoreNativeDBContextOptions = planetCoreNativeDBContextOptions;
            DataSynchronizerAgent = new Workers.DataSynchronizer.Agent(planetCoreNativeDBContextOptions, Shared.Settings.Agents.DataSynchronizer.Interval);
            TokensPricesUpdaterAgent = new Workers.TokensPricesUpdater.Agent(planetCoreNativeDBContextOptions, Shared.Settings.Agents.TokensPricesUpdater.Interval);
            TradesValuesCalculatorAgent = new Workers.TradesValuesCalculator.Agent(planetCoreNativeDBContextOptions, Shared.Settings.Agents.TradesValuesCalculator.Interval);
        }
        public async Task RunWorkersAsync(CancellationToken cancellationToken)
        {
            var tasks = new List<Task>();
            tasks.Add(DataSynchronizerAgent.ExecuteAsync(cancellationToken));
            tasks.Add(TokensPricesUpdaterAgent.ExecuteAsync(cancellationToken));
            tasks.Add(TradesValuesCalculatorAgent.ExecuteAsync(cancellationToken));
            await Task.WhenAll(tasks);
        }
    }
}
