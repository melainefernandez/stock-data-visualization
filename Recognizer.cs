using System;
using System.Collections.Generic;

namespace Project_3
{
    /// <summary>
    /// Abstract base class for all candlestick pattern recognizers.
    /// Each derived recognizer (Doji, Hammer, Marubozu, etc.) must implement its own logic
    /// to detect patterns within a list of candlesticks.
    /// </summary>
    public abstract class Recognizer
    {
        /// <summary>
        /// Name of the candlestick pattern (e.g., "Doji", "Hammer").
        /// Used to label patterns in ComboBoxes and charts.
        /// </summary>
        public string patternName;

        /// <summary>
        /// Number of candlesticks required to define this pattern.
        /// Example: 1 for Doji, 2 for Engulfing, 3 for Morning Star.
        /// </summary>
        public int patternLength;

        /// <summary>
        /// Constructor for base Recognizer class.
        /// Initializes pattern name and required pattern length.
        /// </summary>
        /// <param name="pn">Name of the pattern</param>
        /// <param name="pl">Length of the pattern in candlesticks</param>
        public Recognizer(string pn, int pl)
        {
            patternName = pn;
            patternLength = pl;
        }

        /// <summary>
        /// Abstract method to recognize a pattern at a given index in a list of candlesticks.
        /// Each derived recognizer must override this method with its specific algorithm.
        /// </summary>
        /// <param name="lscs">List of smart candlesticks to scan</param>
        /// <param name="currentIndex">Index to check for the pattern</param>
        /// <returns>True if pattern is detected at the current index; otherwise false</returns>
        public abstract bool Recognize(List<aSmartCandlestick> lscs, int currentIndex);

        /*
            Notes on usage:

            1. This base class does NOT provide any recognition logic itself.
               It only defines the interface and common properties (patternName and patternLength).

            2. Derived classes like Recognizer_Doji or Recognizer_Hammer will provide
               their own implementation of Recognize() to detect the pattern according
               to candlestick rules.

            3. patternLength is used to know how many candlesticks the algorithm should consider.
               For example, a single-candle Doji has length 1, while a two-candle Engulfing pattern
               has length 2.

            4. Recognizers are designed to be reused with any list of candlesticks,
               including filtered or simulated lists, allowing the Form_Display to
               dynamically apply pattern detection to the currently visible chart data.
        */
    }
}
