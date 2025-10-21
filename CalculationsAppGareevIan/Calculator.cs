using System;
using System.Threading;
using System.Diagnostics;
using System.Numerics;

namespace CalculationsAppGareevIan
{
    public class Calculator
    {
        public int AddValue;
        public int FactorialValue;
        public int FactorialMinusValue;
        public int LoopIterations;
        public static double TotalCount = 0;

        private readonly object sync = new object();

        public event Action<BigInteger, double, double> OnFactDone;
        public event Action<BigInteger, double, double> OnFactMinusDone;
        public event Action<int, double, double> OnAddDone;
        public event Action<double, int, double> OnLoopDone;

        public void ComputeFactorial()
        {
            var sw = Stopwatch.StartNew();
            BigInteger res = 1;
            double currentTotal = 0;
            for (int i = 1; i <= FactorialValue; i++)
            {
                res *= i;
                lock (sync)
                {
                    TotalCount++;
                    currentTotal = TotalCount;
                }
            }
            sw.Stop();
            OnFactDone?.Invoke(res, currentTotal, sw.Elapsed.TotalMilliseconds);
        }

        public void ComputeFactorialMinusOne()
        {
            var sw = Stopwatch.StartNew();
            BigInteger res = 1;
            double currentTotal = 0;
            for (int i = 1; i < FactorialMinusValue; i++)
            {
                res *= i;
                lock (sync)
                {
                    TotalCount++;
                    currentTotal = TotalCount;
                }
            }
            sw.Stop();
            OnFactMinusDone?.Invoke(res, currentTotal, sw.Elapsed.TotalMilliseconds);
        }

        public void ComputeAddTwo()
        {
            var sw = Stopwatch.StartNew();
            int result = AddValue + 2;
            double currentTotal;
            lock (sync)
            {
                TotalCount++;
                currentTotal = TotalCount;
            }
            sw.Stop();
            OnAddDone?.Invoke(result, currentTotal, sw.Elapsed.TotalMilliseconds);
        }

        public void ExecuteLoop()
        {
            var sw = Stopwatch.StartNew();
            double currentTotal = 0;
            for (int i = 0; i < LoopIterations; i++)
            {
                for (int j = 0; j < 500; j++)
                {
                    lock (sync)
                    {
                        TotalCount++;
                        currentTotal = TotalCount;
                    }
                }
            }
            sw.Stop();
            OnLoopDone?.Invoke(currentTotal, LoopIterations, sw.Elapsed.TotalMilliseconds);
        }
    }
}