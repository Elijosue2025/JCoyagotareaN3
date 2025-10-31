namespace JCoyagotareaN3
{
    public partial class MainPage : ContentPage
    {
        
    // Vectores de usuarios y contraseñas
    private string[] users = { "Carlos", "Ana", "Jose" };
    private string[] passwords = { "carlos123", "ana123", "jose123" };

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string usuarioIngresado = txtUsuario.Text?.Trim();
        string passwordIngresada = txtPassword.Text?.Trim();

        // Validar que los campos no estén vacíos
        if (string.IsNullOrWhiteSpace(usuarioIngresado) || 
            string.IsNullOrWhiteSpace(passwordIngresada))
        {
            lblMensaje.Text = "Por favor, complete todos los campos";
            lblMensaje.IsVisible = true;
            return;
        }

        // Buscar el usuario en el vector
        int indice = -1;
        for (int i = 0; i < users.Length; i++)
        {
            if (users[i].Equals(usuarioIngresado, StringComparison.OrdinalIgnoreCase))
            {
                indice = i;
                break;
            }
        }

        // Validar credenciales
        if (indice != -1 && passwords[indice] == passwordIngresada)
        {
            // Login exitoso
            lblMensaje.IsVisible = false;
            
            // Navegar a la página de bienvenida
            await Navigation.PushAsync(new WelcomePage(users[indice]));
            
            // Limpiar campos
            txtUsuario.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }
        else
        {
            // Login fallido
            lblMensaje.Text = "Usuario o contraseña incorrectos";
            lblMensaje.TextColor = Colors.Red;
            lblMensaje.IsVisible = true;
            txtPassword.Text = string.Empty;
        }
    }
    }
}
