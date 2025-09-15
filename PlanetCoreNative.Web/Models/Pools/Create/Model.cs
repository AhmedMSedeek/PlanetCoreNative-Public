namespace PlanetCoreNative.Web.Models.Pools.Create
{
    public class Model
    {
        public Model()
        {
            Input = new PoolInitializationInput();
        }
        public PoolInitializationInput Input { get; set; }
    }
}
