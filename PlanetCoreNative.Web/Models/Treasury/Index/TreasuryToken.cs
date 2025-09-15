namespace PlanetCoreNative.Web.Models.Treasury.Index
{
    public class TreasuryToken
    {
        public Guid TokenId { get; set; }
        public string? TokenName { get; set; }
        public string? TokenSymbol { get; set; }
        public string? TokenIconURL { get; set; }
        public string? Amount { get; set; }
    }
}
