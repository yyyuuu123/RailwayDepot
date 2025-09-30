using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RailwayDepot.Helpers;
using RailwayDepot.Models;
using RailwayDepot.ViewModels;
using System.Collections.Generic;
using System.Diagnostics;

public class DepotController : Controller
{
    private readonly ITrackRepository _repository;
    private readonly DepotApiService _depotApiService;
    private readonly ILogger<DepotController> _logger;

    public DepotController(
        ITrackRepository repository,
        DepotApiService depotApiService,
        ILogger<DepotController> logger)
    {
        _repository = repository;
        _depotApiService = depotApiService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var tracks = await _depotApiService.GetRealTracksAsync();

            var viewModel = tracks.Select(t => new TrackViewModel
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
            var tracks = await _depotApiService.GetRealTracksAsync();
            _logger.LogInformation("Update: успешно получено {Count} путей", tracks.Count());

            return PartialView("_ContainerPartial", tracks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении данных (Update)");
            return StatusCode(500, "Ошибка при получении данных");
        }
    }
}
