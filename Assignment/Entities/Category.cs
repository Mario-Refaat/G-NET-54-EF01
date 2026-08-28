namespace Assignment.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public bool IsActive { get; set; }

    // Navigation Property:
    public ICollection<Book> Books { get; set; } = [];
}