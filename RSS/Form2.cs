using RSS.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RSS
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("This Feature Will enabled soon.", "Quick Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            string directoryToMonitor = @"C:\Users\ASUS\Downloads";

            FileSystemWatcher watcher = new FileSystemWatcher(directoryToMonitor);
            SpecificFileScanner.RunClamScanAsync(directoryToMonitor);
            watcher.Dispose();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();  
            form4.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Navigate to ResultForm
             Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Will enabled soon.", "Device Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }
    }
}
