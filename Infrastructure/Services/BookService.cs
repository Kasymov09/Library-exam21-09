using Domain.DTOs.Author;
using Domain.Entities;
using Infrastructure.ApiResponse;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class BookService : IBookService
{
    private readonly DataContext _context;

    public BookService(DataContext  dataContext)
    {
        _context = dataContext;
    }
    
    public async Task<Response<List<GetBooksDto>>> GetItems()
    {
        try
        {
            var items = await _context.Books
                .Select(book => new GetBooksDto()
                {
                    Id = book.Id,
                    AuthorId = book.AuthorId,
                    Genre = book.Genre,
                    Title = book.Title
                }).ToListAsync();
            return Response<List<GetBooksDto>>.Ok(items);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    public async Task<Response<List<GetBooksByAuthorDto>>> GetItemsByAuthor(string author)
    {
        try
        {
            //validations
        if (string.IsNullOrEmpty(author.ToLower()))
            return Response<List<GetBooksByAuthorDto>>.Fail(404, "Author name is required");
        
        if(author.Length > 50)
            return Response<List<GetBooksByAuthorDto>>.Fail(404, "Invalid length of Author name");
        //////////////

        var items = await _context.Books
            .Where(b => b.Author.Name.ToLower() == author.ToLower())
            .Select(booksByAuthors => new GetBooksByAuthorDto()
            {
                Id = booksByAuthors.Id,
                Genre = booksByAuthors.Genre,
                Title = booksByAuthors.Title,
                PublishedDate = booksByAuthors.PublishedDate,
                AuthorName = booksByAuthors.Author.Name
            })
            .ToListAsync();
        
        return Response<List<GetBooksByAuthorDto>>.Ok(items);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    public async Task<Response<List<GetBooksByGenreDto>>> GetItemsByGenre(string genre)
    {
        try
        {
            //validations
        if (string.IsNullOrEmpty(genre.ToLower()))
            return Response<List<GetBooksByGenreDto>>.Fail(404, "genre is required");
        
        if(genre.Length > 50)
            return Response<List<GetBooksByGenreDto>>.Fail(404, "Invalid length of genre");
        
        
        var exists = await _context.Books
            .AnyAsync(b=> b.Genre == genre.ToLower().Trim());
        
        if(!exists)
            return Response<List<GetBooksByGenreDto>>.Fail(404, "Not such genre");
        ///////////
        
        var items = await _context.Books
            .Where(b => b.Genre == genre.ToLower().Trim())
            .Select(booksByGenres => new GetBooksByGenreDto()
            {
                Id = booksByGenres.Id,
                AuthorName = booksByGenres.Author.Name,
                PublishedDate = booksByGenres.PublishedDate,
                Title = booksByGenres.Title
            }).ToListAsync();
        
        return Response<List<GetBooksByGenreDto>>.Ok(items);
        }
        
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    public async Task<Response<List<GetRecentlyPublishedBooksDto>>> GetRecentlyPublishedBooks(int years)
    {
        try
        {
            //validations
            if (years >= 0)
                return Response<List<GetRecentlyPublishedBooksDto>>.Fail(404, "invalid number of years");
            ////////////
            var cutoffDate = DateTime.UtcNow.AddYears(-years);

            var items = await _context.Books
                .Where(b => b.PublishedDate >= cutoffDate)
                .Select(b => new GetRecentlyPublishedBooksDto()
                {
                    Id = b.Id,
                    AuthorName = b.Author.Name,
                    Genre = b.Genre,
                    Title = b.Title,
                    PublishedDate = b.PublishedDate
                })
                .ToListAsync();

            return Response<List<GetRecentlyPublishedBooksDto>>.Ok(items);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        

    }

    public async Task<Response<string>> AddBook(AddBookDto dto)
    {
        try
        {
            //validations
            if (string.IsNullOrWhiteSpace(dto.Title))
                return Response<string>.Fail(404, "Title is required") ;
            
            if (string.IsNullOrWhiteSpace(dto.Genre))
                return Response<string>.Fail(404, "Genre is required") ;
            
            if (dto.Title.Length > 255)
                return Response<string>.Fail(404, "Title is too long") ;
            
            var exists = await _context.Books
                .AnyAsync(c=> c.Title.ToLower() == dto.Title.ToLower().Trim());
            if (exists)
                return Response<string>.Fail(404,$"Title '{dto.Title}' already exists.");
            ///////////

            var newBook = new Book()
            {
                Title = dto.Title,
                Genre = dto.Genre,
                PublishedDate = dto.PublishedDate,
                AuthorId = dto.AuthorId,
            };
            
            await _context.Books.AddAsync(newBook);
            await _context.SaveChangesAsync();
            
            return Response<string>.Passed("Book added");
        }
        
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    public async Task<Response<string>> UpdateBook(int id, UpdateBookDto dto)
    {
        try
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return Response<string>.Fail(404, "book not found.");
        
            if (string.IsNullOrWhiteSpace(dto.Title))
                return Response<string>.Fail(404,"Title is required");
        
            if (dto.Title.Length > 255)
                return Response<string>.Fail(404,"book name is too long.");
            
            var exists = await _context.Books
                .AnyAsync(c=> c.Title.ToLower() == dto.Title.ToLower().Trim());
            if (!exists)
                return Response<string>.Fail(404,$"book '{dto.Title}' already exists.");
            
            bool noChanges = book.Title.ToLower() == dto.Title.ToLower().Trim() &&
                             book.AuthorId == dto.AuthorId &&
                             book.Genre.ToLower() == dto.Genre.ToLower().Trim() &&
                             book.PublishedDate == dto.PublishedDate; 
            if (noChanges)
                return Response<string>.Fail(404,"No changes were made.");
            
            book.Title = dto.Title.Trim();
            book.AuthorId = dto.AuthorId;
            book.Genre = dto.Genre.Trim();
            book.PublishedDate = dto.PublishedDate;
            
            await _context.SaveChangesAsync();
            
            return Response<string>.Passed("book updated successfully.");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    public async Task<Response<string>> DeleteBook(int id)
    {
        try
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) 
                return Response<string>.Fail(404, "book not found.");
            
            return Response<string>.Passed("Deleted");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }
}