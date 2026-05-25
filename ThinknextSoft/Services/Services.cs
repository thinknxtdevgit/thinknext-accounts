using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ThinknextSoft.Services
{
    public class SmsService
    {
        private readonly HttpClient _httpClient;

        public SmsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task SendSmsAsync(string mobileNumber, string message)
        {
            // Paste your Fast2SMS API key here
            string apiKey = "Ey4L6tcQgBOlOp3SfNNejp9Y4IMVWCJLBBVzG8Lj96vDC9vvwg3C6aQE20mn";

            var request = new HttpRequestMessage(HttpMethod.Post, "https://www.fast2sms.com/dev/bulkV2");
            request.Headers.Add("authorization", apiKey);

            string jsonBody = $@"{{
                ""route"": ""v3"",
                ""sender_id"": ""TXTIND"",
                ""message"": ""{message}"",
                ""language"": ""english"",
                ""flash"": 0,
                ""numbers"": ""{mobileNumber}""
            }}";

            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            string result = await response.Content.ReadAsStringAsync();
            Console.WriteLine("SMS Response: " + result);
        }
    }
}
