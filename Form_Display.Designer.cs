namespace Project_3
{
    partial class Form_Display
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.button_fileSelector = new System.Windows.Forms.Button();
            this.openFileDialog_LoadTicker = new System.Windows.Forms.OpenFileDialog();
            this.Refresh_button = new System.Windows.Forms.Button();
            this.button_Simulate = new System.Windows.Forms.Button();
            this.hScrollBar1 = new System.Windows.Forms.HScrollBar();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dateTimePicker_end = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_start = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.candlestickBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timer_Simulate = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.candlestickBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // chart1
            // 
            this.chart1.BackColor = System.Drawing.Color.MistyRose;
            this.chart1.BorderlineColor = System.Drawing.Color.LightPink;
            chartArea5.Name = "ChartArea_OHLC";
            chartArea6.AlignWithChartArea = "ChartArea_OHLC";
            chartArea6.Name = "ChartArea_Volume";
            this.chart1.ChartAreas.Add(chartArea5);
            this.chart1.ChartAreas.Add(chartArea6);
            legend3.Name = "Legend1";
            this.chart1.Legends.Add(legend3);
            this.chart1.Location = new System.Drawing.Point(-5, 1);
            this.chart1.Name = "chart1";
            series5.ChartArea = "ChartArea_OHLC";
            series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series5.CustomProperties = "PriceDownColor=Red, PriceUpColor=0\\, 192\\, 0";
            series5.IsXValueIndexed = true;
            series5.Legend = "Legend1";
            series5.Name = "Series_OHLC";
            series5.XValueMember = "Date ";
            series5.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series5.YValueMembers = "High, Low, Open, Close";
            series5.YValuesPerPoint = 4;
            series6.ChartArea = "ChartArea_Volume";
            series6.IsXValueIndexed = true;
            series6.Legend = "Legend1";
            series6.Name = "Series_Volume";
            series6.XValueMember = "Date ";
            series6.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series6.YValueMembers = "Volume";
            series6.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.UInt64;
            this.chart1.Series.Add(series5);
            this.chart1.Series.Add(series6);
            this.chart1.Size = new System.Drawing.Size(1707, 577);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            // 
            // button_fileSelector
            // 
            this.button_fileSelector.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.button_fileSelector.Location = new System.Drawing.Point(31, 632);
            this.button_fileSelector.Name = "button_fileSelector";
            this.button_fileSelector.Size = new System.Drawing.Size(131, 52);
            this.button_fileSelector.TabIndex = 1;
            this.button_fileSelector.Text = "Please Select Ticker ";
            this.button_fileSelector.UseVisualStyleBackColor = false;
            this.button_fileSelector.Click += new System.EventHandler(this.button_fileSelector_Click);
            // 
            // openFileDialog_LoadTicker
            // 
            this.openFileDialog_LoadTicker.DefaultExt = "CSV";
            this.openFileDialog_LoadTicker.FileName = "ABBB.Day.CSV";
            this.openFileDialog_LoadTicker.Filter = "All|*.csv|Month|*-Month.csv|Week|*-Week.csv|Day|*-Day.csv";
            this.openFileDialog_LoadTicker.FilterIndex = 4;
            this.openFileDialog_LoadTicker.InitialDirectory = "C:\\Users\\Melaine\\Desktop\\C#\\Data";
            this.openFileDialog_LoadTicker.Multiselect = true;
            this.openFileDialog_LoadTicker.ReadOnlyChecked = true;
            this.openFileDialog_LoadTicker.ShowReadOnly = true;
            this.openFileDialog_LoadTicker.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog_LoadTicker_FileOk);
            // 
            // Refresh_button
            // 
            this.Refresh_button.AllowDrop = true;
            this.Refresh_button.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.Refresh_button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Refresh_button.Location = new System.Drawing.Point(794, 635);
            this.Refresh_button.Name = "Refresh_button";
            this.Refresh_button.Size = new System.Drawing.Size(98, 35);
            this.Refresh_button.TabIndex = 7;
            this.Refresh_button.Text = "Refresh";
            this.Refresh_button.UseVisualStyleBackColor = false;
            this.Refresh_button.Click += new System.EventHandler(this.Refresh_button_Click);
            // 
            // button_Simulate
            // 
            this.button_Simulate.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.button_Simulate.Location = new System.Drawing.Point(40, 595);
            this.button_Simulate.Name = "button_Simulate";
            this.button_Simulate.Size = new System.Drawing.Size(113, 33);
            this.button_Simulate.TabIndex = 9;
            this.button_Simulate.Text = "Simulate";
            this.button_Simulate.UseVisualStyleBackColor = false;
            this.button_Simulate.Click += new System.EventHandler(this.button_Simulate_Click);
            // 
            // hScrollBar1
            // 
            this.hScrollBar1.Location = new System.Drawing.Point(54, 693);
            this.hScrollBar1.Maximum = 2000;
            this.hScrollBar1.Minimum = 100;
            this.hScrollBar1.Name = "hScrollBar1";
            this.hScrollBar1.Size = new System.Drawing.Size(80, 21);
            this.hScrollBar1.SmallChange = 10;
            this.hScrollBar1.TabIndex = 9;
            this.hScrollBar1.Value = 1000;
            this.hScrollBar1.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hScrollBar1_Scroll);
            this.hScrollBar1.SizeChanged += new System.EventHandler(this.hScrollBar1_SizeChanged);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(170, 693);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 10;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // dateTimePicker_end
            // 
            this.dateTimePicker_end.Location = new System.Drawing.Point(588, 642);
            this.dateTimePicker_end.Name = "dateTimePicker_end";
            this.dateTimePicker_end.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker_end.TabIndex = 11;
            this.dateTimePicker_end.Value = new System.DateTime(2025, 10, 1, 0, 0, 0, 0);
            // 
            // dateTimePicker_start
            // 
            this.dateTimePicker_start.AllowDrop = true;
            this.dateTimePicker_start.Location = new System.Drawing.Point(292, 642);
            this.dateTimePicker_start.Name = "dateTimePicker_start";
            this.dateTimePicker_start.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker_start.TabIndex = 12;
            this.dateTimePicker_start.Value = new System.DateTime(2025, 4, 25, 0, 0, 0, 0);
            this.dateTimePicker_start.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
            // 
            // label1
            // 
            this.label1.AllowDrop = true;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(209, 644);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 15);
            this.label1.TabIndex = 13;
            this.label1.Text = "Start Date";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AllowDrop = true;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(507, 644);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 15);
            this.label2.TabIndex = 14;
            this.label2.Text = "End Date";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(557, 696);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 16;
            this.textBox2.Text = "Patterns ";
            // 
            // comboBox1
            // 
            this.comboBox1.BackColor = System.Drawing.SystemColors.Control;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(663, 692);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(229, 24);
            this.comboBox1.TabIndex = 17;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // candlestickBindingSource
            // 
            this.candlestickBindingSource.CurrentChanged += new System.EventHandler(this.candlestickBindingSource_CurrentChanged);
            // 
            // timer_Simulate
            // 
            this.timer_Simulate.Interval = 1000;
            this.timer_Simulate.Tick += new System.EventHandler(this.timer_Simulate_Tick);
            // 
            // Form_Display
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1700, 724);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateTimePicker_start);
            this.Controls.Add(this.dateTimePicker_end);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.hScrollBar1);
            this.Controls.Add(this.button_Simulate);
            this.Controls.Add(this.Refresh_button);
            this.Controls.Add(this.button_fileSelector);
            this.Controls.Add(this.chart1);
            this.Name = "Form_Display";
            this.Text = "Form_Display ";
            this.Load += new System.EventHandler(this.Form_Display_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.candlestickBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button button_fileSelector;
        private System.Windows.Forms.OpenFileDialog openFileDialog_LoadTicker;
        private System.Windows.Forms.Button Refresh_button;
        private System.Windows.Forms.Button button_Simulate;
        private System.Windows.Forms.HScrollBar hScrollBar1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DateTimePicker dateTimePicker_end;
        private System.Windows.Forms.DateTimePicker dateTimePicker_start;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.BindingSource candlestickBindingSource;
        private System.Windows.Forms.Timer timer_Simulate;
    }
}

