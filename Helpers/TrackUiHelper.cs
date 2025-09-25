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
            var map = new (string key, Func<string?> getter)[]
            {
                ("DeliveryTime",  ()=>track.DeliveryTime),
                ("LoadingEnd",    ()=>track.LoadingEnd),
                ("InspectionEnd", ()=>track.InspectionEnd),
                ("LoadingNotice", ()=>track.LoadingNotice),
                ("SealingEnd",    ()=>track.SealingEnd),
                ("WagonRemoval",  ()=>track.WagonRemoval)
            };

            foreach (var (key, getter) in map)
            {
                var val = DateTimeHelper.ParseAndFormatDateTime(getter());
                if (!string.IsNullOrEmpty(val) && val != "Нет данных" && val != "Неверный формат")
                    return (key, val);
            }
            return (null!, null!);
        }

        /// <summary>
        /// Быстрая проверка «есть ли данные».
        /// </summary>
        public static bool HasValue(string? s) =>
            !string.IsNullOrEmpty(s) && s != "Нет данных" && s != "Неверный формат";
    }
}