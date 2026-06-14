using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Project_3
{
    public class Recognizer_InvertedHammer : Recognizer
    {
        public Recognizer_InvertedHammer() : base("Inverted Hammer", 1) { }

        public override bool Recognize(List<aSmartCandlestick> lscs, int i)
        {
            // Ensure the index is within bounds
            if (i < 0 || i >= lscs.Count) return false;

            var cs = lscs[i];

            // Inverted Hammer characteristics:
            // - Upper shadow at least twice the size of the body
            bool longUpper = cs.upperTailRange >= cs.bodyRange * 2;

            // - Lower shadow relatively small (less than 25% of the body)
            bool smallLower = cs.lowerTailRange <= cs.bodyRange * 0.25m;

            // Pattern is recognized if both conditions are met
            return longUpper && smallLower;
        }
    }
}

