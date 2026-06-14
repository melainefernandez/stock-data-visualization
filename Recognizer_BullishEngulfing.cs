using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Project_3
{
    /// <summary>
    /// Recognizer for the Bullish Engulfing candlestick pattern.
    /// A Bullish Engulfing occurs when:
    /// 1. A bearish candle is immediately followed by a larger bullish candle.
    /// 2. The bullish candle "engulfs" the previous bearish candle's body completely.
    /// This pattern often signals a potential reversal from a downtrend to an uptrend.
    /// </summary>
    public class Recognizer_BullishEngulfing : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Engulfing patterns require 2 candles, so length is 2.
        /// </summary>
        public Recognizer_BullishEngulfing() : base("Bullish Engulfing", 2) { }

        /// <summary>
        /// Checks whether the Bullish Engulfing pattern occurs at the specified index in the list.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Current index to check for the pattern</param>
        /// <returns>True if the Bullish Engulfing is detected at this index, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure there is a previous candle (pattern needs 2 candles)
            if (i <= 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference previous candle (c1) and current candle (c2)
            var c1 = lscs[i - 1]; // first candle in the pattern (bearish)
            var c2 = lscs[i];     // second candle in the pattern (bullish)

            // Step 2: First candle must be bearish, second must be bullish
            if (!c1.isBearish || !c2.isBullish)
                return false;

            // Step 3: Check for "engulfing" — c2 fully contains the body of c1
            bool engulf = (c2.topOfBody >= c1.topOfBody) &&
                          (c2.bottomOfBody <= c1.bottomOfBody);

            // Step 4: Return true if both conditions are met
            return engulf;
        }
    }
}

