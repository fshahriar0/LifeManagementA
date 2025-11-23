namespace LmaApp;

public partial class App : Application
{
    public App(Views.NotesPage notesPage)
    {
        InitializeComponent();
        MainPage = new NavigationPage(notesPage);
    }
}
