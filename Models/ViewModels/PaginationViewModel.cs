using System;
using System.Collections.Generic;

namespace DoorFactoryWebApp.Models.ViewModels
{
    /// <summary>
    /// Универсальная модель пагинации для переиспользования во всех разделах.
    /// </summary>
    public class PaginationViewModel
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalCount { get; set; }
        public string Action { get; set; } = "Index";
        public string? Controller { get; set; }

        /// <summary>
        /// Дополнительные query-параметры (фильтры), которые нужно сохранять при переходах.
        /// </summary>
        public Dictionary<string, string?> QueryParams { get; set; } = new();

        public int TotalPages => PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 1;

        public bool HasPrevious => Page > 1;
        public bool HasNext => Page < TotalPages;

        /// <summary>Возвращает номера страниц для отображения (диапазон вокруг текущей).</summary>
        public IEnumerable<int> GetPageRange(int maxButtons = 7)
        {
            if (TotalPages <= 1)
                yield break;

            int half = maxButtons / 2;
            int start = Math.Max(1, Page - half);
            int end = Math.Min(TotalPages, start + maxButtons - 1);

            // Корректируем start, если упёрлись в правую границу
            if (end - start + 1 < maxButtons)
                start = Math.Max(1, end - maxButtons + 1);

            for (int i = start; i <= end; i++)
                yield return i;
        }
    }
}