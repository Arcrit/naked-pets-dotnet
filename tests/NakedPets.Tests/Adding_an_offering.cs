using NakedPets.Application;
using NakedPets.Domain;
using Xunit;

namespace NakedPets.Tests;

public class Adding_an_offering
{
    private readonly InMemoryServiceCatalog _catalog = new();

    [Fact]
    public async Task The_groomer_receives_the_identity_of_the_offering_now_in_the_service_catalog()
    {
        // Arrange
        var addOffering = new AddOfferingUseCase(_catalog);
        var onlySmallDogs = new OnlyDogSize(DogSize.Small);
        var command = new AddOfferingCommand("Full Groom", onlySmallDogs, TimeSpan.FromMinutes(60), 45m);

        // Act
        var outcome = await addOffering.Execute(command);

        // Assert
        var added = Assert.IsType<OfferingAdded>(outcome.Value);
        var offering = Assert.Single(_catalog.Offerings);
        Assert.Equal(added.OfferingId, offering.Id);
        Assert.Equal("Full Groom", offering.Service);
        Assert.Equal(onlySmallDogs, offering.ApplicableSize.Value);
        Assert.Equal(TimeSpan.FromMinutes(60), offering.Duration);
        Assert.Equal(45m, offering.Price);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task An_offering_without_a_service_is_refused(string blankService)
    {
        // Arrange
        var addOffering = new AddOfferingUseCase(_catalog);
        var command = new AddOfferingCommand(
            blankService, new OnlyDogSize(DogSize.Small), TimeSpan.FromMinutes(60), 45m);

        // Act
        var outcome = await addOffering.Execute(command);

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
        var addOffering = new AddOfferingUseCase(_catalog);
        var command = new AddOfferingCommand(
            "Full Groom", new OnlyDogSize(DogSize.Small), TimeSpan.FromMinutes(minutes), 45m);

        // Act
        var outcome = await addOffering.Execute(command);

        // Assert
        var refused = Assert.IsType<OfferingRefused>(outcome.Value);
        Assert.Equal(OfferingRefusal.DurationIsNotAboveZero, refused.Reason);
        Assert.Empty(_catalog.Offerings);
    }
}
