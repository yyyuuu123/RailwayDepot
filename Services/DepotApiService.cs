using Microsoft.AspNetCore.Hosting;
using RailwayDepot.ApiDtos;
using RailwayDepot.ViewModels;
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class DepotApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DepotApiService> _logger;
    private readonly IWebHostEnvironment _env; // <--- добавил для доступа к wwwroot
    private readonly string _baseUrl = "https://trnh-db-04/TransOilPG/hs/Depot/api/RailwayDepot/";
    private readonly string _username = "Админинстратор";
    private readonly string _password = "159654";

    public DepotApiService(HttpClient httpClient, ILogger<DepotApiService> logger, IWebHostEnvironment env)
    {
        _httpClient = httpClient;
        _logger = logger;
        _env = env;

        _httpClient.BaseAddress = new Uri(_baseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(120);
    }

    public async Task<List<TrackViewModel>> GetRealTracksAsync()
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "");
            string authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_username}:{_password}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authValue);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Ошибка API: {response.StatusCode}. Контент: {errorContent}");
                throw new HttpRequestException($"API Error: {response.StatusCode}");
            }

            string? content = await response.Content.ReadAsStringAsync();
            return ParseTracks(content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при запросе к API. Используем локальный JSON");

            // fallback к локальному JSON
            try
            {
                var filePath = Path.Combine(_env.WebRootPath, "data", "fallback.json");
                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("Локальный JSON {Path} не найден", filePath);
                    return new List<TrackViewModel>();
                }

                string localJson = await File.ReadAllTextAsync(filePath);
                return ParseTracks(localJson);
            }
            catch (Exception localEx)
            {
                _logger.LogError(localEx, "Ошибка при чтении локального JSON");
                return new List<TrackViewModel>();
            }
        }
    }

    private List<TrackViewModel> ParseTracks(string json)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var apiResponse = JsonSerializer.Deserialize<ApiResponseDto>(json, options);

        var tracks = new List<TrackViewModel>();
        foreach (var ld in apiResponse.LoadingDates)
        {
            tracks.Add(new TrackViewModel
            {
                Number = ld.Track,
                OperationStatus = ld.OperationStatus,
                DeliveryTime = ld.DeliveryTime,
                InspectionEnd = ld.InspectionEnd,
                LoadingNotice = ld.LoadingNotice,
                LoadingEnd = ld.LoadingEnd,
                SealingEnd = ld.SealingEnd,
                ReleasePermission = ld.ReleasePermission,
                OperationCompletion = ld.OperationCompletion,
                WagonRemoval = ld.WagonRemoval,
                Wagons = (ld.Wagons ?? new List<WagonDto>()).Select(w => new WagonViewModel
                {
                    Number = w.Wagon.ToString(),
                    Product = w.ProductShortName ?? w.Product,
                    ProductFullName = w.Product,
                    Status = ld.OperationStatus,
                    Notes = w.RHNumber,
                    FromUnder = w.FromUnder,
                    DeliveryTime = w.WagonDelivery,
                    LineNumber = w.LineNumber,
                    Category = w.WagonCategory,
                    LoadCapacity = w.LoadCapacity,
                    Model = w.Model,
                    RHNumber = w.RHNumber
                }).ToList()
            });
        }
        return tracks;
    }
}
