namespace Arinc424.Comms;

using static Supplement;

[Continuous(Start = V19)]
public abstract class Communication<T> : Record424<T>
    where T : Transmitter
{
    /// <inheritdoc cref="Terms.CommClass"/>
    [Field(16, 19, Start = V19)]
    public Terms.CommClass Class { get; set; }
}
