using NakedPets.Application;
using NakedPets.Domain;

namespace NakedPets.Tests;

/// <summary>Stand-in for the Service Catalog store. It lives in test code only.</summary>
public sealed class InMemoryServiceCatalog : IServiceCatalog
{
    private readonly List<Offering> _offerings = [];

    public IReadOnlyList<Offering> Offerings => _offerings;

    public Task Add(Offering offering)
    {
        _offerings.Add(offering);
        return Task.CompletedTask;
    }
}
