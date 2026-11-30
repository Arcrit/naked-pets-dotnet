using NakedPets.Domain;

namespace NakedPets.Application;

public sealed record AddOfferingCommand(
    string Service,
    SizeApplicability AppliesTo,
    TimeSpan Duration,
    decimal Price);
