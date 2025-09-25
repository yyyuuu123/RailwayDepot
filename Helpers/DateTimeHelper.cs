using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RailwayDepot.Helpers
{
    public static class DateTimeHelper
    {
        /// <summary>
        /// Парсит строку даты и времени.
        /// Возвращает:
        ///  - "HH:mm", если дата корректная
        ///  - "Нет данных", если дата равна MinValue или время 00:00:00
        ///  - "Неверный формат", если распарсить не удалось
        /// </summary>
        public static string ParseAndFormatDateTime(string dateTimeString)
        {
            if (string.IsNullOrWhiteSpace(dateTimeString))
                return "Нет данных";

            var ci = new CultureInfo("ru-RU");

            // Популярные форматы
            string[] formats =
            {
                "dd.MM.yyyy H:mm:ss",
                "dd.MM.yyyy HH:mm:ss",
                "dd.MM.yyyy H:mm",
                "dd.MM.yyyy HH:mm",
                "d.M.yyyy H:mm:ss",
                "d.M.yyyy H:mm",
                "H:mm:ss",
                "HH:mm:ss",
                "H:mm",
                "HH:mm"
            };

            // --- 1. Попробуем через TryParseExact ---
            if (DateTime.TryParseExact(dateTimeString, formats, ci, DateTimeStyles.None, out var dt))
            {
                if (IsInvalidDate(dt))
                    return "Нет данных";

                return dt.ToString("HH:mm");
            }

            // --- 2. Попробуем обычный TryParse ---
            if (DateTime.TryParse(dateTimeString, ci, DateTimeStyles.None, out dt))
            {
                if (IsInvalidDate(dt))
                    return "Нет данных";

                return dt.ToString("HH:mm");
            }

            // --- 3. Попробуем выцепить время вручную через regex ---
            var m = Regex.Match(dateTimeString, @"\b(\d{1,2}:\d{2})(:\d{2})?\b");
            if (m.Success)
            {
                if (TimeSpan.TryParse(m.Groups[1].Value, out var ts))
                {
                    if (ts.TotalSeconds == 0)
                        return "Нет данных";

                    return ts.ToString(@"hh\:mm");
                }
            }

            // --- 4. Если совсем не получилось ---
            return "Неверный формат";
        }

        /// <summary>
        /// Проверка: дата считается "некорректной", если
        /// - это MinValue (01.01.0001 00:00:00)
        /// - или время == 00:00:00 (полночь)
        /// </summary>
        private static bool IsInvalidDate(DateTime dt)
        {
            return dt == DateTime.MinValue || dt.TimeOfDay == TimeSpan.Zero;
        }
    }
}
