using RailwayDepot.Models;

namespace RailwayDepot.Interfaces
{

    public interface IDepotApiService
    {
        Task<List<Track>> GetRealTracksAsync();
        Task<bool> IsApiAvailableAsync();
    }
}
