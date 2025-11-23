using MBAApp.Views;

namespace MBAApp
{
    public partial class App : Application
    {
        private readonly IAuthenticationService _authService;
        private readonly INavigationService _navigationService;

        public App(IAuthenticationService authService, INavigationService navigationService)
        {
            InitializeComponent();

            // Establecer color de fondo desde el inicio
            UserAppTheme = AppTheme.Light;
            _authService = authService;
            _navigationService = navigationService;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Iniciar con la página Splash
            //var window = new Window(new NavigationPage(new AppShell())
            //{
            //    BarBackgroundColor = Colors.Transparent,
            //    BarTextColor = Colors.White
            //});            

            var shell = new AppShell();
            var window = new Window(shell);

            return window;
        }

        //protected override async void OnStart()
        //{
        //    base.OnStart();

        //    // Verificar si el usuario ya está autenticado
        //    bool isAuthenticated = await _authService.IsAuthenticatedAsync();

        //    if (isAuthenticated)
        //    {
        //        // Navegar al dashboard si ya tiene token
        //        await Shell.Current.GoToAsync("///dashboard");
        //    }
        //    else
        //    {
        //        // Ir a login
        //        await Shell.Current.GoToAsync("///login");
        //    }
        //}


    }
}