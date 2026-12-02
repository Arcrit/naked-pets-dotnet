using NakedPets.Domain;

namespace NakedPets.Application;

public sealed record OfferingAdded(OfferingId OfferingId);

public sealed record OfferingRefused(IReadOnlyList<OfferingRefusal> Reasons);

public union AddOfferingOutcome(OfferingAdded, OfferingRefused);
