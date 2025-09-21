namespace Domain.DTOs.Author;

public class GetRecentlyPublishedBooksDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public DateTime PublishedDate { get; set; }
    public string AuthorName { get; set; }
}