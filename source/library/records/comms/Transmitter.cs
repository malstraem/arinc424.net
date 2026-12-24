namespace Arinc424.Comms;

using static Supplement;

public abstract class Transmitter : Geo, ISequenced
{
    [Field(20, 21, Start = V19), Integer]
    public int SeqNumber { get; set; }

    /// <inheritdoc cref="CommType"/>
    [Field<AirwayTransmitter>(44, 46, End = V18)]
    [Field<PortTransmitter>(14, 16, End = V18)]

    [Field(23, 25, Start = V19)]
    public CommType Type { get; set; }

    /// <inheritdoc cref="Arinc424.Frequency"/>
    [Field<AirwayTransmitter>(47, 55, End = V18)]
    [Field<PortTransmitter>(17, 25, End = V18)]

    [Field(26, 40, Start = V19)]
    public Frequency Frequency { get; set; }

    /// <summary><c>Radar (RADAR)</c> character.</summary>
    /// <remarks>See section 5.102.</remarks>
    [Character<AirwayTransmitter>(60, End = V18)]
    [Character<PortTransmitter>(30, End = V18)]

    [Character(41, Start = V19)]

    [Transform<RadarAvailabilityConverter, Bool>]
    public Bool IsRadarAvailable { get; set; }

    /// <summary><c>H24 Indicator (H24)</c> character.</summary>
    /// <remarks>See section 5.181.</remarks>
    [Character<AirwayTransmitter>(92, End = V18)]
    [Character<PortTransmitter>(62, End = V18)]

    [Character(42, Start = V19)]
    public Bool IsWholeDay { get; set; }

    /// <summary><c>Call Sign (CALL SIGN)</c> field.</summary>
    /// <remarks>See section 5.105.</remarks>
    [Field<PortTransmitter>(99, 123, End = V18)]

    [Field(43, 67, Start = V19)]
    public string? CallSign { get; set; }

    /// <inheritdoc cref="Arinc424.AltitudeDescription"/>
    [Character<PortTransmitter>(69, End = V18)]
    [Character<AirwayTransmitter>(93, End = V18)]

    [Character<PortTransmitter>(83, Start = V19)]
    [Character<AirwayTransmitter>(117, Start = V19)]
    public AltitudeDescription AltitudeDescription { get; set; }

    /**<summary>
    <c>Communication Altitude (COMM ALTITUDE)</c> field.
    </summary>
    <value>Feet.</value>
    <remarks>See section 5.184.</remarks>*/
    [Field<PortTransmitter>(70, 74, End = V18)]
    [Field<AirwayTransmitter>(94, 98, End = V18)]

    [Field<PortTransmitter>(84, 86, Start = V19)]
    [Field<AirwayTransmitter>(118, 120, Start = V19)]

    [Decode<CommAltitudeConverter, Altitude>(Start = V19)]
    public Altitude Altitude { get; set; }

    /// <inheritdoc cref="Altitude"/>
    [Field<PortTransmitter>(75, 79, End = V18)]
    [Field<AirwayTransmitter>(99, 103, End = V18)]

    [Field<PortTransmitter>(87, 89, Start = V19)]
    [Field<AirwayTransmitter>(121, 123, Start = V19)]

    [Decode<CommAltitudeConverter, Altitude>(Start = V19)]
    public Altitude Altitude2 { get; set; }

    /// <inheritdoc cref="Terms.Modulation"/>
    [Character<AirwayTransmitter>(61, End = V18)]
    [Character<PortTransmitter>(31, End = V18)]

    [Character(115, Start = V19)]
    public Terms.Modulation Modulation { get; set; }

    /// <inheritdoc cref="Terms.Emission"/>
    [Character<AirwayTransmitter>(62, End = V18)]
    [Character<PortTransmitter>(32, End = V18)]

    [Character(116, Start = V19)]
    public Terms.Emission Emission { get; set; }
}
