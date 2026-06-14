using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Recognizer for the Bearish Engulfing candlestick pattern.
    /// A Bearish Engulfing occurs when:
    /// 1. A bullish candle is immediately followed by a bearish candle.
    /// 2. The bearish candle "engulfs" the previous bullish candle's body completely.
    /// </summary>
    public class Recognizer_BearishEngulfing : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Engulfing patterns require 2 candles, so length is 2.
        /// </summary>
        public Recognizer_BearishEngulfing() : base("Bearish Engulfing", 2) { }

        /// <summary>
        /// Checks whether the Bearish Engulfing pattern occurs at index i in the list.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to check</param>
        /// <param name="i">Current index to check</param>
        /// <returns>True if the pattern is recognized at this index, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Ensure there is a previous candle (pattern needs 2 candles)
            if (i <= 0 || i >= lscs.Count)
                return false;

            // Reference previous candle (c1) and current candle (c2)
            var c1 = lscs[i - 1]; // first candle in the pattern
            var c2 = lscs[i];     // second candle in the pattern

            // Step 1: c1 must be bullish, c2 must be bearish
            if (!c1.isBullish || !c2.isBearish)
                return false;

            // Step 2: check for "engulfing" — c2 fully contains the body of c1
            bool engulf = (c2.topOfBody >= c1.topOfBody) &&
                          (c2.bottomOfBody <= c1.bottomOfBody);

            // Return true if both conditions are met
            return engulf;
        }
    }
}