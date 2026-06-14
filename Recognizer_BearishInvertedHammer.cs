using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Recognizer for the Bearish Inverted Hammer candlestick pattern.
    /// A Bearish Inverted Hammer occurs when:
    /// 1. The candle is bearish (close < open).
    /// 2. It has a very long upper tail (at least twice the body length).
    /// 3. It has a very small lower tail (<= 25% of the body).
    /// This pattern can signal a potential reversal in a downtrend, indicating temporary buying pressure.
    /// </summary>
    public class Recognizer_BearishInvertedHammer : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Inverted Hammer patterns are single-candle patterns, so length is 1.
        /// </summary>
        public Recognizer_BearishInvertedHammer() : base("Bearish Inverted Hammer", 1) { }

        /// <summary>
        /// Checks whether the Bearish Inverted Hammer pattern occurs at the specified index.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Index of the candle to check</param>
        /// <returns>True if the Bearish Inverted Hammer is detected, otherwise false</returns>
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
            // longUpper: upper tail must be at least twice the body length
            bool longUpper = cs.upperTailRange >= cs.bodyRange * 2;

            // smallLower: lower tail must be very small (<= 25% of the body)
            bool smallLower = cs.lowerTailRange <= cs.bodyRange * 0.25m;

            // Step 4: Return true only if both conditions are met
            return longUpper && smallLower;
        }
    }
}