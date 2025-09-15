namespace PlanetCoreNative.Shared.Settings.Agents
{
    public class DataSynchronizer
    {
        public static TimeSpan Interval = new TimeSpan(0, 0, 1);
        public static TimeSpan SingleOperationInterval = new TimeSpan(0, 0, 0, 1);

        public static int PoolsSyncPatchSize = 20;
        public static int TokensSyncPatchSize = 20;
    }
}