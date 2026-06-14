using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Project_3
{
    public class Recognizer_Marubozu : Recognizer
    {
        public Recognizer_Marubozu() : base("Marubozu", 1) { }

        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Ensure the index is within bounds
            if (i < 0 || i >= lscs.Count) return false;

            var cs = lscs[i];

            // Avoid division by zero (candlestick with no range)
            if (cs.range == 0) return false;

            // A Marubozu candlestick has almost no shadows,
            // meaning the body occupies at least 90% of the total range
            return cs.bodyRange >= cs.range * 0.90m;
        }
    }
}
