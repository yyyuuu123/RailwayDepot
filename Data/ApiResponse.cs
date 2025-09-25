// Models/ApiDtos.cs
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RailwayDepot.ApiDtos
{
    public class ApiResponseDto
    {
        [JsonPropertyName("LoadingDates")]
        public List<LoadingDateDto> LoadingDates { get; set; }
    }

    public class LoadingDateDto
    {
        [JsonPropertyName("Track")]
        public int Track { get; set; }

        [JsonPropertyName("Period")]
        public string Period { get; set; }

        [JsonPropertyName("OperationStatus")]
        public string OperationStatus { get; set; }

        [JsonPropertyName("DeliveryTime")]
        public string DeliveryTime { get; set; }

        [JsonPropertyName("InspectionEnd")]
        public string InspectionEnd { get; set; }

        [JsonPropertyName("LoadingNotice")]
        public string LoadingNotice { get; set; }

        [JsonPropertyName("LoadingEnd")]
        public string LoadingEnd { get; set; }

        [JsonPropertyName("SealingEnd")]
        public string SealingEnd { get; set; }

        [JsonPropertyName("ReleasePermission")]
        public string ReleasePermission { get; set; }

        [JsonPropertyName("OperationCompletion")]
        public string OperationCompletion { get; set; }

        [JsonPropertyName("WagonRemoval")]
        public string WagonRemoval { get; set; }

        [JsonPropertyName("Wagons")]
        public List<WagonDto> Wagons { get; set; }
    }

    public class WagonDto
    {
        // В JSON ключ называется "Wagon" — это номер вагона (число)
        [JsonPropertyName("Wagon")]
        public long Wagon { get; set; }

        // В JSON встречается ключ "LoadСapacity" — если в JSON там кириллическая С,
        // то скопируй этот ключ в атрибут точно как в JSON.
        [JsonPropertyName("LoadСapacity")]
        public double LoadCapacity { get; set; }

        [JsonPropertyName("Model")]
        public string Model { get; set; }

        [JsonPropertyName("Mileage")]
        public long Mileage { get; set; }

        [JsonPropertyName("FromUnder")]
        public string FromUnder { get; set; }

        [JsonPropertyName("Product")]
        public string Product { get; set; }

        [JsonPropertyName("WagonDelivery")]
        public string WagonDelivery { get; set; }

        [JsonPropertyName("ProductShortName")]
        public string ProductShortName { get; set; }

        [JsonPropertyName("WagonCategory")]
        public string WagonCategory { get; set; }

        [JsonPropertyName("RHNumber")]
        public string RHNumber { get; set; }

        [JsonPropertyName("LineNumber")]
        public string LineNumber { get; set; }
    }
}
