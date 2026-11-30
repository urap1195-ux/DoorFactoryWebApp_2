using System;
using System.Collections.Generic;
using System.Text;

namespace DoorFactoryWebApp.Services
{
    public class CsvExportService : ICsvExportService
    {
        private const char Separator = ';';

        public byte[] Generate(string title, string[] headers, IEnumerable<string?> rows)
        {
            // Заглушка — на случай ошибочного вызова
            throw new NotImplementedException();
        }

        public byte[] Generate(string title, string[] headers, IEnumerable<string?[]> rows)
        {
            var sb = new StringBuilder();

            // BOM для корректного отображения кириллицы в Excel
            sb.Append('\uFEFF');

            // Строка-заголовок
            if (!string.IsNullOrEmpty(title))
            {
                sb.AppendLine(title);
                sb.AppendLine();
            }

            // Шапка таблицы
            sb.AppendLine(string.Join(Separator, headers));

            // Данные
            foreach (var row in rows)
            {
                var escaped = new List<string>();
                foreach (var cell in row)
                    escaped.Add(Escape(cell));
                sb.AppendLine(string.Join(Separator, escaped));
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        private static string Escape(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            // Экранируем, если содержит разделитель, кавычки или переводы строк
            if (value.Contains(Separator) || value.Contains('"') ||
                value.Contains('\n') || value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
    }
}