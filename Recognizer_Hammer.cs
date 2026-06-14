using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    public class Recognizer_Hammer : Recognizer
    {
        public Recognizer_Hammer() : base("Hammer", 1) { }

        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            if (i < 0 || i >= lscs.Count) return false;

            var cs = lscs[i];

            // The hammer candlestick typically has a long lower shadow
            // Here, we check that the lower shadow is at least twice the size of the body
            bool longLower = cs.lowerTailRange >= cs.bodyRange * 2;

            // The upper shadow should be relatively small
            // We consider it small if it is less than 25% of the body size
            bool smallUpper = cs.upperTailRange <= cs.bodyRange * 0.25m;

            // Hammer condition is satisfied if both lower shadow is long and upper shadow is small
            return longLower && smallUpper;
        }
    }
}

