using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Project_3
{
    /// <summary>
    /// Recognizer for the Bearish Hammer candlestick pattern.
    /// A Bearish Hammer occurs when:
    /// 1. The candle is bearish (close < open).
    /// 2. It has a very small upper tail.
    /// 3. It has a long lower tail (at least twice the body length).
    /// This pattern often indicates a potential reversal or support level in a downtrend.
    /// </summary>
    public class Recognizer_BearishHammer : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Hammer patterns are single-candle patterns, so length is 1.
        /// </summary>
        public Recognizer_BearishHammer() : base("Bearish Hammer", 1) { }

        /// <summary>
        /// Checks whether the Bearish Hammer pattern occurs at the specified index in the candlestick list.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Index of the candle to check</param>
        /// <returns>True if the Bearish Hammer is detected at this candle, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure index is within bounds
            if (i < 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference the current candle
            var cs = lscs[i];

            // Step 2: The candle must be bearish (close < open)
            if (!cs.isBearish)
                return false;

            // Step 3: Check candlestick shape
            // longLower: lower tail must be at least twice the size of the body
            bool longLower = cs.lowerTailRange >= cs.bodyRange * 2;

            // smallUpper: upper tail must be very small (<= 25% of the body)
            bool smallUpper = cs.upperTailRange <= cs.bodyRange * 0.25m;

            // Step 4: Return true only if both conditions are met
            return longLower && smallUpper;
        }
    }
}


