namespace Arinc424.Airspace;

using Processing;

/**<summary>
<c>Controlled Airspace</c> primary record sequence.
</summary>
<remarks>Used by <see cref="ControlledSpace"/> like subsequence.</remarks>*/
[Pipe<Sequence<Controlled, BoundaryPoint>>]

[DebuggerDisplay($"{nameof(Class)} - {{{nameof(Class)},nq}}, {nameof(Type)} - {{{nameof(Type)}}}")]
public class Controlled : Volume
{
    /// <inheritdoc cref="Terms.AirspaceType"/>
    [Character(9)]
    public Terms.AirspaceType Type { get; set; }

    /**<summary>
    <c>Controlled Airspace Center (ARSP CNTR)</c> field.
    </summary>
    <remarks>See section 5.214.</remarks>*/
    [Type(15, 16), Polymorph(10, 14)]
    public IIdentity Center { get; set; }

    /**<summary>
    <c>Controlled Airspace Classification (ARSP CLASS)</c> character.
    </summary>
    <remarks>See section 5.215.</remarks>*/
    [Character(17)]
    public char Class { get; set; }

    /// <include file='Comments.xml' path="doc/member[@name='RNP']/*"/>
    [Field(79, 81), Performance]
    public float Performance { get; set; }
}
