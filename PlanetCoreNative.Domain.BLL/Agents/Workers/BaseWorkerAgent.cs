using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers
{
    internal class BaseWorkerAgent
    {
        protected DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext> PlanetCoreNativeDBContextOptions { get; set; }
        public TimeSpan Interval { get; set; }
        internal BaseWorkerAgent(DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext> planetCoreNativeDBContextOptions, TimeSpan interval)
        {
            PlanetCoreNativeDBContextOptions = planetCoreNativeDBContextOptions;
            Interval = interval;
        }
        internal async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                //LoggingLibrary.Logger.Instance.LogInformation($"Worker of type \"{this.GetType().Name}\": \"{Name}\" is running at: {DateTimeOffset.UtcNow.AddHours(2)}");
                try
                {
                    await BaseFunctionAsync(cancellationToken);
                    await Task.Delay(Interval, cancellationToken);
                }
                catch (Exception ex)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        // exception is because cancellation is requested, do nothing
                    }
                }
            }
        }
        protected async virtual Task BaseFunctionAsync(CancellationToken cancellationToken)
        {
            // Do nothing, will be implemented in child classes
        }
    }
}
