using RailwayDepot.Models;
using System;
using System.Collections.Generic;

public interface ITrackRepository
{
    List<Track> GetAllTracks();
}

public class FakeDepotRepository : ITrackRepository
{
    //private List<Track> tracks;

    //public FakeDepotRepository()
    //{
    //    tracks = new List<Track>
    //    {
    //        new Track { Id = 1, Number = 4, Wagons = GenerateWagons(12) },
    //        new Track { Id = 2, Number = 5, Wagons = GenerateWagons(12) },
    //        new Track { Id = 3, Number = 8, Wagons = GenerateWagons(22) },
    //        new Track { Id = 4, Number = 9, Wagons = GenerateWagons(22) }
    //    };
    //}

    //private List<Wagon> GenerateWagons(int count)
    //{
    //    var wagons = new List<Wagon>();
    //    var random = new Random();
    //    for (int i = 1; i <= count; i++)
    //    {
    //        wagons.Add(new Wagon
    //        {
    //            Id = i,
    //            Number = $"Вагон {i}",
    //            Type = "Танкер",
    //            Category = "ТН",
    //            Product = new[] { "АИ-95", "ДТ", "ТС-1", "М-100" }[random.Next(4)],
    //            Status = i % 3 == 0 ? "Налив" : i % 3 == 1 ? "Waiting" : "Завершение",
    //            Notes = i % 5 == 0 ? "РХ" : null,
    //            ArrivalTime = DateTime.Now.AddMinutes(-10 * i),
    //            LoadingStartTime = i % 2 == 0 ? DateTime.Now.AddMinutes(-5 * i) : (DateTime?)null,
    //            LoadingEndTime = i % 3 == 0 ? DateTime.Now.AddMinutes(-2 * i) : (DateTime?)null
    //        });
    //    }
    //    return wagons;
    //}

    //public List<Track> GetAllTracks()
    //{
    //    return tracks;
    //}
    public List<Track> GetAllTracks()
    {
        throw new NotImplementedException();
    }
}