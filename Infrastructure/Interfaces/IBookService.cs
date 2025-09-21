using Domain.DTOs.Author;
using Infrastructure.ApiResponse;

namespace Infrastructure.Interfaces;

public interface IBookService
{
    Task<Response<List<GetBooksDto>>> GetItems();
    Task<Response<List<GetBooksByAuthorDto>>>  GetItemsByAuthor (string author);
    Task<Response<List<GetBooksByGenreDto>>>   GetItemsByGenre (string genre);
    Task<Response<List<GetRecentlyPublishedBooksDto>>> GetRecentlyPublishedBooks(int years);
    Task<Response<string>> AddBook(AddBookDto dto);
    Task<Response<string>> UpdateBook (int id, UpdateBookDto dto);
    Task<Response<string>> DeleteBook(int id);
}