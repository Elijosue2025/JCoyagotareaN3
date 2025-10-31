namespace JCoyagotareaN3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Envolver MainPage en NavigationPage para permitir navegación
            MainPage = new NavigationPage(new MainPage())
            {
                BarTextColor = Colors.White
            };
        }

        
    }
}