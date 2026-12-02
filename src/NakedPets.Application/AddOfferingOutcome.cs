using NakedPets.Domain;

namespace NakedPets.Application;

public sealed record OfferingAdded(OfferingId OfferingId);

public sealed record OfferingRefused(OfferingRefusal Reason);

public union AddOfferingOutcome(OfferingAdded, OfferingRefused);
