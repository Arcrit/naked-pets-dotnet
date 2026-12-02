namespace NakedPets.Domain;

/// <summary>
/// One individually identified, bookable combination of Service, Applicable Size, Duration, and
/// price, which a Dog Owner picks when booking. It never changes in place; it is withdrawn and a
/// replacement is added.
/// </summary>
public sealed class Offering
{
    private Offering(OfferingId id, Service service, ApplicableSize applicableSize, Duration duration, Price price)
    {
        Id = id;
        Service = service;
        ApplicableSize = applicableSize;
        Duration = duration;
        Price = price;
    }

    public OfferingId Id { get; }
    public Service Service { get; }
    public ApplicableSize ApplicableSize { get; }
    public Duration Duration { get; }
    public Price Price { get; }

    public static OfferingCreation Create(
        string serviceName, ApplicableSize applicableSize, TimeSpan length, decimal price)
    {
        var serviceCreation = NakedPets.Domain.Service.Create(serviceName);
        var durationCreation = Duration.Create(length);
        var priceCreation = Price.Create(price);
        var refusals = new List<OfferingRefusal>();

        if (serviceCreation is not NakedPets.Domain.Service)
        {
            refusals.Add(OfferingRefusal.ServiceIsBlank);
        }

        switch (durationCreation)
        {
            case DurationNotAboveZero:
                refusals.Add(OfferingRefusal.DurationIsNotAboveZero);
                break;
            case DurationNotWholeNumberOfQuarterHours:
                refusals.Add(OfferingRefusal.DurationIsNotWholeNumberOfQuarterHours);
                break;
        }

        if (priceCreation is PriceMustBePositive)
        {
            refusals.Add(OfferingRefusal.PriceMustBePositive);
        }

        if (serviceCreation is NakedPets.Domain.Service service
            && durationCreation is Duration duration
            && priceCreation is Price validPrice)
        {
            return new Offering(OfferingId.New(), service, applicableSize, duration, validPrice);
        }

        return refusals.ToArray();
    }
}
