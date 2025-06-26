using System.Globalization;

namespace RailwayDepot.Helpers
{
    public class DateTimeHelper
    {
        public static string ParseAndFormatDateTime(string dateTimeString)
        {
            if (string.IsNullOrEmpty(dateTimeString) || dateTimeString == "01.01.0001 0:00:00")
                return "Нет данных";

            if (DateTime.TryParse(dateTimeString, new CultureInfo("ru-RU"), out var date))
                return date.ToString("HH:mm");

            return "Неверный формат";
        }
    }
}
