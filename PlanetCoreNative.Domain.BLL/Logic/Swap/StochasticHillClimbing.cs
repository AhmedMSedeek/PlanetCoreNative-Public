using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using PlanetCoreNative.DAL.ORM;
using PlanetCoreNative.Domain.BLL.Extensions;

namespace PlanetCoreNative.Domain.BLL.Logic.Swap
{
    internal class StochasticHillClimbing
    {
        private readonly Guid _inputTokenId;
        private readonly Guid _outputTokenId;
        private readonly List<LiquidityPool> _pools;
        private readonly double _requiredTotalAmount;
        private readonly RandomNumberGenerator _rng;

        public StochasticHillClimbing(Guid inputTokenId, Guid outputTokenId, List<LiquidityPool> pools, double requiredTotalAmount)
        {
            _inputTokenId = inputTokenId;
            _outputTokenId = outputTokenId;
            _pools = pools;
            _requiredTotalAmount = requiredTotalAmount;
            _rng = RandomNumberGenerator.Create();
        }

        public async Task<List<(LiquidityPool pool, double amount)>> OptimizeWithRestartsAsync(int restartCount = 10)
        {
            List<(LiquidityPool pool, double amount)> bestState = null;
            double bestOutput = double.MinValue;

            for (int i = 0; i < restartCount; i++)
            {
                var currentState = await OptimizeAsync();
                var currentOutput = await CalculateTotalOutputAsync(currentState);

                if (currentOutput > bestOutput)
                {
                    bestOutput = currentOutput;
                    bestState = currentState;
                }
            }

            return bestState;
        }

        private async Task<List<(LiquidityPool pool, double amount)>> OptimizeAsync()
        {
            var topPools = await FilterTopPoolsAsync(4);
            return await HillClimbAsync(topPools, maxIterations: 5000, initialTemperature: 1.0, coolingRate: 0.995);
        }

        private async Task<List<LiquidityPool>> FilterTopPoolsAsync(int topCount)
        {
            var poolScores = new List<(LiquidityPool pool, double score)>();

            foreach (var pool in _pools)
            {
                var output = await pool.CalculateOutputAsync(_inputTokenId, _outputTokenId, _requiredTotalAmount / _pools.Count);
                poolScores.Add((pool, output));
            }

            return poolScores
                .OrderByDescending(x => x.score)
                .Take(topCount)
                .Select(x => x.pool)
                .ToList();
        }

        private async Task<List<(LiquidityPool pool, double amount)>> HillClimbAsync(List<LiquidityPool> pools, int maxIterations, double initialTemperature, double coolingRate)
        {
            var state = InitializeState(pools);
            double currentOutput = await CalculateTotalOutputAsync(state);

            double temperature = initialTemperature;

            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                var adjacentState = GenerateAdjacentState(state);
                double adjacentOutput = await CalculateTotalOutputAsync(adjacentState);

                if (ShouldAccept(currentOutput, adjacentOutput, temperature))
                {
                    state = adjacentState;
                    currentOutput = adjacentOutput;
                }

                // Dynamically adjust cooling rate
                temperature *= Math.Pow(coolingRate, iteration / (double)maxIterations);
            }

            return state;
        }

        private List<(LiquidityPool pool, double amount)> InitializeState(List<LiquidityPool> pools)
        {
            var totalLiquidity = pools.Sum(p => p.LiquidityPoolParts.Where(pa => pa.TokenId == _inputTokenId && pa.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity).Sum(pa => double.Parse(pa.Amount)));

            return pools.Select(pool => (
                pool,
                amount: _requiredTotalAmount * (pool.LiquidityPoolParts.Where(pa => pa.TokenId == _inputTokenId && pa.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity).Sum(pa => double.Parse(pa.Amount)) / totalLiquidity)
            )).ToList();
        }

        private List<(LiquidityPool pool, double amount)> GenerateAdjacentState(List<(LiquidityPool pool, double amount)> state)
        {
            var newState = new List<(LiquidityPool pool, double amount)>(state);

            int index = GetRandomNumber(newState.Count);
            var (pool, currentAmount) = newState[index];

            double adjustment = (GetRandomDouble() - 0.5) * _requiredTotalAmount * 0.1;
            double newAmount = Math.Max(currentAmount + adjustment, 0);

            double difference = newAmount - currentAmount;
            newState[index] = (pool, newAmount);

            for (int i = 0; i < newState.Count; i++)
            {
                if (i == index) continue;
                newState[i] = (newState[i].pool, newState[i].amount - difference * (newState[i].amount / _requiredTotalAmount));
            }

            return NormalizeState(newState);
        }

        private List<(LiquidityPool pool, double amount)> NormalizeState(List<(LiquidityPool pool, double amount)> state)
        {
            // handle empty input quickly
            if (state == null || state.Count == 0)
                return state;

            // compute total in decimal to allow high-precision rounding
            decimal totalAmountDec = state.Sum(x => Convert.ToDecimal(x.amount));

            // protect against divide-by-zero
            if (totalAmountDec == 0m)
            {
                // decide behaviour: return all zeros (normalized) to avoid divide-by-zero
                return state.Select(x => (x.pool, 0.0)).ToList();
            }

            decimal requiredTotalDec = Convert.ToDecimal(_requiredTotalAmount);
            decimal scale = requiredTotalDec / totalAmountDec;

            return state.Select(x =>
            {
                decimal amountDec = Convert.ToDecimal(x.amount) * scale;
                // round to 18 decimal places (default MidpointRounding.ToEven)
                decimal roundedDec = Math.Round(amountDec, 18);
                // convert back to double for the method's return type
                double roundedDouble = (double)roundedDec;
                return (x.pool, roundedDouble);
            }).ToList();
        }


        private async Task<double> CalculateTotalOutputAsync(List<(LiquidityPool pool, double amount)> state)
        {
            double totalOutput = 0;

            foreach (var (pool, amount) in state)
            {
                totalOutput += await pool.CalculateOutputAsync(_inputTokenId, _outputTokenId, amount);
            }

            return totalOutput;
        }

        private bool ShouldAccept(double currentOutput, double adjacentOutput, double temperature)
        {
            if (adjacentOutput > currentOutput) return true;

            double probability = Math.Exp((adjacentOutput - currentOutput) / temperature);
            return GetRandomDouble() < probability;
        }

        private int GetRandomNumber(int maxValue)
        {
            byte[] randomBytes = new byte[4];
            _rng.GetBytes(randomBytes);
            int randomValue = BitConverter.ToInt32(randomBytes, 0) & 0x7FFFFFFF;
            return randomValue % maxValue;
        }

        private double GetRandomDouble()
        {
            byte[] randomBytes = new byte[8];
            _rng.GetBytes(randomBytes);
            return BitConverter.ToUInt64(randomBytes, 0) / (double)ulong.MaxValue;
        }
    }

}
