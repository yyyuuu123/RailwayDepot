using RailwayDepot.Domain;

namespace RailwayDepot.Interfaces
{
    public interface ITrackRepository
    {
        Task<List<Track>> GetAllTracksAsync();
        Task<Track?> GetTrackByNumberAsync(int number);
        Task<Track> AddTrackAsync(Track track);
        Task<Track> UpdateTrackAsync(Track track);
        Task DeleteTrackAsync(int id);
        Task<bool> TrackExistsAsync(int number);
    }
}
