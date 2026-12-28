using System.ComponentModel.DataAnnotations;
public class Pet
{
    public int Id { get; private set; }
    public string Name { get; set; } = null!;
    public string Species { get; set; } = null!;

    public int OwnerId { get; private set; }          // foreign key
    public Client Owner { get; private set; } = null!; // navigation property

    // Voor Entity Framework
    private Pet() { }

    // Voor onszelf
    public Pet(string name, string species, Client owner)
    {
        ArgumentNullException.ThrowIfNull(owner);

        Name = name;
        Species = species;
        Owner = owner;
        OwnerId = owner.Id;
    }
}