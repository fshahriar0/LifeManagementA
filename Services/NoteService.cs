using Microsoft.EntityFrameworkCore;
using LmaApp.Data;
using LmaApp.Interfaces;
using LmaApp.Models;

namespace LmaApp.Services;

public class NoteService : INoteService
{
    private readonly NotesDbContext _db;

    public NoteService(NotesDbContext db)
    {
        _db = db;
    }

    public async Task<List<Note>> GetNotesAsync()
    {
        return await _db.Notes
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<Note?> GetNoteAsync(int id)
    {
        return await _db.Notes.FirstOrDefaultAsync(n => n.Id == id);
    }

    public async Task<Note> AddNoteAsync(Note note)
    {
        note.CreatedAt = DateTime.UtcNow;
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();
        return note;
    }

    public async Task UpdateNoteAsync(Note note)
    {
        note.UpdatedAt = DateTime.UtcNow;
        _db.Notes.Update(note);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteNoteAsync(int id)
    {
        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id);
        if (note is null) return;

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();
    }
}
