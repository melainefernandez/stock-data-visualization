using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    // Smart candlestick class that extends the basic aCandlestick class
    // Adds extra properties to facilitate pattern recognition and analysis
    public class aSmartCandlestick : aCandlestick
    {
        // Indicates the type of candlestick based on price movement
        public Boolean isBullish;   // Close > Open
        public Boolean isBearish;   // Close < Open
        public Boolean isNeutral;   // Close == Open

        // Candlestick dimensions
        public Decimal range;           // High - Low
        public Decimal bodyRange;       // Abs(Close - Open)
        public Decimal upperTailRange;  // High - topOfBody
        public Decimal lowerTailRange;  // bottomOfBody - Low
        public Decimal topOfBody;       // max(Open, Close)
        public Decimal bottomOfBody;    // min(Open, Close)

        // Default constructor
        public aSmartCandlestick() : base()
        {
            computeProperties(); // Compute extra properties immediately
        }

        // Constructor with parameters (date, OHLC, volume)
        public aSmartCandlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
            : base(date, open, high, low, close, volume)
        {
            computeProperties();
        }

        // Constructor from a CSV line or string representation
        public aSmartCandlestick(string line) : base(line)
        {
            computeProperties();
        }

        // Constructor from a base candlestick
        public aSmartCandlestick(aCandlestick cs) : base(cs)
        {
            computeProperties();
        }

        // Copy constructor from another smart candlestick
        public aSmartCandlestick(aSmartCandlestick scs) : base(scs)
        {
            // Copy all properties from the source smart candlestick
            isBullish = scs.isBullish;
            isBearish = scs.isBearish;
            isNeutral = scs.isNeutral;

            range = scs.range;
            bodyRange = scs.bodyRange;
            upperTailRange = scs.upperTailRange;
            lowerTailRange = scs.lowerTailRange;
            topOfBody = scs.topOfBody;
            bottomOfBody = scs.bottomOfBody;
        }

        // Compute extra properties based on candlestick values
        public void computeProperties()
        {
            isBullish = Close > Open;
            isBearish = Close < Open;
            isNeutral = Close == Open;

            topOfBody = Math.Max(Open, Close);
            bottomOfBody = Math.Min(Open, Close);
            range = High - Low;
            bodyRange = Math.Abs(Close - Open);
            upperTailRange = High - topOfBody;
            lowerTailRange = bottomOfBody - Low;
        }
    }
}

// Notes:
// - This class allows conversion from basic candlesticks to "smart" candlesticks.
// - Extra properties are used for pattern recognition (e.g., Doji detection).
// - Supports default, parameterized, copy, and base-class constructors.
// - computeProperties() calculates ranges and bullish/bearish status for each candlestick.
