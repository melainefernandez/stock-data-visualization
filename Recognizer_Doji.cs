using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Project_3
{
    /// <summary>
    /// Recognizer for the Doji candlestick pattern.
    /// A Doji occurs when:
    /// 1. The candle’s body is extremely small compared to its total range.
    /// 2. It often signals market indecision, as the open and close prices are nearly identical.
    /// </summary>
    public class Recognizer_Doji : Recognizer
    {
        /// <summary>
        /// Constructor — sets pattern name and pattern length.
        /// Doji is a single-candle pattern, so length is 1.
        /// </summary>
        public Recognizer_Doji() : base("Doji", 1) { }

        /// <summary>
        /// Checks whether the Doji pattern occurs at the specified index.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="i">Index of the candle to check</param>
        /// <returns>True if a Doji is detected, otherwise false</returns>
        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Step 0: Ensure the index is within valid range
            if (i < 0 || i >= lscs.Count)
                return false;

            // Step 1: Reference the current candle
            var cs = lscs[i];

            // Step 2: Avoid division by zero in extremely rare cases
            if (cs.range == 0)
                return false;

            // Step 3: A Doji has a very small body relative to its total range (<= 5%)
            return cs.bodyRange <= cs.range * 0.05m;
        }
    }
}
