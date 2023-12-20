using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ClamAV.Net;
using ClamAV.Net.Client;
using ClamAV.Net.Exceptions;
using Microsoft.EntityFrameworkCore.Metadata;
using nClam.Net;


namespace RSS.Helpers
{
    public class SpecificFileScanner
    {
        public static void ScanSpecificFile()
        {
            string filePath = "path/to/your/file.txt";

            if (File.Exists(filePath))
            {
                bool isClean = ScanFileWithWindowsDefender(filePath);

                if (isClean)
                {
                    Console.WriteLine("File is clean.");
                }
                else
                {
                    Console.WriteLine("File contains malware.");
                }
            }
            else
            {
                Console.WriteLine("File not found.");
            }
        }
        public static bool ScanFileWithWindowsDefender(string filePath)
        {
            try
            {
                // Command line to initiate Windows Defender scan
                string commandLine = $"/C powershell.exe -Command \"Start-MpScan -ScanPath '{filePath}' -ScanType CustomScan\"";

                ProcessStartInfo processStartInfo = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    Arguments = commandLine
                };

                Process process = new Process { StartInfo = processStartInfo };
                process.Start();
                process.WaitForExit();

                string output = process.StandardOutput.ReadToEnd();

                // Check if the output contains any indication of malware detection
                return !output.Contains("found infected object");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error scanning file: {ex.Message}");
                return false;
            }
        }
        public static async Task RunClamScanAsync(string filePath)
        {
            try
            {
                var files = Directory.GetFiles(filePath);
                List<string> results = new List<string>();
                foreach (var file in files)
                {
                    if (new FileInfo(file).Length < 26214400)
                    {
                        try
                        {
                            //string scanWithApi = await UploadFileAsync(file);
                            //if(scanWithApi != "")
                            //    results.Add(scanWithApi);
                            string scanWithCMD = await ScanWithCMDProcess(file);
                            if (scanWithCMD != "")
                                results.Add(scanWithCMD);
                            //string Scanlocal = await ScanLocal(file);
                            //if (Scanlocal != "")
                            //    results.Add(Scanlocal);
                            string scanwithServedr = await ScanWithCalmAvServer(file);
                            if (scanwithServedr != "")
                                results.Add(scanwithServedr);
                        }
                        catch (ClamAvException ex)
                        {
                            Console.WriteLine($"Error scanning file: {ex.Message}");
                        }
                    }
                }
                if (results.Count == 0)
                {
                    MessageBox.Show($"The Selected Drive is Clean");
                }
                else
                {
                    MessageBox.Show($"The Selected Drive is not Clean\n\n${JsonSerializer.Serialize(results)}");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error running ClamAV: {ex.Message}");
            }
        }
        public static async Task<string> UploadFileAsync(string filePath)
        {
            var apiUrl = "https://www.virustotal.com/api/v3/files";
            var apiKey = "b0c6cf52fc320f95f26966021539687599e076a0b968c76f77e41be30cec33ca";

            using (var httpClient = new HttpClient())
            using (var formData = new MultipartFormDataContent())
            {
                // Add the file to the form data
                var fileName = Path.GetFileName(filePath);
                var fileContent = new ByteArrayContent(File.ReadAllBytes(filePath));
                formData.Add(fileContent, "file", fileName);

                // Set headers
                httpClient.DefaultRequestHeaders.Add("accept", "application/json");
                httpClient.DefaultRequestHeaders.Add("x-apikey", apiKey);

                // Make the POST request
                var response = await httpClient.PostAsync(apiUrl, formData);

                // Handle the response
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return "";
                }
                else
                {
                    return $"Error: {response.StatusCode} - {response.ReasonPhrase}";
                }
            }
        }

        public static async Task<string> ScanWithCMDProcess(string file)
        {
            // Replace "clamscan" with the actual path to your clamscan executable
            string clamScanPath = @"C:\Program Files\ClamAV\clamscan.exe";

            // Construct the command
            string command = $"{clamScanPath} {file}";

            // Create a process to run the clamscan command
            Process process = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            process.StartInfo = startInfo;
            process.Start();

            // Send the clamscan command to the process
            process.StandardInput.WriteLine(command);
            process.StandardInput.Flush();
            process.StandardInput.Close();

            // Read the output of the process
            string output = process.StandardOutput.ReadToEnd();

            // Wait for the process to exit
            process.WaitForExit();

            // Display the output
            Console.WriteLine(output);

            // Check the exit code to determine if the file is clean or infected
            int exitCode = process.ExitCode;
            if (exitCode == 1)
            {
                return $"Virus found! with this file {file}";
            }
            else
            {
                // Error or other exit code
                return ""; //($"ClamAV process exited with code: {exitCode}");
            }

        }

        public static async Task<string> ScanLocal(string file)
        {
            var clam = new ClamClient("127.0.0.1", 3310);
            var scanResult2 = await clam.ScanFileOnServerAsync(file);

            if (scanResult2.Result != ClamScanResults.Clean)
            {
                string infectedFile = scanResult2.InfectedFiles.First().FileName;
                return $"Virus Found: {infectedFile} in {file}";
            }
            else return "";
        }

        public static async Task<string> ScanWithCalmAvServer(string file)
        {
            var clam = new ClamClient("127.0.0.1", 3310);
            var scanResult = await clam.SendAndScanFileAsync(file);
            if (scanResult.Result != ClamScanResults.Clean)
            {
                string result = scanResult.InfectedFiles.First().FileName;
                // The file is infected.
                string temp = $"Virus Found: {scanResult.InfectedFiles.First().FileName}";
                return (temp);
            }
            return "";
        }
    }
}
