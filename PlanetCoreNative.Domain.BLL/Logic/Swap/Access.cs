using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Domain.BLL.Extensions;
using PlanetCoreNative.Domain.Models.Logic.Swap.GetSwapAmounts;
using Singulink.Numerics;
using System.Numerics;
using System.Security.Cryptography;

namespace PlanetCoreNative.Domain.BLL.Logic.Swap
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        internal async Task GetSwapAmountsAsync(Models.Logic.Swap.GetSwapAmounts.Request request, Models.Logic.Swap.GetSwapAmounts.Response response)
        {
            List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount> swapInputAmounts;
            var liquidityPools = await dbContext.LiquidityPools
                                                            .Include(i => i.LiquidityPoolParts)
                                                            .Include(i => i.PoolRules)
                                                                .ThenInclude(i => i.FeeRule)
                                                            .Where(i =>
                                                                        i.Id != new Guid("BDBC0377-BAA9-4F2C-A01F-99EFD4044618")
                                                                        && i.LiquidityPoolStatusId == Shared.Keys.Database.LiquidityPoolStatus.Active
                                                                        && i.LiquidityPoolParts.Any(p => p.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && p.TokenId == request.FromTokenId && p.Amount != "0")
                                                                        && i.LiquidityPoolParts.Any(p => p.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && p.TokenId == request.ToTokenId && p.Amount != "0")
                                                                    )
                                                            .ToListAsync();
            if (liquidityPools.Count() == 0)
            {
                // no available pools
                response.InputAmounts = null;
                response.Errors.Add(
                        new Models.BaseClasses.ErrorModel()
                        {
                            Message = "No pools available!"
                        });
                response.Success = false;
                return;
            }
            //else if (liquidityPools.Count() == 1)
            //{
            //    // only one pool, the swap will go through it
            //    swapInputAmounts = new List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount>()
            //    {
            //        new Models.Logic.Swap.GetSwapAmounts.SwapInputAmount()
            //        {
            //            LiquidityPoolId = liquidityPools[0].Id,
            //            Amount = request.FromAmount
            //        }
            //    };
            //    response.InputAmounts = swapInputAmounts;
            //    response.OutputAmount = (await CalculateOutputAsync(request, liquidityPools, swapInputAmounts)).Output;
            //    response.Success = true;
            //    return;
            //}
            //// more than one pool available, do the AI work

            //if (liquidityPools.Count() > 3)
            //{
            //    // fast round to determin top 3 pools
            //    var phase1InputAmounts = await DetermineSwapAmounts_OneRoundAsync(request, liquidityPools, 1000000000);
            //    phase1InputAmounts = phase1InputAmounts
            //                            .Where(i => i.Amount > 0)
            //                            .OrderByDescending(i => i.Amount)
            //                            .ToList();
            //    if (phase1InputAmounts.Count() <= 3)
            //    {
            //        // already 3 or less non zero inputs
            //        response.InputAmounts = phase1InputAmounts;
            //        response.OutputAmount = (await CalculateOutputAsync(request, liquidityPools, phase1InputAmounts)).Output;
            //        response.Success = true;
            //        return;
            //    }
            //    // more than 3 non-zero inputs, proceed to phase 2
            //    phase1InputAmounts = phase1InputAmounts
            //                            .OrderByDescending(i => i.Amount)
            //                            .Take(3)
            //                            .ToList();
            //    liquidityPools = liquidityPools
            //                                    .Where(p => phase1InputAmounts.Any(i => i.LiquidityPoolId == p.Id))
            //                                    .ToList();
            //}
            //var phase2InputAmounts = await DetermineSwapAmounts_OneRoundAsync(request, liquidityPools, 1000000000);
            //response.InputAmounts = phase2InputAmounts;
            //response.OutputAmount = (await CalculateOutputAsync(request, liquidityPools, phase2InputAmounts)).Output;

            var SHC = new StochasticHillClimbing(request.FromTokenId, request.ToTokenId, liquidityPools, request.FromAmount);
            var inputAmounts = await SHC.OptimizeWithRestartsAsync(1);
            response.InputAmounts = inputAmounts.Select(i =>
                                                                new SwapInputAmount()
                                                                {
                                                                    LiquidityPoolId = i.pool.Id,
                                                                    Amount = i.amount
                                                                }
                                                        ).ToList();
            response.OutputAmount = (await CalculateOutputAsync(request, liquidityPools, response.InputAmounts)).Output;
            response.Success = true;
        }
        private async Task<List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount>?> DetermineSwapAmounts_OneRoundAsync(Models.Logic.Swap.GetSwapAmounts.Request request, List<DAL.ORM.LiquidityPool> liquidityPools, int maxIterations)
        {
            var state = await ConstructRandomStateAsync(request, liquidityPools);
            var outputTuple = await CalculateOutputAsync(request, liquidityPools, state);
            var output = outputTuple.Output;
            var calculatedOutputs = outputTuple.CalculatedOutputs;
            var bestState = state;
            var bestOutput = output;
            List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount> adjacentState;
            double adjacentOutput;

            int iteration = 0;
            double currTemp = 100000.0;
            double alpha = 0.9995;

            while (iteration < maxIterations && currTemp > 0.0001)
            {
                var adjacentStateTuple = await ConstructAdjacentStateAsync(request, liquidityPools, state, calculatedOutputs);
                adjacentState = adjacentStateTuple.State;
                calculatedOutputs = adjacentStateTuple.CalculatedOutputs;
                var adjacentOutputTuple = await CalculateOutputAsync(request, liquidityPools, adjacentState, calculatedOutputs);
                adjacentOutput = adjacentOutputTuple.Output;
                calculatedOutputs = adjacentOutputTuple.CalculatedOutputs;
                if (adjacentOutput > bestOutput)
                {
                    bestState = adjacentState;
                    bestOutput = adjacentOutput;
                }
                double probability = Shared.CodeBase.RandomNumberProvider.NextDouble();
                var acceptancePropability = AcceptanceProb(output, adjacentOutput, currTemp);
                if (acceptancePropability > probability)
                {
                    state = adjacentState;
                    output = adjacentOutput;
                }
                currTemp = currTemp * alpha;
                ++iteration;
            }

            return bestState;
        }
        private async Task<List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount>> ConstructRandomStateAsync(Models.Logic.Swap.GetSwapAmounts.Request request, List<DAL.ORM.LiquidityPool> liquidityPools)
        {
            var inputs = new List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount>();
            double totalAmount = 0;
            var randomlyOrderPools = liquidityPools.OrderBy(i => Guid.NewGuid()).ToList();
            foreach (var liquidityPool in randomlyOrderPools)
            {
                var randomAmount = await GenerateRandomAmountAsync(request.FromAmount);
                if (totalAmount + randomAmount > request.FromAmount)
                    randomAmount = request.FromAmount - totalAmount;
                totalAmount += randomAmount;
                var input = new Models.Logic.Swap.GetSwapAmounts.SwapInputAmount()
                {
                    LiquidityPoolId = liquidityPool.Id,
                    Amount = randomAmount
                };
                inputs.Add(input);
            }
            inputs = await NormalizeAmountsAsync(inputs, request.FromAmount);
            return inputs;
        }
        private async Task<List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount>> NormalizeAmountsAsync(List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount> inputs, double requiredTotalAmount)
        {
            double totalAmounts = 0;
            foreach (var input in inputs)
            {
                totalAmounts += input.Amount;
            }
            var ratio = requiredTotalAmount / totalAmounts;
            foreach (var input in inputs)
            {
                input.Amount = (input.Amount * ratio);
                //var precision = 18 + input.Amount.Precision - input.Amount.DecimalPlaces;
                //if (precision <= 0)
                //    input.Amount = 0;
                //else if (precision >= input.Amount.Precision)
                //    ;
                //else
                //    input.Amount = BigDecimal.TruncateToPrecision(input.Amount, precision);
            }
            return inputs;
        }
        private async Task<(List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount> State, Dictionary<Guid, double> CalculatedOutputs)> ConstructAdjacentStateAsync(Models.Logic.Swap.GetSwapAmounts.Request request, List<DAL.ORM.LiquidityPool> liquidityPools, List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount> state, Dictionary<Guid, double> calculatedOutputs)
        {
            var inputIndexToChange = RandomNumberGenerator.GetInt32(0, state.Count);
            var newAmount = await GenerateRandomAmountAsync(request.FromAmount);
            var remainingDifference = state[inputIndexToChange].Amount - newAmount;
            state[inputIndexToChange].Amount = newAmount;
            calculatedOutputs.Remove(state[inputIndexToChange].LiquidityPoolId);
            while (remainingDifference != 0)
            {
                var inputIndexToChange2 = RandomNumberGenerator.GetInt32(0, state.Count);
                if (inputIndexToChange2 == inputIndexToChange)
                    continue;
                double allowedDifference;
                if (remainingDifference > 0)
                {
                    allowedDifference = remainingDifference;
                }
                else
                {
                    allowedDifference = -1 * state[inputIndexToChange2].Amount;
                    if (allowedDifference < remainingDifference)
                        allowedDifference = remainingDifference;
                }
                state[inputIndexToChange2].Amount += allowedDifference;
                remainingDifference -= allowedDifference;
                calculatedOutputs.Remove(state[inputIndexToChange2].LiquidityPoolId);
            }

            //state = await NormalizeAmountsAsync(state, request.FromAmount);
            return (state, calculatedOutputs);
        }
        private async Task<double> GenerateRandomAmountAsync(double maxAmount)
        {
            var maxAmountLength = maxAmount.ToString("F18").Replace("0.", "").Replace(".", "").TrimStart('0').Length;
            //var maxAmountLength = maxAmount.Precision;
            //var index = Math.Log(maxAmountLength, 2);
            //var bitsCount = Math.Ceiling(index);
            var bytesCount = 0;
            int[,] bytesCountMap = new int[,] {
                                           {1, 1}, {2, 1},
                                           {3, 2}, {4, 2},
                                           {5, 3}, {6, 3}, {7, 3},
                                           {8, 4}, {9, 4},
                                           {10, 5}, {11, 5}, {12, 5},
                                           {13, 6}, {14, 6},
                                           {15, 7}, {16, 7},
                                           {17, 8}, {18, 8}, {19, 8},
                                           {20, 9}, {21, 9},
                                           {22, 10}, {23, 10}, {24, 10},
                                           {25, 11}, {26, 11},
                                           {27, 12}, {28, 12},
                                           {29, 13}, {30, 13}, {31, 13},
                                           {32, 14}, {33, 14},
                                           {34, 15}, {35, 15}, {36, 15},
                                           //{37, 16}, {38, 16},
                                        };
            bytesCount = bytesCountMap[maxAmountLength - 1, 1];
            double decimalValue;
            do
            {
                var bytes = RandomNumberGenerator.GetBytes(bytesCount);
                var intValue = new BigInteger(bytes);
                //decimalValue = new BigDecimal(intValue, -18);
                decimalValue = ((double)intValue) / 1000000000000000000;
            } while (decimalValue >= maxAmount || decimalValue < 0);
            return decimalValue;
        }
        private async Task<(double Output, Dictionary<Guid, double> CalculatedOutputs)> CalculateOutputAsync(Models.Logic.Swap.GetSwapAmounts.Request request, List<DAL.ORM.LiquidityPool> liquidityPools, List<Models.Logic.Swap.GetSwapAmounts.SwapInputAmount> inputs, Dictionary<Guid, double> calculatedOutputs = null)
        {
            if (calculatedOutputs == null)
                calculatedOutputs = new Dictionary<Guid, double>();
            double totalOutput = 0;
            foreach (var input in inputs)
            {
                double outputAmount;
                if (calculatedOutputs.ContainsKey(input.LiquidityPoolId))
                    outputAmount = calculatedOutputs[input.LiquidityPoolId];
                else
                {
                    var liquidityPool = liquidityPools
                                            .Single(i => i.Id == input.LiquidityPoolId);
                    outputAmount = await liquidityPool.CalculateOutputAsync(request.FromTokenId, request.ToTokenId, input.Amount);
                    calculatedOutputs.Add(input.LiquidityPoolId, outputAmount);
                }
                totalOutput += outputAmount;
            }
            return (totalOutput, calculatedOutputs);
        }
        //private async Task<double> CalculateOutputAsync(Models.Logic.Swap.GetSwapAmounts.Request request, DAL.ORM.LiquidityPool liquidityPool, Models.Logic.Swap.GetSwapAmounts.SwapInputAmount input)
        //{
        //    var netInputAmount = (double)input.Amount;
        //    var percentageFeeRules = liquidityPool.PoolRules
        //                                    .Where(i =>
        //                                                i.PoolRuleTypeId == Shared.Keys.Database.PoolRuleType.FeeRule
        //                                                && i.FeeRule.FeeRuleTypeId == Shared.Keys.Database.FeeRuleType.Percentage
        //                                            )
        //                                    .Select(i => i.FeeRule)
        //                                    .ToList();
        //    foreach (var feeRule in percentageFeeRules)
        //    {
        //        var feeValue = (double)input.Amount * double.Parse(feeRule.Value);
        //        //var precision = 18 + feeValue.Precision - feeValue.DecimalPlaces;
        //        //if (precision <= 0)
        //        //    feeValue = 0;
        //        //else if (precision >= feeValue.Precision)
        //        //    ;
        //        //else
        //        //    feeValue = BigDecimal.TruncateToPrecision(feeValue, precision);
        //        netInputAmount = netInputAmount - feeValue;
        //    }
        //    var inputTokenPart = liquidityPool.LiquidityPoolParts
        //                                            .Single(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && i.TokenId == request.FromTokenId);
        //    var inputTokenLiquidityAmount = double.Parse(inputTokenPart.Amount);
        //    var outputTokenPart = liquidityPool.LiquidityPoolParts
        //                                            .Single(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && i.TokenId == request.ToTokenId);
        //    var outputTokenLiquidityAmount = double.Parse(outputTokenPart.Amount);

        //    double outputAmount = 0;
        //    if (liquidityPool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.StandardPool)
        //    {
        //        var currentProduct = inputTokenLiquidityAmount * outputTokenLiquidityAmount;
        //        var inputTokenNewLiquidityAmount = inputTokenLiquidityAmount + netInputAmount;
        //        var outputTokenNewLiquidityAmount = currentProduct / inputTokenNewLiquidityAmount;
        //        outputAmount = outputTokenLiquidityAmount - outputTokenNewLiquidityAmount;
        //        //var precision = 18 + outputAmount.Precision - outputAmount.DecimalPlaces;
        //        //if (precision <= 0)
        //        //    outputAmount = 0;
        //        //else if (precision >= outputAmount.Precision)
        //        //    ;
        //        //else
        //        //    outputAmount = BigDecimal.TruncateToPrecision(outputAmount, 18 + outputAmount.Precision - outputAmount.DecimalPlaces);
        //    }
        //    else if(liquidityPool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.IndexPool)
        //    {
        //        //var inputTokenWeight = BigDecimal.Parse(inputTokenPart.Weight);
        //        //var outputTokenWeight = BigDecimal.Parse(outputTokenPart.Weight);

        //        //var internalCalc = inputTokenLiquidityAmount / (inputTokenLiquidityAmount + netInputAmount);
        //        //var power = inputTokenWeight / outputTokenWeight;
        //        //internalCalc = BigDecimal.Pow(internalCalc, power);
        //        //internalCalc = 1 - internalCalc;
        //        //internalCalc = outputTokenLiquidityAmount * internalCalc;
        //        //outputAmount = internalCalc;
        //    }
        //    return outputAmount;
        //}
        static double AcceptanceProb(double output, double adjacentOutput, double currTemp)
        {
            if (adjacentOutput > output)
                return 1.0;
            else
            {
                var difference = adjacentOutput - output;
                var average = (adjacentOutput + adjacentOutput) / 2;
                var differencePercentage = difference / average * 100;
                //return Math.Exp((double.Parse(adjacentOutput.ToString("F18")) - double.Parse(output.ToString("F18"))) / currTemp);
                var acceptancePropability = Math.Exp(differencePercentage / currTemp);
                return acceptancePropability;
            }
        }
    }
}
