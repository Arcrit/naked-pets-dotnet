namespace NakedPets.Domain;

/// <summary>
/// The length of time an Offering reserves in the Groomer's day, including preparation and cleanup
/// for the next Dog.
/// </summary>
public sealed record Duration
{
    private Duration(TimeSpan length) => Length = length;

    public TimeSpan Length { get; }

    public static DurationCreation Create(TimeSpan length) =>
        length <= TimeSpan.Zero ? new DurationNotAboveZero() : new Duration(length);
}

public sealed record DurationNotAboveZero;

/// <summary>What creating a Duration gives: the Duration, or the fact that it is not above zero.</summary>
public union DurationCreation(Duration, DurationNotAboveZero);
