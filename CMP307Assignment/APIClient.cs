//all libraries required for programme
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;

namespace CMP307Assignment
{
    //Setting parameters so that the data can be read and passed from this class to another.
    internal class VulnResult
    {
        public string Id { get; set; }  = "";
        public string Description { get; set; } = "";
        public string Severity { get; set; } = "";
        public string Score { get; set; } = "";
        public string Published { get; set; } = "";
    }

    //This class is where the software asset vulnerability checker is functional. 
    internal class Checkerclass
    {
        
        private static readonly HttpClient client = new HttpClient();

        public static async Task<List<VulnResult>> GetVulnerabilitiesAsync(string OSName, string OSVersion)
        {

            string windowsRelease = "";

            //This assigns the correct CPEName to each windows windows 11 software, this may need some adaption for software assets which run other types of software. 
            //This particular approach was used to ensure the vulnerability checker was functional during testing. 
            if (OSName.IndexOf("Windows 11", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                switch (OSVersion.Trim())
                {
                    case "10.0.22621":
                        windowsRelease = "windows_11_22h2";
                        break;

                    case "10.0.22631":
                        windowsRelease = "windows_11_23h2";
                        break;

                    case "10.0.26100":
                        windowsRelease = "windows_11_24h2";
                        break;

                    case "10.0.26200":
                        windowsRelease = "windows_11_25h2";
                        break;

                    case "10.0.26300":
                        windowsRelease = "windows_11_25h2";
                        break;
                }
            }

            if (string.IsNullOrEmpty(windowsRelease))
            {
                throw new NotSupportedException("This selected operating system version is not supported in the vulnerability checker.");
            }

            //This sets the correct formats and listings from the above assignments which allows for multiple operating system versions to be compatible with the checker. 
            string cpeName = "cpe:2.3:o:microsoft:" + windowsRelease + ":*:*:*:*:*:*:*:*";

            string URL = "https://services.nvd.nist.gov/rest/json/cves/2.0?" + "virtualMatchString=" + Uri.EscapeDataString(cpeName);

            string response = await client.GetStringAsync(URL);
            var results = new List<VulnResult>();

            //This is essential for reading the vulnerability information from the NIST Database and converting it to parameters which the software can read then display for the user to read efficiently.
            using (JsonDocument doc = JsonDocument.Parse(response))

            {
                foreach (JsonElement item in doc.RootElement.GetProperty("vulnerabilities").EnumerateArray())

                {
                    JsonElement cve = item.GetProperty("cve");

                    string description = "";
                    foreach (JsonElement d in cve.GetProperty("descriptions").EnumerateArray())
                    {

                        if (d.GetProperty("lang").GetString() == "en")

                        {
                            description = d.GetProperty("value").GetString();
                            break;
                        }
                    }

                    //This sets the base for ensuring only high and critical vulnerabilities get listed on the interface 
                    string severity = "";
                    string score = "";

                    if (cve.TryGetProperty("metrics", out JsonElement metrics) && metrics.TryGetProperty("cvssMetricV31", out JsonElement v31) && v31.GetArrayLength() > 0)
                    {
                        JsonElement cvss = v31[0].GetProperty("cvssData");

                        severity = cvss.GetProperty("baseSeverity").GetString();

                        score = cvss.GetProperty("baseScore").GetDouble().ToString("0.0");

                    }

                    if (!string.Equals(severity, "HIGH", StringComparison.OrdinalIgnoreCase) && !string.Equals(severity, "CRITICAL", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    //This ensures that the data which has been read is able to be displayed correctly in the data table on the interface.
                    results.Add(new VulnResult
                    {
                        Id = cve.GetProperty("id").GetString(),
                        Description = description,
                        Severity = severity,
                        Score = score,
                        Published = DateTime.Parse(cve.GetProperty("published").GetString()).ToString("dd/MM/yyyy")

                    });
                }
            }

            //This ensures that the highest CVSS score is at the top and is in descending order.
            return results.OrderByDescending(r => double.Parse(r.Score)).ToList();
        
        }
    }
}
