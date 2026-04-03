using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RailwayDepot.Helpers;
using RailwayDepot.Models;
using RailwayDepot.ViewModels;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;

public class DepotController : Controller
{
    private readonly ITrackRepository _repository;
    private readonly DepotApiService _depotApiService;
    private readonly ILogger<DepotController> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IWebHostEnvironment _env;

    private const string OPS_API_BASE = "http://trnh-db-04/TransOilPG_Prod/hs/Depot/api/operations";

    public DepotController(
        ITrackRepository repository,
        DepotApiService depotApiService,
        ILogger<DepotController> logger,
        IHttpClientFactory httpClientFactory,
        IWebHostEnvironment env)
    {
        _repository = repository;
        _depotApiService = depotApiService;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var viewModel = await GetTrackViewModelsAsync();
            _logger.LogInformation("Index: успешно загружено {Count} путей", viewModel.Count);
            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при загрузке данных о путях");
            return View("Error", new RailwayDepot.Models.ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }

    [HttpGet("Update")]
    public async Task<IActionResult> Update()
    {
        try
        {
            var viewModel = await GetTrackViewModelsAsync();
            _logger.LogInformation("Update: успешно получено {Count} путей", viewModel.Count);
            return PartialView("_ContainerPartial", viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении данных (Update)");
            return StatusCode(500, "Ошибка при получении данных");
        }
    }

    /// <summary>
    /// Операции: 1С API -> если недоступен -> локальный JSON из wwwroot/data/
    /// Точно как вагоны: сервис недоступен = берём локально
    /// </summary>
    [HttpGet("api/operations/{trackNumber:int}")]
    public async Task<IActionResult> GetOperations(int trackNumber)
    {
        if (trackNumber < 1 || trackNumber > 9)
            return BadRequest("Некорректный номер тупика");

        // 1) Пробуем API 1С
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(5);

            var response = await client.GetAsync($"{OPS_API_BASE}/{trackNumber}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Операции тупик {Track}: получено из 1С", trackNumber);
                return Content(json, "application/json");
            }

            _logger.LogWarning("Операции тупик {Track}: 1С вернул {Status}", trackNumber, response.StatusCode);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Операции тупик {Track}: 1С недоступен ({Msg})", trackNumber, ex.Message);
        }

        // 2) Fallback: локальный JSON из wwwroot/data/
        var localPath = Path.Combine(_env.WebRootPath, "data", $"operations_{trackNumber}.json");

        if (System.IO.File.Exists(localPath))
        {
            var json = await System.IO.File.ReadAllTextAsync(localPath);
            _logger.LogInformation("Операции тупик {Track}: загружено локально из {Path}", trackNumber, localPath);
            return Content(json, "application/json");
        }

        _logger.LogWarning("Операции тупик {Track}: нет ни 1С, ни локального файла", trackNumber);
        return Json(new { track = trackNumber.ToString(), rows = Array.Empty<object>() });
    }

    private async Task<List<TrackViewModel>> GetTrackViewModelsAsync()
    {
        var tracks = await _depotApiService.GetRealTracksAsync();

        return tracks.Select(t => new TrackViewModel
        {
            Number = t.Number,
            OperationStatus = t.OperationStatus,
            DeliveryTime = t.DeliveryTime,
            InspectionEnd = t.InspectionEnd,
            LoadingNotice = t.LoadingNotice,
            LoadingEnd = t.LoadingEnd,
            SealingEnd = t.SealingEnd,
            ReleasePermission = t.ReleasePermission,
            OperationCompletion = t.OperationCompletion,
            WagonRemoval = t.WagonRemoval,
            Wagons = t.Wagons
        })
        .OrderBy(t => t.Number == 8 ? 0 :
                     t.Number == 9 ? 1 :
                     t.Number == 4 ? 2 :
                     t.Number == 5 ? 3 : 4)
        .ToList();
    }
}
