using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Project_3
{
    /// <summary>
    /// Recognizer for the Bullish Harami candlestick pattern.
    /// A Bullish Harami occurs when:
    /// 1. A bearish candle is immediately followed by a smaller bullish candle.
    /// 2. The bullish candle's body is completely "inside" the previous bearish candle's body.
    /// This pattern often signals a potential reversal from a downtrend to an uptrend.
    /// </summary>
    public class Recognizer_BullishHarami : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Harami patterns require 2 candles, so length is 2.
        /// </summary>
        public Recognizer_BullishHarami() : base("Bullish Harami", 2) { }

        /// <summary>
        /// Checks whether the Bullish Harami pattern occurs at the specified index in the list.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Current index to check for the pattern</param>
        /// <returns>True if the Bullish Harami is detected at this index, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure there is a previous candle (pattern needs 2 candles)
            if (i <= 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference previous candle (c1) and current candle (c2)
            var c1 = lscs[i - 1]; // first candle (bearish)
            var c2 = lscs[i];     // second candle (bullish)

            // Step 2: First candle must be bearish, second must be bullish
            if (!c1.isBearish || !c2.isBullish)
                return false;

            // Step 3: Check if the bullish candle is inside the body of the previous bearish candle
            bool inside = (c2.topOfBody <= c1.topOfBody) &&
                          (c2.bottomOfBody >= c1.bottomOfBody);

            // Step 4: Return true only if the inside condition is satisfied
            return inside;
        }
    }
}

