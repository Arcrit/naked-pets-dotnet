using NakedPets.Domain;

namespace NakedPets.Application;

public sealed record AddOfferingCommand(
    string Service,
    ApplicableSize ApplicableSize,
    TimeSpan Duration,
    decimal Price);
