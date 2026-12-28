using System.ComponentModel.DataAnnotations;
public class Pet
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Owner { get; set; } = "";
}