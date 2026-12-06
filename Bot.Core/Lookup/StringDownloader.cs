using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Bot.Core.Lookup
{
    public class StringDownloader : IStringDownloader
    {
        private static readonly HttpClient s_httpClient = new HttpClient();

        public async Task<DownloadResult> DownloadStringAsync(string url)
        {
            string? data = null;

            try
            {
                data = await s_httpClient.GetStringAsync(url);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Failed to download data from {Url}", url);
            }

            return new DownloadResult(data);
        }
    }
}