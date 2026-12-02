namespace NakedPets.Domain;

/// <summary>
/// The length of time an Offering reserves in the Groomer's day, including preparation and cleanup
/// for the next Dog.
/// </summary>
public sealed record Duration
{
    private static readonly TimeSpan QuarterHour = TimeSpan.FromMinutes(15);

    private Duration(TimeSpan length) => Length = length;

    public TimeSpan Length { get; }

    public static DurationCreation Create(TimeSpan length)
    {
        if (length <= TimeSpan.Zero)
        {
            return new DurationNotAboveZero();
        }

        if (length.Ticks % QuarterHour.Ticks != 0)
        {
            return new DurationNotWholeNumberOfQuarterHours();
        }

        return new Duration(length);
    }
}

public sealed record DurationNotAboveZero;

public sealed record DurationNotWholeNumberOfQuarterHours;

/// <summary>What creating a Duration gives: the Duration, or the rule it broke.</summary>
public union DurationCreation(Duration, DurationNotAboveZero, DurationNotWholeNumberOfQuarterHours);
