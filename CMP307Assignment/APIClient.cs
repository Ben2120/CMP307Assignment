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

        private static string URL = @"https://services.nvd.nist.gov/rest/json/cves/2.0?cpeName=cpe:2.3:o:microsoft:windows_10:1607&cvssV3Severity=CRITICAL";

        public static async Task<List<VulnResult>> GetVulnerabilitiesAsync()
        {

            string response = await client.GetStringAsync(URL);
            var results = new List<VulnResult>();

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
