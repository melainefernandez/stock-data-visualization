using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Project_3
{
    /// <summary>
    /// Main form for displaying candlestick charts with pattern recognition.
    /// Responsibilities:
    /// - Load candlestick data from CSV
    /// - Filter by date range
    /// - Display charts (OHLC + Volume)
    /// - Simulate step-by-step candlestick evolution
    /// - Highlight recognized candlestick patterns dynamically
    /// </summary>
    public partial class Form_Display : Form
    {
        // Full list of candlesticks from CSV, includes all dates
        List<aSmartCandlestick> listOfCandlesticks;

        // Filtered list for current user-selected date range
        List<aSmartCandlestick> filteredlistCandlesticks;

        // List of candlesticks being displayed in simulation mode
        List<aSmartCandlestick> simulatedCandlesticks = new List<aSmartCandlestick>(256);

        // All pattern recognizers available for this form
        List<Recognizer> listOfRecognizers = new List<Recognizer>();

        // Ticker symbol extracted from the CSV filename, used for chart title
        string ticker;

        /// <summary>
        /// Default constructor — sets up the form UI only.
        /// </summary>
        public Form_Display()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Constructor that preloads data from CSV and applies date filter.
        /// Initializes recognizers and simulation controls.
        /// </summary>
        public Form_Display(string filePath, DateTime startDate, DateTime endDate)
        {
            InitializeComponent();

            // Initialize recognizers and populate ComboBox
            initializeRecognizers();
            initializeComboBox();

            // Load all candlestick data
            listOfCandlesticks = loadTicker(filePath);

            // Extract ticker symbol from file name
            ticker = Path.GetFileNameWithoutExtension(filePath);

            // Save file path for potential reload or export
            openFileDialog_LoadTicker.FileName = filePath;

            // Set initial date range
            dateTimePicker_start.Value = startDate;
            dateTimePicker_end.Value = endDate;

            // Apply filter and update chart
            refreshDisplay();

            // Bind scrollbar and textbox for simulation interval control
            textBox1.DataBindings.Add("Text", hScrollBar1, "Value", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        /// <summary>
        /// Event handler triggered when user confirms OpenFileDialog.
        /// Loads CSV, filters data, normalizes chart, and displays candlesticks.
        /// </summary>
        public void openFileDialog_LoadTicker_FileOk(object sender, CancelEventArgs e)
        {
            // Display selected file path for user feedback
            Text = openFileDialog_LoadTicker.FileName;

            // Parse CSV into a list of smart candlesticks
            listOfCandlesticks = readCandlestickFile(openFileDialog_LoadTicker.FileName);

            // Show how many records were loaded
            Text = "Read " + listOfCandlesticks.Count + " candlesticks";

            // Apply date filter based on pickers
            List<aSmartCandlestick> filteredList = filterCandlesticks(
                listOfCandlesticks, dateTimePicker_start.Value, dateTimePicker_end.Value);

            // Normalize chart scaling
            normalizeChart(filteredList);

            // Bind filtered data to chart
            displayStock(filteredList);

            // Refresh recognizers and ComboBox after loading new data
            initializeRecognizers();
            initializeComboBox();
        }

        /// <summary>
        /// Opens the file selection dialog and enables the refresh button.
        /// </summary>
        private void button_fileSelector_Click(object sender, EventArgs e)
        {
            openFileDialog_LoadTicker.ShowDialog();
            Refresh_button.Enabled = true;
        }

        /// <summary>
        /// Reads CSV file and converts each line into a smart candlestick.
        /// Skips header and handles file read errors gracefully.
        /// </summary>
        private List<aSmartCandlestick> readCandlestickFile(string tickerFile)
        {
            List<aSmartCandlestick> candlesticks = new List<aSmartCandlestick>();
            try
            {
                string text;
                using (StreamReader reader = new StreamReader(tickerFile))
                {
                    text = reader.ReadToEnd();
                }

                // Split file into lines, ignoring empty lines
                string[] lines = text.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

                // Skip header line
                for (int i = 1; i < lines.Length; i++)
                {
                    aSmartCandlestick c = new aSmartCandlestick(lines[i]);
                    candlesticks.Add(c);
                }
            }
            catch (IOException ex)
            {
                // Notify user if file cannot be read
                Text = "Error reading file: " + ex.Message;
            }

            return candlesticks;
        }

        /// <summary>
        /// Filters a list of candlesticks to include only those within start and end dates.
        /// Stops early if data is sorted chronologically.
        /// </summary>
        public List<aSmartCandlestick> filterCandlesticks(List<aSmartCandlestick> originalList, DateTime startDate, DateTime endDate)
        {
            List<aSmartCandlestick> filteredList = new List<aSmartCandlestick>();

            foreach (aSmartCandlestick candle in originalList)
            {
                // Include candle if within range
                if (candle.Date >= startDate && candle.Date <= endDate)
                    filteredList.Add(candle);

                // Stop early for performance if data is ordered
                if (candle.Date > endDate)
                    break;
            }

            return filteredList;
        }

        /// <summary>
        /// Binds a list of candlesticks to the chart.
        /// Updates both OHLC and Volume series.
        /// </summary>
        public void displayStock(List<aSmartCandlestick> candlesticks)
        {
            candlestickBindingSource.DataSource = candlesticks;

            chart1.Series["Series_OHLC"].XValueMember = "Date";
            chart1.Series["Series_OHLC"].YValueMembers = "High,Low,Open,Close";

            chart1.Series["Series_Volume"].XValueMember = "Date";
            chart1.Series["Series_Volume"].YValueMembers = "Volume";

            chart1.DataSource = candlestickBindingSource;
            chart1.DataBind();
        }

        /// <summary>
        /// Adds the next candlestick to the simulated chart during step-by-step simulation.
        /// Updates Y-axis scaling and refreshes chart display.
        /// </summary>
        private void displayNextCandlestick()
        {
            // Stop if simulation reached the end
            if (simulatedCandlesticks.Count >= filteredlistCandlesticks.Count)
                return;

            // Add next candlestick to simulation
            aSmartCandlestick next = filteredlistCandlesticks[simulatedCandlesticks.Count];
            simulatedCandlesticks.Add(next);

            // Normalize chart scaling for newly added candle
            normalizeChart(simulatedCandlesticks);
            chart1.DataBind();
        }

        /// <summary>
        /// Triggered when user clicks Refresh button.
        /// Reapplies date filter and redraws chart.
        /// </summary>
        private void Refresh_button_Click(object sender, EventArgs e)
        {
            refreshDisplay();
        }

        /// <summary>
        /// Filters the candlesticks by date, updates chart data source and title.
        /// Clears annotations and normalizes chart.
        /// </summary>
        public void refreshDisplay()
        {
            chart1.Annotations.Clear();

            // Filter by current date pickers
            filteredlistCandlesticks = filterCandlesticks(
                listOfCandlesticks, dateTimePicker_start.Value, dateTimePicker_end.Value);

            // Set chart data source
            chart1.DataSource = filteredlistCandlesticks;

            // Adjust Y-axis for better visualization
            normalizeChart(filteredlistCandlesticks);

            // Update chart titles
            chart1.Titles.Clear();
            chart1.Titles.Add(ticker);
            chart1.Titles.Add(dateTimePicker_start.Value.Date + " -- " + dateTimePicker_end.Value.Date);

            // Refresh form display
            this.Show();
        }

        /// <summary>
        /// Normalizes the Y-axis to fit the candlesticks with a 5% margin.
        /// Prevents candles from being cramped at the top or bottom.
        /// </summary>
        public void normalizeChart(List<aSmartCandlestick> listOfCandlesticks)
        {
            if (listOfCandlesticks == null || listOfCandlesticks.Count == 0)
                return;

            decimal minVal = listOfCandlesticks.Min(c => c.Low);
            decimal maxVal = listOfCandlesticks.Max(c => c.High);

            decimal range = (maxVal - minVal) * 0.05m;
            decimal minY = minVal - range;
            decimal maxY = maxVal + range;

            chart1.ChartAreas["ChartArea_OHLC"].AxisY.Minimum = Math.Floor((double)minY);
            chart1.ChartAreas["ChartArea_OHLC"].AxisY.Maximum = Math.Ceiling((double)maxY);
        }

        /// <summary>
        /// Loads CSV and ensures chronological order (oldest first).
        /// Reverses list if CSV is in reverse order.
        /// </summary>
        public List<aSmartCandlestick> loadTicker(string filename)
        {
            List<aSmartCandlestick> listOfCandlesticks = readCandlestickFile(filename);

            if (listOfCandlesticks.Count >= 2 && listOfCandlesticks[0].Date > listOfCandlesticks[1].Date)
            {
                listOfCandlesticks.Reverse();
            }

            return listOfCandlesticks;
        }

        /// <summary>
        /// Updates scrollbar value when user types in textbox.
        /// Ensures value stays within allowed range.
        /// </summary>
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int value))
            {
                value = Math.Max(hScrollBar1.Minimum, Math.Min(value, hScrollBar1.Maximum));
                hScrollBar1.Value = value;
            }
        }

        /// <summary>
        /// Starts step-by-step simulation.
        /// Disables ComboBox, clears simulation list, and starts timer.
        /// </summary>
        private void button_Simulate_Click(object sender, EventArgs e)
        {
            chart1.Annotations.Clear();
            comboBox1.Enabled = false;
            simulatedCandlesticks.Clear();
            chart1.DataSource = simulatedCandlesticks;
            timer_Simulate.Start();
        }

        /// <summary>
        /// Updates timer interval for simulation based on scrollbar value.
        /// </summary>
        private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            timer_Simulate.Interval = hScrollBar1.Value;
        }

        /// <summary>
        /// Timer tick handler for simulation.
        /// Adds next candlestick and continues timer until simulation ends.
        /// Re-enables ComboBox when finished.
        /// </summary>
        private void timer_Simulate_Tick(object sender, EventArgs e)
        {
            timer_Simulate.Stop();
            displayNextCandlestick();

            if (simulatedCandlesticks.Count < filteredlistCandlesticks.Count)
                timer_Simulate.Start();
            else
                comboBox1.Enabled = true;
        }

        /// <summary>
        /// Initializes all recognizers (Doji, Marubozu, Hammer, etc.) and adds them to the list.
        /// </summary>
        public void initializeRecognizers()
        {
            listOfRecognizers.Clear();

            // Add all pattern recognizers
            listOfRecognizers.Add(new Recognizer_Doji());
            listOfRecognizers.Add(new Recognizer_DragonflyDoji());
            listOfRecognizers.Add(new Recognizer_GravestoneDoji());

            listOfRecognizers.Add(new Recognizer_Marubozu());
            listOfRecognizers.Add(new Recognizer_BullishMarubozu());
            listOfRecognizers.Add(new Recognizer_BearishMarubozu());

            listOfRecognizers.Add(new Recognizer_Hammer());
            listOfRecognizers.Add(new Recognizer_BullishHammer());
            listOfRecognizers.Add(new Recognizer_BearishHammer());

            listOfRecognizers.Add(new Recognizer_InvertedHammer());
            listOfRecognizers.Add(new Recognizer_BullishInvertedHammer());
            listOfRecognizers.Add(new Recognizer_BearishInvertedHammer());

            listOfRecognizers.Add(new Recognizer_Engulfing());
            listOfRecognizers.Add(new Recognizer_BullishEngulfing());
            listOfRecognizers.Add(new Recognizer_BearishEngulfing());

            listOfRecognizers.Add(new Recognizer_Harami());
            listOfRecognizers.Add(new Recognizer_BullishHarami());
            listOfRecognizers.Add(new Recognizer_BearishHarami());
        }

        /// <summary>
        /// Populates the ComboBox with pattern names from recognizers.
        /// Selects first item by default.
        /// </summary>
        public void initializeComboBox()
        {
            comboBox1.Items.Clear();
            foreach (Recognizer recognizer in listOfRecognizers)
            {
                comboBox1.Items.Add(recognizer.patternName);
            }

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        /// <summary>
        /// Triggered when user selects a pattern in the ComboBox.
        /// Scans filtered candlesticks and adds annotations for recognized patterns.
        /// </summary>
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || filteredlistCandlesticks == null)
                return;

            chart1.Annotations.Clear();
            string selectedPattern = comboBox1.SelectedItem.ToString();

            // Find the recognizer that matches the selected pattern
            Recognizer selected = listOfRecognizers.FirstOrDefault(r => r.patternName == selectedPattern);
            if (selected == null)
                return;

            // Scan filtered candlesticks and annotate recognized patterns
            for (int i = 0; i < filteredlistCandlesticks.Count; i++)
            {
                if (selected.Recognize(filteredlistCandlesticks, i))
                {
                    AddPatternAnnotation_TopDown(i);
                }
            }
        }

        /// <summary>
        /// Adds a "top-down" arrow annotation for a recognized pattern at a specific index.
        /// </summary>
        private void AddPatternAnnotation_TopDown(int index)
        {
            var ann = new TextAnnotation
            {
                Text = "↓",
                ForeColor = Color.Red,
                Font = new Font("Arial", 14, FontStyle.Bold),
                AnchorDataPoint = chart1.Series["Series_OHLC"].Points[index],
                Alignment = ContentAlignment.TopCenter,
                AnchorOffsetY = -20 // Moves arrow above candle
            };

            chart1.Annotations.Add(ann);
        }

        // Placeholder event handlers for UI elements that are not yet implemented
        public void chart2_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void Form_Display_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void hScrollBar1_SizeChanged(object sender, EventArgs e) { }
        private void dateTimePicker2_ValueChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void candlestickBindingSource_CurrentChanged(object sender, EventArgs e) { }
    }
}
