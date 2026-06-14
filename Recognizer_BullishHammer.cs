using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Recognizer for the Bullish Hammer candlestick pattern.
    /// A Bullish Hammer occurs when:
    /// 1. The candle is bullish (close > open).
    /// 2. It has a long lower tail (at least twice the body size).
    /// 3. It has a small upper tail (<= 25% of the body size).
    /// This pattern often signals a potential reversal or support level in a downtrend.
    /// </summary>
    public class Recognizer_BullishHammer : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Hammer patterns are single-candle patterns, so length is 1.
        /// </summary>
        public Recognizer_BullishHammer() : base("Bullish Hammer", 1) { }

        /// <summary>
        /// Checks whether the Bullish Hammer pattern occurs at the specified index.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Index of the candle to check</param>
        /// <returns>True if the Bullish Hammer is detected, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure the index is within the valid range
            if (i < 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference the current candle
            var cs = lscs[i];

            // Step 2: Candle must be bullish
            if (!cs.isBullish)
                return false;

            // Step 3: Check candlestick shape
            // longLower: lower tail must be at least twice the size of the body
            bool longLower = cs.lowerTailRange >= cs.bodyRange * 2;

            // smallUpper: upper tail must be very small (<= 25% of the body)
            bool smallUpper = cs.upperTailRange <= cs.bodyRange * 0.25m;

            // Step 4: Return true only if both conditions are satisfied
            return longLower && smallUpper;
        }
    }
}

