using BookApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<BookContext>(options => 
    options.UseSqlite(builder.Configuration.GetConnectionString("BookDatabase")));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BookContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => "Welcome to .NET 8.0 Minimal API!");

app.MapGet("/books", async (BookContext db) =>
{
    return await db.Books.ToListAsync();
}).WithName("GetAllBooks").Produces<List<Book>>(StatusCodes.Status200OK);

app.MapGet("/books/{id}", async (int id, BookContext db) =>
{
    return await db.Books.FindAsync(id) is Book book
        ? Results.Ok(book)
        : Results.NotFound();
}).WithName("GetBookById").Produces<List<Book>>(StatusCodes.Status200OK).Produces(StatusCodes.Status404NotFound);

app.MapPost("/books", async (Book book, BookContext db) =>
{
    db.Books.Add(book);
    await db.SaveChangesAsync();
    return Results.Created($"/books/{book.Id}", book);
}).WithName("CreateProduct").Produces<Book>(StatusCodes.Status201Created);

app.MapPut("/books/{id}", async (int id, Book updatedBook, BookContext db) =>
{
    var book = await db.Books.FindAsync(id);
    if (book is null) return Results.NotFound();

    book.Title = updatedBook.Title;
    book.Author = updatedBook.Author;
    book.TotalPages = updatedBook.TotalPages;

    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("UpdateBook").Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound);

app.MapDelete("/books/{id}", async (int id, BookContext db) =>
{
    var book = await db.Books.FindAsync(id);
    if (book is null) return Results.NotFound();

    db.Books.Remove(book);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("DeleteBook").Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound);

app.Run();
