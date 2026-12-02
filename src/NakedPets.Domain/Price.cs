namespace NakedPets.Domain;

/// <summary>The positive amount charged for an Offering.</summary>
public sealed record Price
{
    private Price(decimal amount) => Amount = amount;

    public decimal Amount { get; }

    public static PriceCreation Create(decimal amount) =>
        amount <= 0 ? new PriceMustBePositive() : new Price(amount);
}

public sealed record PriceMustBePositive;

/// <summary>What creating a Price gives: the Price, or the fact that it must be positive.</summary>
public union PriceCreation(Price, PriceMustBePositive);
