using System.Diagnostics;
using PrometheOSPacker.Helpers;

namespace PrometheOSPacker
{
    internal class Program
    {
        static async Task<bool> DownloadFileAsync(string url, string filename)
        {
            const bool offline = false;
            if (offline)
            {
                try
                { 
                    byte[] fileBytes = File.ReadAllBytes(Path.Combine("OfflineFiles", Path.GetFileName(url)));
                    await File.WriteAllBytesAsync(filename, fileBytes);
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurre downloading file: {ex.Message}");
                    return false;
                }
            }

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    byte[] fileBytes = await client.GetByteArrayAsync(url);
                    await File.WriteAllBytesAsync(filename, fileBytes);
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurre downloading file: {ex.Message}");
                    return false;
                }
            }
        }

        static void Main(string[] args)
        {
            var prometheosWebTestIp = "192.168.1.93"; // If you change ip in PrometheOSWeb update here

            if (args.Length > 0 && args[0] == "--minify-only")
            {
                Minify.Process(prometheosWebTestIp);
                return;
            }

            Console.WriteLine("Updating submodules...");
            var submoduleProcess = Process.Start(new ProcessStartInfo
            {
                FileName = "git",
                Arguments = "submodule update --recursive --remote",
                WorkingDirectory = Utility.GetRepoRoot(),
                UseShellExecute = false,
            });
            submoduleProcess?.WaitForExit();
            if (submoduleProcess?.ExitCode != 0)
            {
                Console.WriteLine("Failed to update submodules.");
                return;
            }
            Console.WriteLine();

            var version = "V1.0.17";

            var modchips = new[]
            {
                "Modxo",
            };

            if (modchips.Contains("Modxo"))
            {
                var baseUrl = $"https://github.com/Bowlsnapper/BSX/releases/download/{version}";

                Console.WriteLine("Downloading 'modxo-bsx.bin'.");
                if (DownloadFileAsync($"{baseUrl}/modxo_bsx.bin", "modxo-bsx.bin").GetAwaiter()
                        .GetResult() == false)
                {
                    return;
                }

                Console.WriteLine();
            }

            Console.WriteLine("1) Updating embeded web files in XBE...");
            Minify.Process(prometheosWebTestIp);
            Console.WriteLine();

            Console.WriteLine("2) Please now build as Release PrometheOSTools and PrometheOSXbe for every modchip...");
            Console.WriteLine();
            Console.WriteLine("Press Enter when done.");
            Console.ReadLine();

            Console.WriteLine("3) Packaging PrometheOSTools and PrometheOS firmware for each modchip...");

            foreach (var modchip in modchips)
            {
                if (modchip.Equals("Modxo", StringComparison.CurrentCultureIgnoreCase))
                {
                    Package.PackageModxo(modchip);
                }

                // Edit and enable below lines if you wish to ftp to xbox / xenium programmer
                //Console.WriteLine("4) FTP PrometheOS firmware...");
                //Package.FtpPrometheOS("127.0.0.1", "xbox", "xbox", $"/c/prometheos-{modchip}.bin");
            }

            Console.WriteLine("Done\n");
            Console.WriteLine();
            Console.WriteLine("Press Enter to finish.");
            Console.ReadLine();

        }
    }
}
