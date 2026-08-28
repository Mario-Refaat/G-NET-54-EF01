namespace Assignment.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string ISBN { get; set; }
    public decimal Price { get; set; }
    public int Pages { get; set; }
    public int PublishedYear { get; set; }
    public bool IsInStock { get; set; }

    // Foreign keys
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }

    // Navigation properties
    public Author Author { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
