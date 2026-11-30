using NakedPets.Domain;

namespace NakedPets.Application;

/// <summary>Use case: the Groomer adds an Offering to the Service Catalog.</summary>
public sealed class AddOfferingUseCase(IServiceCatalog catalog)
{
    public async Task<AddOfferingOutcome> Execute(AddOfferingCommand command)
    {
        var offering = Offering.Create(command.Service, command.ApplicableSize, command.Duration, command.Price);
        await catalog.Add(offering);
        return new OfferingAdded(offering.Id);
    }
}
