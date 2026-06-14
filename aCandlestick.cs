using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Class that represents a single candlestick in a stock chart
    /// Contains date, open, high, low, close, and volume
    /// </summary>
    public class aCandlestick
    {
        // Properties for each value in the candlestick

        // Date of the candlestick
        public DateTime Date { get; set; }

        // Opening price
        public decimal Open { get; set; }

        // Highest price during the period
        public decimal High { get; set; }

        // Lowest price during the period
        public decimal Low { get; set; }

        // Closing price
        public decimal Close { get; set; }

        // Trading volume
        public ulong Volume { get; set; }

        // Delimiters used to split the line of text from CSV or similar
        private static char[] delimiters = { ',', ';', '"' };

        /// <summary>
        /// Default constructor (empty)
        /// </summary>
        public aCandlestick() { } // Not used publicly, can be used internally

        /// <summary>
        /// Constructor with parameters for all fields
        /// </summary>
        public aCandlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
        {

            // Set the Date property
            this.Date = date;

            // Set the Open price
            this.Open = open;

            // Set the High price
            this.High = high;

            // Set the Low price
            this.Low = low;

            // Set the Close price
            this.Close = close;

            // Set the Volume
            this.Volume = volume;
        }

        /// <summary>
        /// Constructor that parses a line from a CSV or text file
        /// The line contains all candlestick values separated by delimiters
        /// </summary>
        /// <param name="Line">A single line of text containing candlestick data</param>
        public aCandlestick(string Line)
        {
            // Use invariant culture to avoid issues with number formats
            CultureInfo provider = CultureInfo.InvariantCulture;

            // Split the line into separate strings using commas, semicolons, or quotes
            string[] strings = Line.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            // Extract the date from the third element (index 2)
            string dateString = strings[2];

            // Parse the date string into a DateTime object using the format yyyy-MM-dd
            Date = DateTime.ParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);

            // Parse the Open, High, Low, Close prices as decimal values
            Open = Convert.ToDecimal(strings[3]);
            High = Convert.ToDecimal(strings[4]);
            Low = Convert.ToDecimal(strings[5]);
            Close = Convert.ToDecimal(strings[6]);

            // Parse the trading volume as an unsigned long
            Volume = Convert.ToUInt64(strings[7]);
        }

        //This part is added for project 3 -> copy constructor
        /// <summary>   
        public aCandlestick(aCandlestick cs)
        {
            Date = cs.Date;
            Open = cs.Open;
            High = cs.High;
            Low = cs.Low;
            Close = cs.Close;
            Volume = cs.Volume;


        }
    }
}
