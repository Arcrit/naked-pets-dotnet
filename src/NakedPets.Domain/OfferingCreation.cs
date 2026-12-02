namespace NakedPets.Domain;

/// <summary>The rule an Offering broke when it was refused.</summary>
public enum OfferingRefusal
{
    ServiceIsBlank,
    DurationIsNotAboveZero,
    DurationIsNotWholeNumberOfQuarterHours,
    PriceMustBePositive,
}

/// <summary>What creating an Offering gives: the Offering, or the rules it broke.</summary>
public union OfferingCreation(Offering, OfferingRefusal[]);
