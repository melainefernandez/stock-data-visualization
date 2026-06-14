using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Recognizer for the Bearish Harami candlestick pattern.
    /// A Bearish Harami occurs when:
    /// 1. A bullish candle is immediately followed by a smaller bearish candle.
    /// 2. The bearish candle's body is completely "inside" the previous bullish candle's body.
    /// This pattern often signals a potential reversal from an uptrend to a downtrend.
    /// </summary>
    public class Recognizer_BearishHarami : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and length.
        /// Harami patterns are two-candle patterns, so length is 2.
        /// </summary>
        public Recognizer_BearishHarami() : base("Bearish Harami", 2) { }

        /// <summary>
        /// Checks whether the Bearish Harami pattern occurs at the specified index.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Current index to check for pattern</param>
        /// <returns>True if the Bearish Harami pattern is detected at this index, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure there is a previous candle (pattern requires 2 candles)
            if (i <= 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference the two candles forming the pattern
            var c1 = lscs[i - 1]; // first candle (bullish)
            var c2 = lscs[i];     // second candle (bearish)

            // Step 2: First candle must be bullish, second must be bearish
            if (!c1.isBullish || !c2.isBearish)
                return false;

            // Step 3: Check if the second candle is fully inside the body of the first
            bool inside = (c2.topOfBody <= c1.topOfBody) &&
                          (c2.bottomOfBody >= c1.bottomOfBody);

            // Step 4: Return true only if the inside condition is met
            return inside;
        }
    }
}