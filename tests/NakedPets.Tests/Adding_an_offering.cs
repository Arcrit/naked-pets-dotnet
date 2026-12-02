using NakedPets.Application;
using NakedPets.Domain;
using Xunit;

namespace NakedPets.Tests;

public class Adding_an_offering
{
    private readonly InMemoryServiceCatalog _catalog = new();
    private readonly AddOfferingUseCase _addOffering;
    private readonly AddOfferingCommand _fullGroomForSmallDogs =
        new("Full Groom", new OnlyDogSize(DogSize.Small), TimeSpan.FromMinutes(60), 45m);

    public Adding_an_offering() => _addOffering = new AddOfferingUseCase(_catalog);

    [Fact]
    public async Task The_groomer_receives_the_identity_of_the_offering_now_in_the_service_catalog()
    {
        // Act
        var outcome = await _addOffering.Execute(_fullGroomForSmallDogs);

        // Assert
        var added = Assert.IsType<OfferingAdded>(outcome.Value);
        var offering = Assert.Single(_catalog.Offerings);
        Assert.Equal(added.OfferingId, offering.Id);
        Assert.Equal("Full Groom", offering.Service.Name);
        Assert.Equal(new OnlyDogSize(DogSize.Small), offering.ApplicableSize.Value);
        Assert.Equal(TimeSpan.FromMinutes(60), offering.Duration.Length);
        Assert.Equal(45m, offering.Price.Amount);
    }

    [Fact]
    public async Task Two_identical_offerings_can_be_added_and_receive_different_identities()
    {
        // Arrange
        var command = _fullGroomForSmallDogs;

        // Act
        var firstOutcome = await _addOffering.Execute(command);
        var secondOutcome = await _addOffering.Execute(command);

        // Assert
        var firstAdded = Assert.IsType<OfferingAdded>(firstOutcome.Value);
        var secondAdded = Assert.IsType<OfferingAdded>(secondOutcome.Value);
        Assert.NotEqual(firstAdded.OfferingId, secondAdded.OfferingId);
        Assert.Equal(2, _catalog.Offerings.Count);
    }

    [Fact]
    public async Task Adding_an_offering_for_any_size_succeeds_and_returns_its_identity()
    {
        // Arrange
        var command = _fullGroomForSmallDogs with { ApplicableSize = new AnySize() };

        // Act
        var outcome = await _addOffering.Execute(command);

        // Assert
        var added = Assert.IsType<OfferingAdded>(outcome.Value);
        var offering = Assert.Single(_catalog.Offerings);
        Assert.Equal(added.OfferingId, offering.Id);
        Assert.IsType<AnySize>(offering.ApplicableSize.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task An_offering_without_a_service_is_refused(string blankService)
    {
        // Arrange
        var command = _fullGroomForSmallDogs with { Service = blankService };

        // Act
        var outcome = await _addOffering.Execute(command);

        // Assert
        var refused = Assert.IsType<OfferingRefused>(outcome.Value);
        Assert.Equal(OfferingRefusal.ServiceIsBlank, refused.Reason);
        Assert.Empty(_catalog.Offerings);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-15)]
    public async Task An_offering_that_takes_no_time_is_refused(int minutes)
    {
        // Arrange
        var command = _fullGroomForSmallDogs with { Duration = TimeSpan.FromMinutes(minutes) };

        // Act
        var outcome = await _addOffering.Execute(command);

        // Assert
        var refused = Assert.IsType<OfferingRefused>(outcome.Value);
        Assert.Equal(OfferingRefusal.DurationIsNotAboveZero, refused.Reason);
        Assert.Empty(_catalog.Offerings);
    }

    [Fact]
    public async Task An_offering_with_a_duration_that_is_not_a_whole_number_of_quarter_hours_is_refused()
    {
        // Arrange
        var command = _fullGroomForSmallDogs with { Duration = TimeSpan.FromMinutes(61) };

        // Act
        var outcome = await _addOffering.Execute(command);

        // Assert
        var refused = Assert.IsType<OfferingRefused>(outcome.Value);
        Assert.Equal(OfferingRefusal.DurationIsNotWholeNumberOfQuarterHours, refused.Reason);
        Assert.Empty(_catalog.Offerings);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task An_offering_with_a_price_that_is_not_positive_is_refused(int price)
    {
        // Arrange
        var command = _fullGroomForSmallDogs with { Price = price };

        // Act
        var outcome = await _addOffering.Execute(command);

        // Assert
        var refused = Assert.IsType<OfferingRefused>(outcome.Value);
        Assert.Equal(OfferingRefusal.PriceMustBePositive, refused.Reason);
        Assert.Empty(_catalog.Offerings);
    }
}
