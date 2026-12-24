using System.Reflection;
using System.Runtime.CompilerServices;

namespace Arinc424.Linking;

internal abstract class Relation(Type type)
{
#pragma warning disable CS8618
    protected Aggregation[] aggregations;
#pragma warning restore CS8618
    internal static Relation? Create(Type type, Supplement supp)
        => (Relation)typeof(Relation<>)
            .MakeGenericType(type)!
                .GetMethod(nameof(Create), BindingFlags.NonPublic | BindingFlags.Static, [typeof(Supplement)])!
                    .Invoke(null, [supp])!;

    internal void Aggregate(Builds builds)
    {
        foreach (var aggregation in aggregations)
            aggregation.Aggregate(builds[Type], builds[aggregation.Type]);
    }

    internal abstract void Link(Queue<Build> builds, Unique unique, Meta424 meta);

    internal Type Type { get; } = type;

    internal abstract Link[] Links { get; }
}

internal sealed class Relation<R>(Link<R>[] links) : Relation(typeof(R))
    where R : Record424
{
    private readonly Link<R>[] links = links;

    internal static Relation? Create(Supplement supp)
    {
        var type = typeof(R);

        var port = type.GetAttributeBy<PortAttribute>(supp);
        var icao = type.GetAttributeBy<IcaoAttribute>(supp);

        List<Link<R>> links = [];

        List<Aggregation> aggregation = [];

        foreach (var property in type.GetProperties())
        {
            if (property.PropertyType == typeof(Ground.Port) || property.PropertyType.IsSubclassOf(typeof(Ground.Port)))
            {
                port ??= property.GetCustomAttribute<PortAttribute>();
                links.Add(port!.GetLink<R>(supp, property, icao, null));
                continue;
            }

            var link = property.GetAttributeBy<LinkAttribute>(supp);

            if (link is not null)
            {
                links.Add(link.GetLink<R>(supp, property, icao, port));
            }
            else if (property.DeclaringType == type && property.GetCustomAttribute<ManyAttribute>() is not null)
            {
                aggregation.Add(Aggregation.Create(property));
            }
        }
        return links.Count == 0 && aggregation.Count == 0 ? null : new Relation<R>([.. links])
        {
            aggregations = [.. aggregation]
        };
    }

    internal override void Link(Queue<Build> builds, Unique unique, Meta424 meta)
    {
        Queue<Diagnostic> diagnostics = [];

        foreach (var build in Unsafe.As<Queue<Build<R>>>(builds)) /// guarantee by design
        {
            foreach (var link in links)
            {
                if (!link.TryLink(build.Record, unique, meta, out var diagnostic))
                    diagnostics.Enqueue(diagnostic);
            }

            if (diagnostics.Count != 0)
            {
                build.Diagnostics ??= [];
                build.Diagnostics.Pump(diagnostics);
            }
        }
    }

    internal override Link[] Links => links;
}
