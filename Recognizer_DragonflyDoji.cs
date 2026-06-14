using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Recognizer for the Dragonfly Doji candlestick pattern.
    /// A Dragonfly Doji occurs when:
    /// 1. The candle's body is extremely small (Doji condition).
    /// 2. The upper tail is very small or nonexistent (<= 10% of total range).
    /// 3. The lower tail is long (>= 50% of total range).
    /// This pattern often signals a potential bullish reversal at the bottom of a downtrend.
    /// </summary>
    public class Recognizer_DragonflyDoji : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Dragonfly Doji is a single-candle pattern, so length is 1.
        /// </summary>
        public Recognizer_DragonflyDoji() : base("Dragonfly Doji", 1) { }

        /// <summary>
        /// Checks whether the Dragonfly Doji pattern occurs at the specified index.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Index of the candle to check</param>
        /// <returns>True if a Dragonfly Doji is detected, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure the index is within valid range
            if (i < 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference the current candle
            var cs = lscs[i];

            // Step 2: Avoid division by zero for abnormal candles
            if (cs.range == 0)
                return false;

            // Step 3: Body must be very small (Doji condition)
            bool smallBody = cs.bodyRange <= cs.range * 0.05m;

            // Step 4: Upper tail should be very small or absent
            bool tinyUpperTail = cs.upperTailRange <= cs.range * 0.10m;

            // Step 5: Lower tail should be long
            bool longLowerTail = cs.lowerTailRange >= cs.range * 0.50m;

            // Step 6: Return true only if all conditions are satisfied
            return smallBody && tinyUpperTail && longLowerTail;
        }
    }
}