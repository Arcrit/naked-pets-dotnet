namespace NakedPets.Domain;

public readonly record struct OfferingId(Guid Value)
{
    public static OfferingId New() => new(Guid.NewGuid());
}
