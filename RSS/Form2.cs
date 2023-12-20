using ClamAV.Net.Exceptions;
using RSS.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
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

        private async void button1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("This Feature Will enabled soon.", "Quick Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //string directoryToMonitor = @"C:\Users\Test\Downloads";
            string selectedDirectory = ShowDirectorySelectionDialog();

            if (selectedDirectory != null)
            {
                using (var progressDialog = new ProgressDialog())
                {
                    progressDialog.Show("Scanning in progress...");

                    // Run the scanning task asynchronously
                    await Task.Run(async () =>
                    {
                        FileSystemWatcher watcher = new FileSystemWatcher(selectedDirectory);
                        await SpecificFileScanner.RunClamScanAsync(selectedDirectory);
                    });

                    progressDialog.Close();
                }

            }
        }
        static string ShowDirectorySelectionDialog()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select a directory:";
                dialog.ShowNewFolderButton = false;

                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    return dialog.SelectedPath;
                }
                else
                {
                    // User canceled the dialog
                    return null;
                }
            }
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

        private async void button2_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("This Feature Will enabled soon.", "Device Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            string[] specialDirectories = {
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads",
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos)
        };

            foreach (string directoryToMonitor in specialDirectories)
            {
                //var files = Directory.GetFiles(directoryToMonitor);
                using (var progressDialog = new ProgressDialog())
                {
                    progressDialog.Show("Device Scanning in progress...");

                    // Run the scanning task asynchronously
                    await Task.Run(async () =>
                    {
                        FileSystemWatcher watcher = new FileSystemWatcher(directoryToMonitor);
                        await SpecificFileScanner.RunClamScanAsync(directoryToMonitor);
                    });

                    progressDialog.Close();
                }
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private async void button5_Click(object sender, EventArgs e)
        {
            string selectedDirectory = ShowDirectorySelectionDialog();

            if (selectedDirectory != null)
            {
                string selectedFile = ShowFileSelectionDialog(selectedDirectory);

                if (selectedFile != null)
                {
                    List<string> results = new List<string>();
                    if (new FileInfo(selectedFile).Length < 26214400)
                    {
                        try
                        {
                            string scanWithCMD = await SpecificFileScanner.ScanWithCMDProcess(selectedFile);
                            if (scanWithCMD != "")
                                results.Add(scanWithCMD);
                            string scanwithServedr = await SpecificFileScanner.ScanWithCalmAvServer(selectedFile);
                            if (scanwithServedr != "")
                                results.Add(scanwithServedr);
                        }
                        catch (ClamAvException ex)
                        {
                            Console.WriteLine($"Error scanning file: {ex.Message}");
                        }
                        if (results.Count == 0)
                        {
                            MessageBox.Show($"The Selected File is Clean");
                        }
                        else
                        {
                            MessageBox.Show($"The Selected File is not Clean\n\n${JsonSerializer.Serialize(results)}");
                        }
                    }
                }
            }
            static string ShowFileSelectionDialog(string initialDirectory)
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Title = "Select a file";
                    dialog.Filter = "All files (*.*)|*.*";
                    dialog.InitialDirectory = initialDirectory;
                    dialog.Multiselect = false;

                    DialogResult result = dialog.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        return dialog.FileName;
                    }
                    else
                    {
                        // User canceled the dialog
                        return null;
                    }
                }
            }
        }
    }
}
