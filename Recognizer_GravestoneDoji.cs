using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Project_3
{
    /// <summary>
    /// Recognizer for the Gravestone Doji candlestick pattern.
    /// A Gravestone Doji occurs when:
    /// 1. The candle's body is extremely small (Doji condition).
    /// 2. The lower tail is very small or absent (<= 10% of total range).
    /// 3. The upper tail is long (>= 50% of total range).
    /// This pattern often signals a potential bearish reversal at the top of an uptrend.
    /// </summary>
    public class Recognizer_GravestoneDoji : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Gravestone Doji is a single-candle pattern, so length is 1.
        /// </summary>
        public Recognizer_GravestoneDoji() : base("Gravestone Doji", 1) { }

        /// <summary>
        /// Checks whether the Gravestone Doji pattern occurs at the specified index.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Index of the candle to check</param>
        /// <returns>True if a Gravestone Doji is detected, otherwise false</returns>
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

            // Step 4: Lower tail should be very small or absent
            bool tinyLowerTail = cs.lowerTailRange <= cs.range * 0.10m;

            // Step 5: Upper tail should be long
            bool longUpperTail = cs.upperTailRange >= cs.range * 0.50m;

            // Step 6: Return true only if all conditions are satisfied
            return smallBody && tinyLowerTail && longUpperTail;
        }
    }
}
