namespace Domain.DTOs.Author;

public class GetBooksByGenreDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public DateTime PublishedDate { get; set; }
    public string AuthorName { get; set; }
}