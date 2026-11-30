using NakedPets.Domain;

namespace NakedPets.Application;

/// <summary>Port: where the Offerings of the Service Catalog are kept.</summary>
public interface IServiceCatalog
{
    Task Add(Offering offering);
}
