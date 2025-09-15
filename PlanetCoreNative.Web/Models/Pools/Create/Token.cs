namespace PlanetCoreNative.Web.Models.Pools.Create
{
    public class Token
    {
        public Token()
        {
            TokenIdentifier = "";
            Name = "";
            Symbol = "";
        }
        public string TokenIdentifier { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }
    }
}
