using ClamAV.Net.Exceptions;
using nClam.Net;
using RSS.Helpers;
using RSS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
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
            using (var directorySelectionDialog = new CustomDirectorySelectionDialog())
            {
                if (directorySelectionDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedDrive = directorySelectionDialog.SelectedPath;
                    List<ScanResult> scanResults = new List<ScanResult>();
                    using (var progressDialog = new ProgressDialog())
                    {
                        progressDialog.Show("Scanning in progress...");
                        await Task.Run(async () =>
                        {
                            FileSystemWatcher watcher = new FileSystemWatcher(selectedDrive);
                            scanResults.AddRange(await SpecificFileScanner.RunClamScanAsync(selectedDrive));
                            //await SpecificFileScanner.RunClamScanAsync(selectedDrive);
                            await Task.Delay(4500);
                        });
                        if (scanResults.Count == 0)
                        {
                            MessageBox.Show($"The Selected Drive is Clean");
                        }
                        else
                        {
                            progressDialog.Close();
                            using (var resultForm = new Form5(scanResults))
                            {
                                resultForm.ShowDialog();
                            }
                            //MessageBox.Show($"The Selected Drive is not Clean\n\n${JsonSerializer.Serialize(results)}");
                        }

                    }
                }
            }
            //string selectedDirectory = ShowDirectorySelectionDialog();
            //if (selectedDirectory != null)
            //{

            //    using (var progressDialog = new ProgressDialog())
            //    {
            //        progressDialog.Show("Scanning in progress...");

            //        // Run the scanning task asynchronously
            //        await Task.Run(async () =>
            //        {
            //            FileSystemWatcher watcher = new FileSystemWatcher(selectedDirectory);
            //            await SpecificFileScanner.RunClamScanAsync(selectedDirectory);
            //            await Task.Delay(2500);
            //        });

            //        progressDialog.Close();
            //    }
            //}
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
            //Device Scan 
            //MessageBox.Show("This Feature Will enabled soon.", "Device Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            List<string> specialDirectories = new List<string>{
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads",
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
            };
            foreach (var drive in DriveInfo.GetDrives())
            {
                if (drive.DriveType == DriveType.Fixed)
                {
                    specialDirectories.Add(drive.Name);
                }
            }
            List<ScanResult> scanResults = new List<ScanResult>();
            var progressDialog = new ProgressDialog();
            foreach (string directoryToMonitor in specialDirectories)
            {
                //var files = Directory.GetFiles(directoryToMonitor);

                progressDialog.Show("Device Scanning in progress...");

                // Run the scanning task asynchronously
                await Task.Run(async () =>
                {
                    FileSystemWatcher watcher = new FileSystemWatcher(directoryToMonitor);
                    scanResults.AddRange(await SpecificFileScanner.RunClamScanAsync(directoryToMonitor));
                    //await Task.Delay(12000);
                });
            }
            if (scanResults.Count == 0)
            {
                MessageBox.Show($"The Selected Drive is Clean");
            }
            else
            {
                progressDialog.Close();
                using (var resultForm = new Form5(scanResults))
                {
                    resultForm.ShowDialog();
                }
                //MessageBox.Show($"The Selected Drive is not Clean\n\n${JsonSerializer.Serialize(results)}");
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
            //custom scan 
            string selectedDirectory = ShowDirectorySelectionDialog();

            if (selectedDirectory != null)
            {
                string selectedFile = ShowFileSelectionDialog(selectedDirectory);
                using (var progressDialog = new ProgressDialog())
                {
                    progressDialog.Show("Device Scanning in progress...");

                    // Run the scanning task asynchronously
                    await Task.Run(async () =>
                    {
                        await Task.Delay(25000);
                        if (selectedFile != null)
                        {
                            List<string> results = new List<string>();
                            if (new FileInfo(selectedFile).Length < 26214400)
                            {
                                try
                                {
                                    //string scanWithCMD = await SpecificFileScanner.ScanWithCMDProcess(selectedFile);
                                    //if (scanWithCMD != "")
                                    //    results.Add(scanWithCMD);
                                    var scanwithServedr = await SpecificFileScanner.ScanWithCalmAvServer(selectedFile);
                                    //var scanwithServedr = await ScanWithCalmAvServer(file);
                                    if (scanwithServedr.Result != ClamScanResults.Clean)
                                    {
                                        ShowActionDialog(scanwithServedr);
                                    }
                                }
                                catch (ClamAvException ex)
                                {
                                    Console.WriteLine($"Error scanning file: {ex.Message}");
                                }

                            }
                        }
                    });

                    progressDialog.Close();
                }

            }
            static void ShowActionDialog(ClamScanResult results)
            {
                DialogResult dialogResult = MessageBox.Show(
                    $"The selected file is not clean We Found This.\n\n{results.RawResult}" +
                    $"Would you delete this file",
                    "File Infected",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dialogResult == DialogResult.Yes)
                {
                    File.Delete(results.InfectedFiles.FirstOrDefault().FileName);
                    // User chose "Keep" action
                    //KeepAction();
                }
                else
                {
                    // User chose "Delete" action
                    //DeleteAction();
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            CompareVersions();
        }
        private void CompareVersions()
        {
            // Get the local ClamAV version (replace this with your actual method to get local version)
            string localVersion = GetLocalClamAVVersion();

            // Get the latest ClamAV version from the internet (replace this with your actual logic)
            string onlineVersion = GetOnlineClamAVVersion();

            // Compare versions
            if (localVersion == onlineVersion)
            {
                MessageBox.Show("Local ClamAV is up-to-date.", "Version Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                ShowActionVersionDialog($"Local ClamAV version ({localVersion}) is outdated. Latest version is {onlineVersion}.");
                //MessageBox.Show($"Local ClamAV version ({localVersion}) is outdated. Latest version is {onlineVersion}.", "Version Check", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        static void ShowActionVersionDialog(string msg)
        {
            DialogResult dialogResult = MessageBox.Show(
                msg,
                "Version Check",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                NavigateToBrowser("https://www.clamav.net/");
            }
            else
            {
                //keep current
            }
        }
        private static void NavigateToBrowser(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening web browser: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string GetLocalClamAVVersion()
        {
            try
            {
                // Replace this with the actual path to your ClamAV configuration file
                string configFile = @"C:\Program Files\ClamAV\clamd.conf";

                // Read the content of the configuration file
                string configContent = File.ReadAllText(configFile);

                // Extract version information from the content (replace with the actual logic)
                // For example, if the version is specified as 'Version: x.y.z', you might use regex
                string versionPattern = @"Version:\s+(\d+\.\d+\.\d+)";
                Match match = Regex.Match(configContent, versionPattern);

                if (match.Success)
                {
                    return match.Groups[1].Value;
                }
                else
                {
                    return "N/A";  // Unable to extract version
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., file read error)
                MessageBox.Show($"Error getting local ClamAV version: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "N/A";
            }
        }

        private string GetOnlineClamAVVersion()
        {
            try
            {
                string apiUrl = "https://api.github.com/repos/Cisco-Talos/clamav-devel/releases/latest";
                using (WebClient client = new WebClient())
                {
                    client.Headers.Add("User-Agent", "request");
                    string response = client.DownloadString(apiUrl);
                    string versionPattern = @"""tag_name"":""([^""]+)""";
                    Match match = Regex.Match(response, versionPattern);
                    if (match.Success)
                    {
                        return match.Groups[1].Value;
                    }
                    else
                    {
                        throw new Exception("Unable to parse GitHub API response.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching online ClamAV version: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "N/A";
            }
        }
    }
}
