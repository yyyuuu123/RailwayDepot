using Microsoft.AspNetCore.Mvc;
using RailwayDepot.Helpers;
using RailwayDepot.Models;
using RailwayDepot.ViewModels;
using System.Collections.Generic;


public class DepotController : Controller
{
    private readonly ITrackRepository _repository;
    private readonly DepotApiService _depotApiService;

    public DepotController(ITrackRepository repository, DepotApiService depotApiService)
    {
        _repository = repository;
        _depotApiService = depotApiService;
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

            return View(viewModel);
        }
        catch (Exception ex)
        {
            //_logger.LogError(ex, "Ошибка при загрузке данных о путях");
            return View("Error", new ErrorViewModel
            {
                //Message = "Не удалось загрузить данные о путях"
            });
        }
    }


    [HttpGet("Update")]
    public async Task<IActionResult> Update()
    {
        var tracks = await _depotApiService.GetRealTracksAsync();
        var dto = tracks.Select(t => new
        {
            t.Number,
            t.Wagons,
            lastField = TrackUiHelper.GetLastFilledStep(t).field
        }).ToList();

        return Json(dto);
    }
}