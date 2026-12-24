using System.Collections;
using System.Text.Json;

namespace Arinc424.Tests;

public class RecordRegressionTests : BaseTests
{
    [Test]
    [Skip("manual")]
    [Arguments("faa-24.12.26", Supplement.V18)]
    [Arguments("supplement-18", Supplement.V18)]
    public void MakeRegression(string file, Supplement supp)
    {
        Dictionary<string, int> counts = [];

        Dictionary<string, string[]> invalid = []; /// source string <-> type names of diagnostics

        string[] strings = File.ReadAllLines($"{Cases}{file}");

        var data = Data424.Create(meta[supp], strings, out string[] _, out var inv);

        foreach (var (record, diagnostics) in inv)
            invalid[record.Source!] = diagnostics.Select(x => x.GetType().FullName).ToArray()!;

        foreach (var property in typeof(Data424).GetProperties().Where(x => x.PropertyType.IsArray))
            counts.Add(property.Name, ((Array)property.GetValue(data)!).Length);

        Regression regression = new() { Invalid = invalid, Counts = counts };

        File.WriteAllText($"{Regressions}{file}.json", JsonSerializer.Serialize(regression, options));
    }

    [Test]
    [Arguments("faa-24.12.26", Supplement.V18)]
    [Arguments("supplement-18", Supplement.V18)]
    public async Task CheckRegression(string file, Supplement supp)
    {
        string[] strings = File.ReadAllLines($"{Cases}{file}");

        var data = Data424.Create(meta[supp], strings, out var skipped, out var invalid);

        var regression = JsonSerializer.Deserialize<Regression>(File.ReadAllText($"{Regressions}{file}.json"), options)!;

        using var assert = Assert.Multiple();

        foreach (var (propertyName, expected) in regression.Counts)
        {
            int count = ((ICollection)typeof(Data424).GetProperty(propertyName)!.GetValue(data)!).Count;

            if (count != expected)
                Assert.Fail($"'{propertyName}' regression - expected: {expected}, actual: {count}");
        }

        foreach (var (record, diagnostics) in invalid)
        {
            if (!regression.Invalid.TryGetValue(record.Source!, out string[]? expected))
                Assert.Fail($"'{file}' regression - source '{record.Source!}' is not found.");

            if (diagnostics.Length != expected!.Length)
                Assert.Fail($"'{file}' regression - diagnostics count is not equal to previous.");
        }
    }
}
