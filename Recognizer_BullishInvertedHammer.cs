using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Project_3
{
    /// <summary>
    /// Recognizer for the Bullish Inverted Hammer candlestick pattern.
    /// A Bullish Inverted Hammer occurs when:
    /// 1. The candle is bullish (close > open).
    /// 2. It has a long upper tail (at least twice the body size).
    /// 3. It has a small lower tail (<= 25% of the body size).
    /// This pattern often signals a potential reversal or resistance level in a downtrend.
    /// </summary>
    public class Recognizer_BullishInvertedHammer : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Inverted Hammer patterns are single-candle patterns, so length is 1.
        /// </summary>
        public Recognizer_BullishInvertedHammer() : base("Bullish Inverted Hammer", 1) { }

        /// <summary>
        /// Checks whether the Bullish Inverted Hammer pattern occurs at the specified index.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Index of the candle to check</param>
        /// <returns>True if the Bullish Inverted Hammer is detected, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure the index is within valid range
            if (i < 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference the current candle
            var cs = lscs[i];

            // Step 2: Candle must be bullish
            if (!cs.isBullish)
                return false;

            // Step 3: Check candlestick shape
            // longUpper: upper tail must be at least twice the body size
            bool longUpper = cs.upperTailRange >= cs.bodyRange * 2;

            // smallLower: lower tail must be very small (<= 25% of body size)
            bool smallLower = cs.lowerTailRange <= cs.bodyRange * 0.25m;

            // Step 4: Return true only if both conditions are satisfied
            return longUpper && smallLower;
        }
    }
}

