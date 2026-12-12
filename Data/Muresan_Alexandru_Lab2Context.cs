using Microsoft.EntityFrameworkCore;
using Muresan_Alexandru_Lab2.Models;

public class Muresan_Alexandru_Lab2Context(DbContextOptions<Muresan_Alexandru_Lab2Context> options) : DbContext(options)
{
    public DbSet<Book> Book { get; set; } = default!;
    public DbSet<Publisher> Publisher { get; set; } = default!;
    public DbSet<Author> Author { get; set; } = default!;
    public DbSet<Category> Category { get; set; } = default!;
    public DbSet<Member> Member { get; set; } = default!;
    public DbSet<Borrowing> Borrowing { get; set; } = default!;
}
