namespace Assignment.Entities;

public class Author
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Biography { get; set; } = null!;

    public DateTime DateOfBirth { get; set; }

    // Navigation Property:
    public ICollection<Book> Books { get; set; } = [];

}