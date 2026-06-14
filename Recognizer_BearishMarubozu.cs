using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Recognizer for the Bearish Marubozu candlestick pattern.
    /// A Bearish Marubozu occurs when:
    /// 1. The candle is bearish (close < open).
    /// 2. The body is very large, covering most of the candle's range (>= 90%).
    /// 3. Both upper and lower tails are tiny (<= 5% of total range).
    /// This pattern signals strong selling pressure with little to no wicks.
    /// </summary>
    public class Recognizer_BearishMarubozu : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and length.
        /// Marubozu patterns are single-candle patterns, so length is 1.
        /// </summary>
        public Recognizer_BearishMarubozu() : base("Bearish Marubozu", 1) { }

        /// <summary>
        /// Checks whether the Bearish Marubozu pattern occurs at the specified index.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Index of the candle to check</param>
        /// <returns>True if the Bearish Marubozu is detected, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure index is within bounds
            if (i < 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference the current candle
            var cs = lscs[i];

            // Step 2: Candle must be bearish
            if (!cs.isBearish)
                return false;

            // Step 3: Check candlestick shape
            // bodyLarge: body must cover at least 90% of total range
            bool bodyLarge = cs.bodyRange >= cs.range * 0.90m;

            // tinyUpper: upper tail must be <= 5% of total range
            bool tinyUpper = cs.upperTailRange <= cs.range * 0.05m;

            // tinyLower: lower tail must be <= 5% of total range
            bool tinyLower = cs.lowerTailRange <= cs.range * 0.05m;

            // Step 4: Return true only if all three conditions are satisfied
            return bodyLarge && tinyUpper && tinyLower;
        }
    }
}

