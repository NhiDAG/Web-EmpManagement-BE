using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace EmployeeManagement.Services.ChatBot
{
    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiService(HttpClient httpClient, IOptions<GeminiSetting> geminiSettings)
        {
            _httpClient = httpClient;
            _apiKey = geminiSettings.Value.ApiKey;
        }

        public async Task<string> GetGeminiResponse(string message)
        {
            var requestBody = new
            {
                contents = new[]
                {
            new
            {
                   parts = new[]
                {
                    new { text = message }
                }
            }
        }
            };

            Console.WriteLine($"Calling API: {_httpClient.BaseAddress}/generate-response");

            var jsonContent = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"?key={_apiKey}", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorResponse = await response.Content.ReadAsStringAsync();
                throw new Exception($"Gemini API Error: {response.StatusCode} - {errorResponse}");
            }

            var result = await response.Content.ReadAsStringAsync();
            var jsonResponse = JsonConvert.DeserializeObject<dynamic>(result);

            var replyText = jsonResponse?.candidates?[0]?.content?.parts?[0]?.text?.ToString();
            replyText = replyText.Replace("*", "").Trim();
            replyText = System.Text.RegularExpressions.Regex.Replace(replyText, @"\s+", " "); 
            replyText = replyText.Replace(". ", ".\n\n"); 

            return replyText ?? "No response from Gemini.";
        }

    }

    public class GeminiSetting
    {
        public string ApiKey { get; set; }
        public string ApiUrl { get; set; }
    }
}
