namespace MauiAppEventos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Ativa a navegação entre páginas
        MainPage = new NavigationPage(new MauiAppEventos.Views.CadastroEventoPage());
    }
}
