namespace PlanetCoreNative.Web.Models.Tokens.Index
{
    public class Token
    {
        public Guid Id { get; set; }
        public string ResourceAddress { get; set; }
        public string? Name { get; set; }
        public string? Symbol { get; set; }
        public string? IconURL { get; set; }
        public string TotalLiquidity { get; set; }
    }
}
