using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ClosedXML.Excel;

namespace HIT.Common.Helpers
{
    public static class ExcelHelper
    {
        public static byte[] ExportToExcel<T>(List<T> data, string sheetName = "Sheet1")
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);

            var props = typeof(T).GetProperties();

            // 🧾 Write header
            for (int i = 0; i < props.Length; i++)
                worksheet.Cell(1, i + 1).Value = props[i].Name;

            // 🧾 Write data
            for (int i = 0; i < data.Count; i++)
            {
                for (int j = 0; j < props.Length; j++)
                {
                    var value = props[j].GetValue(data[i]);

                    // ✨ Handle List<string> conversion
                    if (value is IEnumerable<string> list)
                        worksheet.Cell(i + 2, j + 1).Value = string.Join(", ", list);
                    else
                        worksheet.Cell(i + 2, j + 1).Value = value?.ToString();
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public static List<T> ImportFromExcel<T>(Stream fileStream) where T : new()
        {
            var list = new List<T>();
            using var workbook = new XLWorkbook(fileStream);
            var worksheet = workbook.Worksheet(1);

            var props = typeof(T).GetProperties();
            var headers = worksheet.Row(1).Cells().Select(c => c.Value.ToString()).ToList();

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                var item = new T();
                for (int i = 0; i < headers.Count; i++)
                {
                    var prop = props.FirstOrDefault(p => p.Name == headers[i]);
                    if (prop != null)
                    {
                        var cellValue = row.Cell(i + 1).Value.ToString();

                        try
                        {
                            if (prop.PropertyType == typeof(List<string>))
                            {
                                var listValue = cellValue
                                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                    .Select(x => x.Trim())
                                    .ToList();
                                prop.SetValue(item, listValue);
                            }
                            else if (prop.PropertyType == typeof(TimeSpan) || prop.PropertyType == typeof(TimeSpan?))
                            {
                                if (string.IsNullOrWhiteSpace(cellValue))
                                {
                                    if (prop.PropertyType == typeof(TimeSpan?))
                                        prop.SetValue(item, null);
                                    else
                                        throw new Exception("Non-nullable TimeSpan cannot be empty.");
                                }
                                else if (TimeSpan.TryParse(cellValue, out var ts))
                                {
                                    prop.SetValue(item, ts);
                                }
                                else
                                {
                                    throw new Exception($"Invalid TimeSpan format for value '{cellValue}'");
                                }
                            }
                            else
                            {
                                var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                                var convertedValue = Convert.ChangeType(cellValue, targetType);
                                prop.SetValue(item, convertedValue);
                            }
                        }
                        catch (Exception ex)
                        {
                            throw new Exception($"Failed to convert value '{cellValue}' for property '{prop.Name}': {ex.Message}");
                        }
                    }
                }
                list.Add(item);
            }

            return list;
        }
    }
}
