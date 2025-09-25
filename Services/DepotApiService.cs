using RailwayDepot.ApiDtos;
using RailwayDepot.Data;
using RailwayDepot.Models;
using RailwayDepot.ViewModels;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class DepotApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DepotApiService> _logger;
    private readonly string _baseUrl = "http://trnh-db-04/TransOilPG/hs/Depot/api/RailwayDepot/";
    private readonly string _username = "Админинстратор";
    private readonly string _password = "159654";

    public DepotApiService(HttpClient httpClient, ILogger<DepotApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        // Настройка базового URL
        _httpClient.BaseAddress = new Uri(_baseUrl);

        // Настройка таймаутов
        _httpClient.Timeout = TimeSpan.FromSeconds(120);
    }

    public async Task<List<TrackViewModel>> GetRealTracksAsync()
    {
        try
        {
            // Создаем запрос
            var request = new HttpRequestMessage(HttpMethod.Get, "");

            // Добавляем Basic Auth заголовок
            string authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_username}:{_password}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authValue);

            // Добавляем Accept заголовок
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Отправляем запрос
            var response = await _httpClient.SendAsync(request);

            // Проверяем ответ
            if (!response.IsSuccessStatusCode)
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Ошибка API: {response.StatusCode}. Контент: {errorContent}");
                throw new HttpRequestException($"API Error: {response.StatusCode} - {errorContent}");
            }

            // Десериализуем ответ
            string? content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var apiResponse = JsonSerializer.Deserialize<ApiResponseDto>(content, options);

            // Преобразуем в модель Track
            var tracks = new List<TrackViewModel>();

            foreach (var ld in apiResponse.LoadingDates)
            {
                var trackVm = new TrackViewModel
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
                };

                tracks.Add(trackVm);
            }

            return tracks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при запросе к API");
            throw;
        }
    }
}
