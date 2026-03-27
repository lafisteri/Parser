using System.Reflection;
using System.Text;
using Parser.Models;

namespace Parser.Services;

public sealed class CsvExporter
{
    public void SaveProducts(IEnumerable<ProductInfo> products, string filePath)
    {
        var productList = products.ToList();

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        PropertyInfo[] properties = typeof(ProductInfo).GetProperties();

        using var writer = new StreamWriter(filePath, false, Encoding.UTF8);

        string header = string.Join(",", properties.Select(p => EscapeCsv(p.Name)));
        writer.WriteLine(header);

        foreach (ProductInfo product in productList)
        {
            string line = string.Join(",",
                properties.Select(property =>
                {
                    object? value = property.GetValue(product);
                    return EscapeCsv(value?.ToString() ?? string.Empty);
                }));

            writer.WriteLine(line);
        }
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains('"'))
        {
            value = value.Replace("\"", "\"\"");
        }

        bool mustBeQuoted =
            value.Contains(',') ||
            value.Contains('"') ||
            value.Contains('\n') ||
            value.Contains('\r');

        return mustBeQuoted
            ? $"\"{value}\""
            : value;
    }
}