using Microsoft.AspNetCore.Mvc;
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

    //public IActionResult Index()
    //{
    //    var tracks = _repository.GetAllTracks();
    //    return View(tracks);
    //}https://localhost:7168/

    [HttpGet]
    [Route("api/tanks")]
    public IActionResult GetTanks()
    {
        var tracks = _repository.GetAllTracks();
        return Json(tracks);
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
}