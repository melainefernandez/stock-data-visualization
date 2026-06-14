using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    public class Recognizer_Harami : Recognizer
    {
        public Recognizer_Harami() : base("Harami", 2) { }

        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Ensure there is a previous candle to compare
            if (i <= 0 || i >= lscs.Count) return false;

            var c1 = lscs[i - 1]; // previous candle
            var c2 = lscs[i];     // current candle

            // A Harami occurs when the body of the current candle is completely inside the body of the previous candle
            bool inside =
                (c2.topOfBody <= c1.topOfBody) &&   // current candle top is below previous candle top
                (c2.bottomOfBody >= c1.bottomOfBody); // current candle bottom is above previous candle bottom

            return inside;
        }
    }
}


