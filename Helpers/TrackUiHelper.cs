using System;
using System.Collections.Generic;
using System.Linq;
using RailwayDepot.Helpers;
using RailwayDepot.ViewModels;

namespace RailwayDepot.Helpers
{
    public static class TrackUiHelper
    {
        /// <summary>
        /// Возвращает имя последнего заполненного этапа и отформатированное время.
        /// Если данных нет – (null, null).
        /// </summary>
        public static (string field, string value) GetLastFilledStep(TrackViewModel track)
        {
            return new (string, Func<string?>)[]
            {
        ("DeliveryTime",  ()=>track.DeliveryTime),
        ("InspectionEnd", ()=>track.InspectionEnd),
        ("LoadingEnd",    ()=>track.LoadingEnd),
        ("LoadingNotice", ()=>track.LoadingNotice),
                ("SealingEnd",    ()=>track.SealingEnd),
        ("WagonRemoval",  ()=>track.WagonRemoval)
            }
            .Where(kv => !string.IsNullOrEmpty(DateTimeHelper.ParseAndFormatDateTime(kv.Item2())))
            .OrderByDescending(kv => DateTime.TryParse(DateTimeHelper.ParseAndFormatDateTime(kv.Item2()), out var dt) ? dt : DateTime.MinValue)
            .Select(kv => (kv.Item1, DateTimeHelper.ParseAndFormatDateTime(kv.Item2())))
            .FirstOrDefault();
        }

        /// <summary>
        /// Быстрая проверка «есть ли данные».
        /// </summary>
        public static bool HasValue(string? s) =>
            !string.IsNullOrEmpty(s) && s != "Нет данных" && s != "Неверный формат";


    }
}