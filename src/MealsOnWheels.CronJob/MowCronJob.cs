using MealsOnWheels.Shared.DTO.Abstractions;
using MealsOnWheels.Shared.DTO.MasterData;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace MealsOnWheels.CronJob
{
    public class MowCronJob
    {
        private readonly ILogger<MowCronJob> _log;

        public MowCronJob(ILogger<MowCronJob> log)
        {
            _log = log;
        }

        [FunctionName("MowCronJob")]
        public async Task Run([TimerTrigger("*/1 * * * *", UseMonitor = false)] TimerInfo myTimer)
        {
            try
            {
               var matchedKitchens = await GetLogic();
               // Now execute any logic you need based on matchedKitchens
               await RunSubscriptionCronJob(_log, "MowCronJob", matchedKitchens);
            }
            catch (Exception ex)
            {
                _log.LogError(ex.Message);
                throw ex;
            }
        }

        private async Task<List<KitchenMatch>> GetLogic()
        {
            var nowTime = DateTime.Now.TimeOfDay; // Use DateTime.UtcNow.TimeOfDay if your times are UTC
            TimeSpan tolerance = TimeSpan.FromMinutes(1);

            var kitchenSchedules = await RunScheduledKitchens(_log, "MowCronJob");
            var matchedKitchens = new List<KitchenMatch>();

            foreach (var kitchen in kitchenSchedules)
            {
                var cutoffTime = kitchen.CutoffTime?.TimeOfDay;
                var forecastTime = kitchen.ForecastCutoffTime?.TimeOfDay;

                TimeSpan cutoffDiff = cutoffTime.HasValue
                    ? (nowTime - cutoffTime.Value).Duration()
                    : TimeSpan.MaxValue;

                TimeSpan forecastDiff = forecastTime.HasValue
                    ? (nowTime - forecastTime.Value).Duration()
                    : TimeSpan.MaxValue;

                bool isCutoff = cutoffDiff <= tolerance;
                bool isForecast = forecastDiff <= tolerance;

                if (isCutoff || isForecast)
                {
                    int flag = (isCutoff && isForecast) ? 2 : (isCutoff ? 0 : 1);

                    matchedKitchens.Add(new KitchenMatch
                    {
                        KitchenId = kitchen.Id,
                        MatchType = flag
                    });

                    _log.LogInformation(
                        "Matched KitchenId {KitchenId} | Flag={Flag} | Now={Now} | Cutoff={Cutoff} | Forecast={Forecast}",
                        kitchen.Id,
                        flag,
                        nowTime,
                        cutoffTime?.ToString() ?? "null",
                        forecastTime?.ToString() ?? "null"
                    );
                }
                else
                {
                    _log.LogWarning(
                        "No match for KitchenId {KitchenId} | Now={Now} | Cutoff={Cutoff} | Forecast={Forecast}",
                        kitchen.Id,
                        nowTime,
                        cutoffTime?.ToString() ?? "null",
                        forecastTime?.ToString() ?? "null"
                    );
                }
            }

            if (matchedKitchens.Count == 0)
            {
                _log.LogWarning("No kitchens matched the current time: {Now}", nowTime);
            }

            return matchedKitchens;
        }

        public async Task<List<KitchenDataDto>> RunScheduledKitchens(ILogger log, string source)
        {
            var url = "api/Kitchen/getallkitchendetails";
            var apiKey = Environment.GetEnvironmentVariable("ApiKey") ?? string.Empty;
            var apiBaseUrl = Environment.GetEnvironmentVariable("ApiBaseUrl") ?? string.Empty;
            var result = await CallGetApiAsync(apiKey, $"{apiBaseUrl}/{url}", log);
            log.LogInformation("Timer trigger function executed at:{0} by {1}", DateTime.Now, source);
            return result.Payload;

        }
      
        [FunctionName("RunOnDemand")]
        public async Task<IActionResult> RunNow([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
        {
            var matchedKitchens = await GetLogic();
            await RunSubscriptionCronJob(_log, "RunOnDemand", matchedKitchens);
            
            return new OkObjectResult("Triggered successfully.");
        }

        private static async Task RunSubscriptionCronJob(ILogger log, string source, List<KitchenMatch> kitchenMatches = null)
        {
            var apiKey = Environment.GetEnvironmentVariable("ApiKey") ?? string.Empty;

            var apiBaseUrl = Environment.GetEnvironmentVariable("ApiBaseUrl") ?? string.Empty;

            var addOrderDetailsRelativeUrl = Environment.GetEnvironmentVariable("addOrderDetailsRelativeUrl") ?? string.Empty;
            var addForecastOrderDetailsRelativeUrl = Environment.GetEnvironmentVariable("addForecastOrderDetailsRelativeUrl") ?? string.Empty;

            await CallApiAsync(apiKey, $"{apiBaseUrl}/{addOrderDetailsRelativeUrl}", kitchenMatches, log);
            log.LogInformation("Timer trigger function executed at:{0} by {1}", DateTime.Now, source);
        }

        private static async Task<bool> CallApiAsync(string apiKey, string apiUrl, List<KitchenMatch> kitchenMatches,  ILogger log)
        {
            Uri uri = new Uri(apiUrl);
            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Api-Key", apiKey);
            var json = JsonSerializer.Serialize(kitchenMatches);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(apiUrl, content);
            HttpResponseMessage result = await httpClient.PostAsync(uri, content);

            if (result.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                log.LogError("API call failed: {ReasonPhrase}", result.ReasonPhrase);
            }

            return false;
        }

        private static async Task<KitchenResponse> CallGetApiAsync(string apiKey, string apiUrl, ILogger log)
        {
            Uri uri = new Uri(apiUrl);
            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Api-Key", apiKey);

            HttpResponseMessage result = await httpClient.GetAsync(uri);

            if (result.IsSuccessStatusCode)
            {
                var responseContent = await result.Content.ReadAsStringAsync();

                try
                {
                    var wrapper = JsonSerializer.Deserialize<KitchenResponse>(
                        responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                    return wrapper?.Payload != null
                        ? wrapper
                        : new KitchenResponse { Payload = new List<KitchenDataDto>() };
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "Failed to deserialize response");
                }
            }
            else
            {
                log.LogError("API call failed: {ReasonPhrase}", result.ReasonPhrase);
            }

            return new KitchenResponse { Payload = new List<KitchenDataDto>() };
        }

        public class KitchenResponse
        {
            public List<KitchenDataDto> Payload { get; set; }
        }
    }
}
