using RailwayDepot.Models;

namespace RailwayDepot.Data
{
    public class LoadingDate
    {
        public int Track { get; set; }
        public string Period { get; set; }
        public int Delivery { get; set; }
        public string DeliveryTime { get; set; }
        public string OperationStatus { get; set; }
        public string InspectionEnd { get; set; }
        public string LoadingNotice { get; set; }
        public string LoadingEnd { get; set; }
        public string SealingEnd { get; set; }
        public string LabData { get; set; }
        public string NotificationIssue { get; set; }
        public string ReleasePermission { get; set; }
        public string OperationCompletion { get; set; }
        public string WagonRemoval { get; set; }
        public List<Wagon> Wagons { get; set; }
    }
}
