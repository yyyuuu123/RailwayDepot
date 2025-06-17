using System.ComponentModel.DataAnnotations;

namespace RailwayDepot.Models
{
    public class Wagon
    {
        public int Id { get; set; }
        public string Number { get; set; } // Wagon number
        public string Type { get; set; } // Type of wagon (e.g., Б, ТН, К)
        public string Category { get; set; } // Category (e.g., Б, ТН, К)
        public string Product { get; set; } // Fuel type (e.g., Бензин АИ-95, Дизельное топливо)
        public string Status { get; set; } // Status (e.g., Налив, Завершение, Пломбировка)
        public string Notes { get; set; } // Optional notes (e.g., РХ for issues)
        public int TrackNumber { get; set; } // Foreign key to Track
        public DateTime? ArrivalTime { get; set; } // Подача
        public DateTime? LoadingStartTime { get; set; } // Налив
        public DateTime? LoadingEndTime { get; set; } // Замеры
        public DateTime? NotificationTime { get; set; } // Уведомление
        public DateTime? MemoTime { get; set; } // Памятка
        public DateTime? RemovalTime { get; set; } // Снятие
    }
}
