using NakedPets.Domain;

namespace NakedPets.Application;

/// <summary>Use case: the Groomer adds an Offering to the Service Catalog.</summary>
public sealed class AddOfferingUseCase(IServiceCatalog catalog)
{
    public async Task<AddOfferingOutcome> Execute(AddOfferingCommand command)
    {
        var creation = Offering.Create(command.Service, command.ApplicableSize, command.Duration, command.Price);

        return creation switch
        {
            Offering offering => await AddToCatalog(offering),
            OfferingRefusal[] refusals => new OfferingRefused(refusals),
        };
    }

    private async Task<OfferingAdded> AddToCatalog(Offering offering)
    {
        await catalog.Add(offering);
        return new OfferingAdded(offering.Id);
    }
}
