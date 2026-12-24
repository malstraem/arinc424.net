namespace Arinc424.Attributes;

using Building;

internal abstract class RecordAttribute : Attribute
{
    internal abstract RecordType GetType(Supplement supp);
}

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
internal sealed class RecordAttribute<R> : RecordAttribute
    where R : Record424
{
    internal override RecordType GetType(Supplement supp) => RecordType.Create<R>(supp);
}
