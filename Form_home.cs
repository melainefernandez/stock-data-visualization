using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_3
{
    public partial class Form_home : Form
    {
        public Form_home()
        {
            InitializeComponent();
        }

        // This function runs when the "Load Ticker" button is clicked.
        // It opens a file dialog window so the user can choose one or more ticker files.
        private void button_loadTicker_Click(object sender, EventArgs e)
        {
            openFileDialog_LoadTicker.ShowDialog();
        }
        /// <summary>
        /// This function runs after the user selects a file and clicks "OK" in the open file dialog.
        /// It goes through each selected file path, then creates a new Form_display window
        /// for each file, using the start and end dates chosen by the user.
        /// </summary>
        private void openFileDialog_LoadTicker_FileOk_1(object sender, CancelEventArgs e)
        {
            foreach (String path in openFileDialog_LoadTicker.FileNames)
                new Form_Display(path, dateTimePicker_start.Value, dateTimePicker_end.Value);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form_home_Load(object sender, EventArgs e)
        {

        }

        private void dateTimePicker_end_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
