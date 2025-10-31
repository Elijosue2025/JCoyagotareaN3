namespace JCoyagotareaN3;

public partial class WelcomePage : ContentPage
{
    public WelcomePage(string nombreUsuario)
    {
        InitializeComponent();

        // Mostrar el nombre del usuario
        lblUsuario.Text = nombreUsuario;
    }

    private async void OnCerrarSesionClicked(object sender, EventArgs e)
    {
        // Volver a la página de login
        await Navigation.PopAsync();
    }
}