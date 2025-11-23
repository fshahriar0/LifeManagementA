using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using LmaApp.Interfaces;
using LmaApp.Models;

namespace LmaApp.ViewModels;

public class NotesViewModel : INotifyPropertyChanged
{
    private readonly INoteService _noteService;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Note> Notes { get; } = new();

    private string _newTitle = string.Empty;
    public string NewTitle
    {
        get => _newTitle;
        set
        {
            if (_newTitle != value)
            {
                _newTitle = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NewTitle)));
            }
        }
    }

    private string _newContent = string.Empty;
    public string NewContent
    {
        get => _newContent;
        set
        {
            if (_newContent != value)
            {
                _newContent = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NewContent)));
            }
        }
    }

    public ICommand LoadNotesCommand { get; }
    public ICommand AddNoteCommand { get; }
    public ICommand DeleteNoteCommand { get; }

    public NotesViewModel(INoteService noteService)
    {
        _noteService = noteService;

        LoadNotesCommand = new Command(async () => await LoadNotesAsync());
        AddNoteCommand = new Command(async () => await AddNoteAsync());
        DeleteNoteCommand = new Command<Note>(async n => await DeleteNoteAsync(n));

        _ = LoadNotesAsync();
    }

    private async Task LoadNotesAsync()
    {
        Notes.Clear();
        var notes = await _noteService.GetNotesAsync();
        foreach (var n in notes)
            Notes.Add(n);
    }

    private async Task AddNoteAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle) && string.IsNullOrWhiteSpace(NewContent))
            return;

        var note = new Note
        {
            Title = NewTitle,
            Content = NewContent
        };

        await _noteService.AddNoteAsync(note);

        NewTitle = string.Empty;
        NewContent = string.Empty;

        await LoadNotesAsync();
    }

    private async Task DeleteNoteAsync(Note note)
    {
        await _noteService.DeleteNoteAsync(note.Id);
        await LoadNotesAsync();
    }
}
