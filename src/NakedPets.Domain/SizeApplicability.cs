namespace NakedPets.Domain;

public sealed record AnySize;

public sealed record OnlyDogSize(DogSize DogSize);

/// <summary>Which dogs an Offering is for: dogs of any size, or only dogs of one Dog Size.</summary>
public union SizeApplicability(AnySize, OnlyDogSize);
