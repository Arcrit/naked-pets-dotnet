namespace NakedPets.Domain;

public sealed record AnySize;

public sealed record OnlyDogSize(DogSize DogSize);

/// <summary>
/// The dogs an Offering is for: those of one Dog Size, or dogs of any size.
/// </summary>
public union ApplicableSize(AnySize, OnlyDogSize);
