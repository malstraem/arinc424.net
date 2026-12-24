namespace Arinc424.Attributes;

using Processing;

internal abstract class PipeAttribute : SupplementAttribute
{
    internal abstract IPipeline GetPipeline(Supplement supp);
}

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
internal sealed class PipeAttribute<P> : PipeAttribute
    where P : IPipeline
{
    internal override IPipeline GetPipeline(Supplement supp)
    {
        var type = typeof(P);

        var constructor = typeof(P).GetConstructor([typeof(Supplement)]);

        /// guarantee by design
        return (IPipeline)(constructor is null
            ? type.GetConstructor([])!.Invoke(null)
            : constructor.Invoke([supp]));
    }
}
