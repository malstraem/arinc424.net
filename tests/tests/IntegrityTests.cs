namespace Arinc424.Tests;

/**<summary>
Checks runtime compilation integrity for all supplements.
</summary>*/
public class IntegrityTests
{
    [Test]
    [Arguments(Supplement.V18)]
    [Arguments(Supplement.V19)]
    [Arguments(Supplement.V20)]
    [Arguments(Supplement.V21)]
    [Arguments(Supplement.V22)]
    [Arguments(Supplement.V23)]
    public Meta424 CheckSupplements(Supplement supplement) => Meta424.Create(supplement);
}
