namespace PlanetCoreNative.Web.Models.Treasury.Index
{
    public class Treasury
    {
        public Guid Id { get; set; }
        public string ComponentAddress { get; set; }
        public List<TreasuryToken> TreasuryTokens { get; set; }
    }
}
