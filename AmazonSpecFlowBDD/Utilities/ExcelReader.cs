using System.Globalization;
using ClosedXML.Excel;
using AmazonSpecFlowBDD.Models;
using NUnit.Framework;

namespace AmazonSpecFlowBDD.Utilities;

public static class ExcelReader
{
    public static LoginData ReadLoginData(string testCaseId)
    {
        Dictionary<string, string> row = ReadRow("LoginData", testCaseId);
        SkipWhenDisabled(row, testCaseId);

        return new LoginData
        {
            TestCaseId = Get(row, "TestCaseId"),
            RunMode = Get(row, "RunMode"),
            Email = ResolveSecretToken(Get(row, "Email")),
            Password = ResolveSecretToken(Get(row, "Password")),
            ExpectedResult = Get(row, "ExpectedResult").ToUpperInvariant(),
            ExpectedMessage = Get(row, "ExpectedMessage")
        };
    }

    public static ProductData ReadProductData(string testCaseId)
    {
        Dictionary<string, string> row = ReadRow("ProductData", testCaseId);
        SkipWhenDisabled(row, testCaseId);

        return new ProductData
        {
            TestCaseId = Get(row, "TestCaseId"),
            RunMode = Get(row, "RunMode"),
            SearchText = Get(row, "SearchText"),
            SuggestionIndex = ParseInt(Get(row, "SuggestionIndex"), "SuggestionIndex"),
            MinimumRating = ParseInt(Get(row, "MinimumRating"), "MinimumRating"),
            MinimumPrice = ParseInt(Get(row, "MinimumPrice"), "MinimumPrice"),
            ResultIndex = ParseInt(Get(row, "ResultIndex"), "ResultIndex"),
            Quantity = ParseInt(Get(row, "Quantity"), "Quantity"),
            AddressMode = Get(row, "AddressMode").ToUpperInvariant(),
            PaymentMethod = Get(row, "PaymentMethod").ToUpperInvariant(),
            ExpectedPage = Get(row, "ExpectedPage").ToUpperInvariant()
        };
    }

    private static Dictionary<string, string> ReadRow(string sheetName, string testCaseId)
    {
        string filePath = ConfigReader.GetOutputPath(ConfigReader.Settings.ExcelPath);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Excel test-data file was not found: {filePath}");
        }

        using var workbook = new XLWorkbook(filePath);
        IXLWorksheet worksheet = workbook.Worksheet(sheetName);
        IXLRow headerRow = worksheet.FirstRowUsed()
            ?? throw new InvalidOperationException($"Sheet '{sheetName}' has no header row.");

        var headerMap = headerRow.CellsUsed()
            .ToDictionary(
                cell => cell.GetString().Trim(),
                cell => cell.Address.ColumnNumber,
                StringComparer.OrdinalIgnoreCase);

        if (!headerMap.TryGetValue("TestCaseId", out int idColumn))
        {
            throw new InvalidOperationException($"Sheet '{sheetName}' needs a TestCaseId column.");
        }

        foreach (IXLRow row in worksheet.RowsUsed().Skip(1))
        {
            string currentId = row.Cell(idColumn).GetString().Trim();
            if (!currentId.Equals(testCaseId, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            return headerMap.ToDictionary(
                pair => pair.Key,
                pair => row.Cell(pair.Value).GetFormattedString().Trim(),
                StringComparer.OrdinalIgnoreCase);
        }

        throw new KeyNotFoundException(
            $"TestCaseId '{testCaseId}' was not found in Excel sheet '{sheetName}'.");
    }

    private static string Get(IReadOnlyDictionary<string, string> row, string columnName)
    {
        if (!row.TryGetValue(columnName, out string? value))
        {
            throw new InvalidOperationException($"Required Excel column '{columnName}' was not found.");
        }

        return value.Trim();
    }

    private static int ParseInt(string value, string columnName)
    {
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
        {
            return number;
        }

        throw new InvalidOperationException(
            $"Excel column '{columnName}' must contain a whole number. Actual value: '{value}'.");
    }

    private static string ResolveSecretToken(string value)
    {
        if (!value.StartsWith("${", StringComparison.Ordinal) ||
            !value.EndsWith("}", StringComparison.Ordinal))
        {
            return value;
        }

        string variableName = value[2..^1];
        string? secret = Environment.GetEnvironmentVariable(variableName);

        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new InvalidOperationException(
                $"Environment variable '{variableName}' is not set. " +
                "Set it before running the valid-login or checkout scenario.");
        }

        return secret;
    }

    private static void SkipWhenDisabled(IReadOnlyDictionary<string, string> row, string testCaseId)
    {
        string runMode = Get(row, "RunMode");
        if (runMode.Equals("NO", StringComparison.OrdinalIgnoreCase))
        {
            Assert.Ignore($"Excel test case '{testCaseId}' has RunMode=NO.");
        }
    }
}
