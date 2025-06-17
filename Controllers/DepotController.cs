using Microsoft.AspNetCore.Mvc;
using RailwayDepot.Models;
using System.Collections.Generic;

public class DepotController : Controller
{
    private readonly ITrackRepository _repository;

    public DepotController(ITrackRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        var tracks = _repository.GetAllTracks();
        return View(tracks);
    }

    [HttpGet]
    [Route("api/tanks")]
    public IActionResult GetTanks()
    {
        var tracks = _repository.GetAllTracks();
        return Json(tracks);
    }
}