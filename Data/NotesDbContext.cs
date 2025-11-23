using Microsoft.EntityFrameworkCore;
using LmaApp.Models;

namespace LmaApp.Data;

public class NotesDbContext : DbContext
{
    public NotesDbContext(DbContextOptions<NotesDbContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

    public DbSet<Note> Notes => Set<Note>();
}
