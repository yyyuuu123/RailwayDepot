using RailwayDepot.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayDepot.Models
{
    public class Track
    {
        public int Number { get; set; }
        public string OperationStatus { get; set; }
        public List<WagonViewModel> Wagons { get; set; } = new List<WagonViewModel>();

        // Добавленные свойства для времени операций
        public string DeliveryTime { get; set; }
        public string InspectionEnd { get; set; }
        public string LoadingNotice { get; set; }
        public string LoadingEnd { get; set; }
        public string SealingEnd { get; set; }
        public string ReleasePermission { get; set; }
        public string OperationCompletion { get; set; }
        public string WagonRemoval { get; set; }

    }
}
