using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Tests.Logic.Swap
{
    [TestClass]
    public class Service
    {
        [TestMethod]
        public async Task GetSwapAmountsAsync()
        {
            var request = new Domain.Models.Logic.Swap.GetSwapAmounts.Request()
            {
                FromTokenId = new Guid("322A6D21-80F6-42E4-ACBB-6D856AD18FB1"),      // XRD
                FromAmount = 1000,
                ToTokenId = new Guid("BA05460A-9B79-48AD-B217-FFD52E3FC1A4")        // Planet,
            };
            var service = new Domain.BLL.Logic.Swap.Service(CodeBase.BasicData.PlanetCoreNativeDBContextOptions);
            var response = await service.GetSwapAmountsAsync(request);

        }
    }
}
