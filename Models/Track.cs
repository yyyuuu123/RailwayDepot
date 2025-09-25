using RailwayDepot.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayDepot.Models
{
    public class Track
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public string OperationStatus { get; set; } = string.Empty;
        public DateTime? DeliveryTime { get; set; }
        public DateTime? InspectionEnd { get; set; }
        public DateTime? LoadingNotice { get; set; }
        public DateTime? LoadingEnd { get; set; }
        public DateTime? SealingEnd { get; set; }
        public DateTime? ReleasePermission { get; set; }
        public DateTime? OperationCompletion { get; set; }
        public DateTime? WagonRemoval { get; set; }
        public List<Wagon> Wagons { get; set; } = new List<Wagon>();
    }
}
