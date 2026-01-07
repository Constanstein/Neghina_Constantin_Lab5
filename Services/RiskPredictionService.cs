using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Neghina_Constantin_Lab5.Models;

namespace Neghina_Constantin_Lab5.Services
{
    public class RiskPredictionService : IRiskPredictionService
    {
        private readonly HttpClient _httpClient;

        public RiskPredictionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> PredictRiskAsync(RiskInput input)
        {
            var response = await _httpClient.PostAsJsonAsync("/predict", input);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<RiskApiResponse>();

            return result?.PredictedLabel;
        }

        private class RiskApiResponse
        {
            [System.Text.Json.Serialization.JsonPropertyName("predictedLabel")]
            public string PredictedLabel { get; set; }
        }
    }
}
