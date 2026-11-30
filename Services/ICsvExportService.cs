using System.Collections.Generic;

namespace DoorFactoryWebApp.Services
{
    public interface ICsvExportService
    {
        /// <summary>
        /// Формирует CSV-файл с BOM (для Excel) и заголовком.
        /// </summary>
        /// <param name="title">Строка-заголовок (например, «Список типов материалов по фильтру ... на 11.10.2026»).</param>
        /// <param name="headers">Названия колонок.</param>
        /// <param name="rows">Строки данных.</param>
        byte[] Generate(string title, string[] headers, IEnumerable<string?[]> rows);
    }
}