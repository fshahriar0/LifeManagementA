using LmaApp.ViewModels;

namespace LmaApp.Views;

public partial class NotesPage : ContentPage
{
    public NotesPage(NotesViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
