using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Extensions
{
    internal static class LiquidityPoolExtensions
    {
        internal static async Task<double> CalculateOutputAsync(this DAL.ORM.LiquidityPool liquidityPool, Guid inputTokenId, Guid outputTokenId, double inputAmount)
        {
            // Implement calculation logic for an index pool
            //return Task.FromResult(amount * 0.95m); // Example: 5% fee
            var netInputAmount = (double)inputAmount;
            var percentageFeeRules = liquidityPool.PoolRules
                                            .Where(i =>
                                                        i.PoolRuleTypeId == Shared.Keys.Database.PoolRuleType.FeeRule
                                                        && i.FeeRule.FeeRuleTypeId == Shared.Keys.Database.FeeRuleType.Percentage
                                                    )
                                            .Select(i => i.FeeRule)
                                            .ToList();
            foreach (var feeRule in percentageFeeRules)
            {
                var feeValue = (double)inputAmount * double.Parse(feeRule.Value);
                //var precision = 18 + feeValue.Precision - feeValue.DecimalPlaces;
                //if (precision <= 0)
                //    feeValue = 0;
                //else if (precision >= feeValue.Precision)
                //    ;
                //else
                //    feeValue = BigDecimal.TruncateToPrecision(feeValue, precision);
                netInputAmount = netInputAmount - feeValue;
            }
            var inputTokenPart = liquidityPool.LiquidityPoolParts
                                                    .Single(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && i.TokenId == inputTokenId);
            var inputTokenLiquidityAmount = double.Parse(inputTokenPart.Amount);
            var outputTokenPart = liquidityPool.LiquidityPoolParts
                                                    .Single(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && i.TokenId == outputTokenId);
            var outputTokenLiquidityAmount = double.Parse(outputTokenPart.Amount);

            double outputAmount = 0;
            if (liquidityPool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.StandardPool)
            {
                var currentProduct = inputTokenLiquidityAmount * outputTokenLiquidityAmount;
                var inputTokenNewLiquidityAmount = inputTokenLiquidityAmount + netInputAmount;
                var outputTokenNewLiquidityAmount = currentProduct / inputTokenNewLiquidityAmount;
                outputAmount = outputTokenLiquidityAmount - outputTokenNewLiquidityAmount;
                //var precision = 18 + outputAmount.Precision - outputAmount.DecimalPlaces;
                //if (precision <= 0)
                //    outputAmount = 0;
                //else if (precision >= outputAmount.Precision)
                //    ;
                //else
                //    outputAmount = BigDecimal.TruncateToPrecision(outputAmount, 18 + outputAmount.Precision - outputAmount.DecimalPlaces);
            }
            else if (liquidityPool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.IndexPool)
            {
                //var inputTokenWeight = BigDecimal.Parse(inputTokenPart.Weight);
                //var outputTokenWeight = BigDecimal.Parse(outputTokenPart.Weight);

                //var internalCalc = inputTokenLiquidityAmount / (inputTokenLiquidityAmount + netInputAmount);
                //var power = inputTokenWeight / outputTokenWeight;
                //internalCalc = BigDecimal.Pow(internalCalc, power);
                //internalCalc = 1 - internalCalc;
                //internalCalc = outputTokenLiquidityAmount * internalCalc;
                //outputAmount = internalCalc;

                /*
                 let mut internal_calc = in_token_balance / (in_token_balance + in_token_amount) ;
    let power = in_token_weight / out_token_weight;
    
    internal_calc = internal_calc.pow(power).unwrap();
    // let a = pdec!("2.54").pow(pdec!("2.54"));
    // internal_calc = scrypto_math::PowerDecimal::pow(&internal_calc, power);
    internal_calc = Decimal::ONE - internal_calc;
    internal_calc = out_token_balance * internal_calc;

    // let out_token_amount= Decimal::try_from(internal_calc.checked_round(18, RoundingMode::ToNearestMidpointTowardZero).unwrap()).unwrap();
    let out_token_amount = internal_calc;
    return out_token_amount;
                 * */
                var inTokenBalance = inputTokenLiquidityAmount;
                var inTokenAmount = netInputAmount;
                var internalCalc = inTokenBalance / (inTokenBalance + inTokenAmount);
                var inTokenWeight = double.Parse(inputTokenPart.Weight);
                var outTokenWeight = double.Parse(outputTokenPart.Weight);
                var power = inTokenWeight / outTokenWeight;
                internalCalc = Math.Pow(internalCalc, power);
                internalCalc = 1 - internalCalc;
                internalCalc = outputTokenLiquidityAmount * internalCalc;
                outputAmount = internalCalc;
            }
            return outputAmount;
        }
    }
}
