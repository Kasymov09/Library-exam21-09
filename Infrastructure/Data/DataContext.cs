using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class DataContext: DbContext
{
    public DataContext(DbContextOptions<DataContext> options): base(options) { }
    
    public DbSet<Book> Books {get; set;}
    public DbSet<Author> Authors {get; set;}
    public DbSet<Member> Members {get; set;}
    public DbSet<BorrowRecord> BorrowRecords {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
    
}