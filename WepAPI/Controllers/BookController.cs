using Domain.DTOs.Author;
using Infrastructure.ApiResponse;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/books")]
public class BookController
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<Response<List<GetBooksDto>>> GetAll()
    {
        return await _bookService.GetItems();
    }

    [HttpGet("getByAuthor")]
    public async Task<Response<List<GetBooksByAuthorDto>>> GetAllByAuthor(string author)
    {
        return await _bookService.GetItemsByAuthor(author);
    }

    [HttpGet("getByGenre")]
    public async Task<Response<List<GetBooksByGenreDto>>> GetAllByGenre(string genre)
    {
        return await _bookService.GetItemsByGenre(genre);
    }
    
    [HttpGet("getRecentlyPublishedBooks")]
    public async Task<Response<List<GetRecentlyPublishedBooksDto>>> GetRecentlyPublishedBooks(int years)
    {
        return await _bookService.GetRecentlyPublishedBooks(years);
    }
    
    [HttpPost]
    public async Task<Response<string>> CreateItem([FromForm] AddBookDto dto)
    {
        return await _bookService.AddBook(dto);
    }

    [HttpPut("{id:int}")]
    public async Task<Response<string>> UpdateItem([FromRoute] int id, [FromForm] UpdateBookDto dto)
    {
        return await _bookService.UpdateBook(id, dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<Response<string>> DeleteItem(int id)
    {
        return await _bookService.DeleteBook(id);
    }
    
}