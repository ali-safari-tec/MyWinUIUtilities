using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using DnsClient;

namespace MyWinUIUtilities.Connection
{
    internal class ConnectionServices
    {
        public static async Task DnsSet()
        {
            var lookup = new LookupClient(IPAddress.Parse("1.1.1.1"));
            var resault = await lookup.QueryAsync("www.google.com", QueryType.A);
            var ip = resault.Answers.ARecords().First().Address;
            var url = $"https://{ip}/api/data";
            var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(url);
        }
    }
}
