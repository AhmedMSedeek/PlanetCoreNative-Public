using PlanetCoreNative.Domain.Models.Database.Token.Get.GetList;

namespace PlanetCoreNative.Web.Models.Treasury.Index
{
    public class Model
    {
        //public Treasury Treasury { get; set; }
        public List<Domain.Models.Database.Treasury.Get.GetList.Treasury> Treasuries { get; set; }
        public List<Domain.Models.Database.TreasuryToken.Get.GetList.TreasuryToken> TreasuriesTokens { get; set; }
        public List<Token> Tokens { get; set; }
    }
}
