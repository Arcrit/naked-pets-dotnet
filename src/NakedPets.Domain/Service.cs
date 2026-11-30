namespace NakedPets.Domain;

/// <summary>
/// A kind of grooming work the studio performs, known by its name, such as Bath &amp; Brush, Full
/// Groom, or Nail Trim.
/// </summary>
public sealed record Service
{
    private Service(string name) => Name = name;

    public string Name { get; }

    public static ServiceCreation Create(string name) =>
        string.IsNullOrWhiteSpace(name) ? new ServiceWithoutName() : new Service(name);
}

public sealed record ServiceWithoutName;

/// <summary>What creating a Service gives: the Service, or the fact that it has no name.</summary>
public union ServiceCreation(Service, ServiceWithoutName);
