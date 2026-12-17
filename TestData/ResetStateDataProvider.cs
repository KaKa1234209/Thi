using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Exam.De09.Models;

namespace SauceDemo.Exam.De09.TestData;

public static class ResetStateDataProvider
{
    public static IEnumerable<TestCaseData> GetCases()
    {
        var filePath = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "reset_state_cases.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"Không tìm thấy file dữ liệu kiểm thử: {filePath}", filePath);
        }

        var json = File.ReadAllText(filePath);
        var cases = JsonSerializer.Deserialize<List<ResetStateCase>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (cases is null || cases.Count < 6)
        {
            throw new InvalidOperationException(
                "reset_state_cases.json phải có ít nhất 6 kịch bản hợp lệ.");
        }

        foreach (var testCase in cases)
        {
            if (string.IsNullOrWhiteSpace(testCase.CaseName))
            {
                throw new InvalidOperationException(
                    "Mỗi kịch bản phải có CaseName.");
            }

            yield return new TestCaseData(testCase)
                .SetName(testCase.CaseName);
        }
    }
}
