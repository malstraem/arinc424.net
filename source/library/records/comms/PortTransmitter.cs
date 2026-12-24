namespace Arinc424.Comms;

using static Supplement;

/**<summary>
Fields of <c>Airport Communications</c> and <c>Heliport Communications</c>.
</summary>
<remarks>Used by <see cref="PortCommunication"/> like subsequence.</remarks>*/
[DebuggerDisplay($"{{{nameof(CallSign)},nq}}, {nameof(Type)} - {{{nameof(Type)}}}")]
public class PortTransmitter : Transmitter
{
    /**<summary>
    <c>Multi-Sector Indicator (MSEC IND)</c> character.
    </summary>
    <remarks>See section 5.286.</remarks>*/
    [Character(68, Start = V19)]
    public Bool IsMultiSector { get; set; }

    /**<summary>
    <c>Sectorization (SECTOR)</c> field.
    </summary>
    <remarks>See section 5.183.</remarks>*/
    [Field(63, 68, End = V18)]
    [Field(69, 74, Start = V19)]
    public Sectorization? Sectorization { get; set; }

    [Icao(84, 85, End = V18)]
    [Type(86, 87, End = V18)]
    [Polymorph(80, 83, End = V18)]

    [Icao(79, 80, Start = V19)]
    [Type(81, 82, Start = V19)]
    [Polymorph(75, 78, Start = V19)]
    public Fix? Facility { get; set; }

    /// <inheritdoc cref="Terms.DistanceLimitation"/>
    [Character(88, End = V18)]
    [Character(90, Start = V19)]
    public Terms.DistanceLimitation Limitation { get; set; }

    /**<summary>
    <c>Communications Distance (COMM DIST)</c> field.
    </summary>
    <value>Nautical miles.</value>
    <remarks>See section 5.188.</remarks>*/
    [Integer]
    [Field(89, 90, End = V18)]
    [Field(91, 92, Start = V19)]
    public int Distance { get; set; }

    /// <inheritdoc cref="Terms.PortCommUsages"/>
    [Field(27, 29, End = V18)]
    [Field(112, 114, Start = V19)]
    public Terms.PortCommUsages Usages { get; set; }
}
