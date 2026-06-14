using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Recognizer for a generic Engulfing candlestick pattern.
    /// An Engulfing pattern occurs over two candles when:
    /// 1. The second candle's body completely wraps or "engulfs" the first candle's body.
    /// 2. This pattern may indicate a potential reversal depending on bullish or bearish context.
    /// </summary>
    public class Recognizer_Engulfing : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Engulfing patterns involve two candles, so length is 2.
        /// </summary>
        public Recognizer_Engulfing() : base("Engulfing", 2) { }

        /// <summary>
        /// Checks whether the generic Engulfing pattern occurs at the specified index.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Index of the second candle to check</param>
        /// <returns>True if the Engulfing pattern is detected, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure the index is within valid range
            // Need at least one previous candle to compare
            if (i <= 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference the two consecutive candles
            var c1 = lscs[i - 1];
            var c2 = lscs[i];

            // Step 2: Check if second candle's body fully engulfs the first candle's body
            bool engulf = (c2.topOfBody >= c1.topOfBody) &&
                          (c2.bottomOfBody <= c1.bottomOfBody);

            // Step 3: Return true if engulfing occurs
            return engulf;
        }
    }
}

