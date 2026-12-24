namespace Arinc424.Processing;

using Airspace;
using Building;

internal abstract class Wrap<R, S>(Supplement supp) : Scan<R, S>
    where R : Record424<S>, new()
    where S : Record424
{
    private readonly BuildInfo<R> info = new(supp);

    protected override Build<R> Build(Queue<Build<S>> subs, ref Queue<Diagnostic> diagnostics)
        => RecordBuilder<R, S>.Build(subs, info, ref diagnostics);
}

internal sealed class Sequence<R, S>(Supplement supp) : Wrap<R, S>(supp)
    where R : Record424<S>, new()
    where S : Record424, ISequenced
{
    protected override bool Trigger(S current, S next) => next.SeqNumber <= current.SeqNumber;
}

internal sealed class IdentityWrap<R, S>(Supplement supp) : Wrap<R, S>(supp)
    where R : Record424<S>, IIdentity, new()
    where S : Record424
{
    private readonly Range range = typeof(R).GetAttributeBy<IdAttribute>(supp)!.Range;

    protected override bool Trigger(S current, S next) => current.Source![range] != next.Source![range];
}

internal sealed class RestrictedWrap(Supplement supp)
    : Wrap<RestrictedSpace, Restricted>(supp)
{
    /**<summary>
    Range including <see cref="IIcao.Icao"/>, <see cref="Restricted.Type"/>
    and <see cref="RestrictedSpace.Identifier"/>.
    </summary>*/
    private readonly Range range = 6..19;

    protected override bool Trigger(Restricted current, Restricted next) => current.Source![range] != next.Source![range];
}
