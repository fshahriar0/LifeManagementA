using LmaApp.Models;

namespace LmaApp.Interfaces;

public interface INoteService
{
    Task<List<Note>> GetNotesAsync();
    Task<Note?> GetNoteAsync(int id);
    Task<Note> AddNoteAsync(Note note);
    Task UpdateNoteAsync(Note note);
    Task DeleteNoteAsync(int id);
}
