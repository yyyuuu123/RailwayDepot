using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RailwayDepot.Models
{
    public class Wagon
    {
        [JsonPropertyName("Wagon")] // Явно указываем соответствие с JSON
        public int Number { get; set; } // Используем нормальное имя в коде

        public string FromUnder { get; set; }
        public string Product { get; set; }
        [JsonPropertyName("WagonDelivery")]
        public string DeliveryTime { get; set; }
        public string ProductShortName { get; set; }
        public string WagonCategory { get; set; }
        public string RHNumber { get; set; }
        public string LineNumber { get; set; }
        public double LoadСapacity { get; set; }
        public string Model { get; set; }
    }
}
