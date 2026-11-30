namespace NakedPets.Domain;

/// <summary>
/// One individually identified, bookable combination of service, dog size, duration, and price.
/// </summary>
public sealed class Offering
{
    private Offering(OfferingId id, string service, SizeApplicability appliesTo, TimeSpan duration, decimal price)
    {
        Id = id;
        Service = service;
        AppliesTo = appliesTo;
        Duration = duration;
        Price = price;
    }

    public OfferingId Id { get; }
    public string Service { get; }
    public SizeApplicability AppliesTo { get; }
    public TimeSpan Duration { get; }
    public decimal Price { get; }

    public static Offering Create(string service, SizeApplicability appliesTo, TimeSpan duration, decimal price) =>
        new(OfferingId.New(), service, appliesTo, duration, price);
}
