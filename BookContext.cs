using System;
using Microsoft.EntityFrameworkCore;

namespace BookApi;

public class BookContext : DbContext
{
    public BookContext(DbContextOptions<BookContext> options) : base(options) {}

    public DbSet<Book> Books { get; set; }
}
