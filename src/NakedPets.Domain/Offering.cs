namespace NakedPets.Domain;

/// <summary>
/// One individually identified, bookable combination of Service, Applicable Size, duration, and
/// price, which a Dog Owner picks when booking. It never changes in place; it is withdrawn and a
/// replacement is added.
/// </summary>
public sealed class Offering
{
    private Offering(OfferingId id, Service service, ApplicableSize applicableSize, TimeSpan duration, decimal price)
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
    public TimeSpan Duration { get; }
    public decimal Price { get; }

    public static OfferingCreation Create(
        string serviceName, ApplicableSize applicableSize, TimeSpan duration, decimal price)
    {
        if (Service.Create(serviceName) is not Service service)
        {
            return OfferingRefusal.ServiceIsBlank;
        }

        if (duration <= TimeSpan.Zero)
        {
            return OfferingRefusal.DurationIsNotAboveZero;
        }

        return new Offering(OfferingId.New(), service, applicableSize, duration, price);
    }
}
