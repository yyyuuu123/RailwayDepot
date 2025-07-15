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

    public async Task<List<Track>> GetRealTracksAsync()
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

            var apiResponse = JsonSerializer.Deserialize<ApiResponse>(content, options);

            // Преобразуем в модель Track
            var tracks = new List<Track>();
            foreach (var loadingDate in apiResponse.LoadingDates)
            {
                var track = new Track
                {
                    Number = loadingDate.Track,
                    OperationStatus = loadingDate.OperationStatus,
                    DeliveryTime = loadingDate.DeliveryTime,
                    InspectionEnd = loadingDate.InspectionEnd,
                    LoadingNotice = loadingDate.LoadingNotice,
                    LoadingEnd = loadingDate.LoadingEnd,
                    SealingEnd = loadingDate.SealingEnd,
                    ReleasePermission = loadingDate.ReleasePermission,
                    OperationCompletion = loadingDate.OperationCompletion,
                    WagonRemoval = loadingDate.WagonRemoval,
                    Wagons = new List<WagonViewModel>()
                };

                foreach (Wagon wagon in loadingDate.Wagons)
                {
                    track.Wagons.Add(new WagonViewModel
                    {
                        Number = wagon.Number.ToString(), // Теперь используем corrected property
                        Product = wagon.ProductShortName,
                        Status = loadingDate.OperationStatus,
                        Notes = wagon.RHNumber,
                        FromUnder = wagon.FromUnder,
                        ProductFullName = wagon.Product,
                        DeliveryTime = wagon.DeliveryTime, // Исправленное имя свойства
                        LineNumber = wagon.LineNumber,
                        Category = wagon.WagonCategory,
                        LoadCapacity = wagon.LoadСapacity,
                        Model = wagon.Model
                    });
                }

                tracks.Add(track);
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
