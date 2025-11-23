using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using MBAApp.Views;
using Font = Microsoft.Maui.Font;
using Processes = MBAApp.Views.Processes;

namespace MBAApp
{
    public partial class AppShell : Shell
    {
        private User? _currentUser;

        public AppShell()
        {
            InitializeComponent();
            // Registro de rutas para navegación
            RegisterRoutes();
            InitializeUserData();
        }


        private void RegisterRoutes()
        {
            // Rutas principales (ya definidas en XAML con Route="...")
            // Solo necesitas registrar rutas adicionales que no están en el Shell

            // Páginas de detalle o modales
            //Routing.RegisterRoute("blindReceive/details", typeof(BlindReceiveDetailsPage));
            //Routing.RegisterRoute("rejections/details", typeof(RejectionDetailsPage));
            //Routing.RegisterRoute("location/scan", typeof(LocationScanPage));
            //Routing.RegisterRoute("relocation/scan", typeof(RelocationScanPage));

            //// Páginas de configuración
            //Routing.RegisterRoute("settings/about", typeof(AboutPage));
            //Routing.RegisterRoute("settings/preferences", typeof(PreferencesPage));

            //// Páginas de autenticación
            Routing.RegisterRoute("login", typeof(LoginPage));
            //Routing.RegisterRoute("register", typeof(RegisterPage));
            //Routing.RegisterRoute("forgotPassword", typeof(ForgotPasswordPage));

            // Rutas para navegación profunda
            Routing.RegisterRoute("dashboard", typeof(DashboardPage));
            Routing.RegisterRoute("blindReceive", typeof(Processes.Receipt.BlindReceivePage));
            Routing.RegisterRoute("blindReceive/details", typeof(Processes.Receipt.BlindReceiveDetailsPage));
            Routing.RegisterRoute("rejections", typeof(Processes.Rejections.RejectionsPage));
            Routing.RegisterRoute("location/scan", typeof(Processes.Locations.LocationPage));
            Routing.RegisterRoute("relocation/scan", typeof(Processes.Locations.RelocationPage));
            
            // Rutas de configuración
            Routing.RegisterRoute("settings/helper", typeof(AyudaPage));
            Routing.RegisterRoute("settings/preferences", typeof(SettingsPage));
            Routing.RegisterRoute("profile/edit", typeof(ProfilePage));
        }

        /// <summary>
        /// Muestra un Toast nativo en la pantalla
        /// </summary>
        /// <param name="message">Mensaje a mostrar</param>
        /// <param name="duration">Duración del toast (Short = 2s, Long = 3.5s)</param>
        /// <param name="fontSize">Tamaño de fuente (por defecto 14)</param>
        public static async Task DisplayToastAsync(
            string message,
            ToastDuration duration = ToastDuration.Short,
            double fontSize = 14)
        {
            var toast = Toast.Make(message, duration, fontSize);
            await toast.Show();
        }

        /// <summary>
        /// Inicializa los datos del usuario actual
        /// </summary>
        private async void InitializeUserData()
        {
            // Obtener usuario actual (desde servicio, preferences, etc.)
            _currentUser = await GetCurrentUserAsync();

            if (_currentUser != null)
            {
                // Actualizar header del Flyout
                UserNameLabel.Text = _currentUser.FullName;
                UserRoleLabel.Text = $"{GetRoleIcon(_currentUser.Role)} {_currentUser.RoleName}";

                // Configurar visibilidad del menú según rol
                ConfigureMenuByRole(_currentUser.Role);
            }

            // Actualizar versión de la app
            AppVersionLabel.Text = $"Versión {AppInfo.VersionString}";
        }

        /// <summary>
        /// Obtiene el usuario actual (ejemplo - implementa según tu lógica)
        /// </summary>
        private async Task<User?> GetCurrentUserAsync()
        {
            // Opción 1: Desde Preferences
            var userName = Preferences.Get("UserName", "Pedro Páramo");
            var userRole = Preferences.Get("UserRole", "Operator");

            // Opción 2: Desde servicio de autenticación
            // return await _authService.GetCurrentUserAsync();

            // Ejemplo temporal:
            return new User
            {
                Id = 1,
                FullName = userName,
                Role = ConvertStringToRole(userRole),
                RoleName = userRole,
                Email = "usuario@mba.com"
            };
        }

        /// <summary>
        /// Configura la visibilidad del menú según el rol del usuario
        /// </summary>
        private void ConfigureMenuByRole(UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin:
                    // Admin ve todo
                    InventorySection.IsVisible = true;
                    AdminSection.IsVisible = true;
                    break;

                case UserRole.Manager:
                    // Manager ve operaciones e inventario
                    InventorySection.IsVisible = true;
                    AdminSection.IsVisible = false;
                    break;

                case UserRole.Operator:
                    // Operador solo ve operaciones
                    InventorySection.IsVisible = false;
                    AdminSection.IsVisible = false;
                    break;

                default:
                    // Por defecto, solo operaciones
                    InventorySection.IsVisible = false;
                    AdminSection.IsVisible = false;
                    break;
            }
        }

        /// <summary>
        /// Obtiene el emoji según el rol
        /// </summary>
        private string GetRoleIcon(UserRole role)
        {
            return role switch
            {
                UserRole.Admin => "👑",
                UserRole.Manager => "👔",
                UserRole.Operator => "👤",
                UserRole.Viewer => "👁️",
                _ => "👤"
            };
        }

        /// <summary>
        /// Convierte string a UserRole enum
        /// </summary>
        private UserRole ConvertStringToRole(string role)
        {
            return role.ToLower() switch
            {
                "admin" or "administrador" => UserRole.Admin,
                "manager" or "gerente" => UserRole.Manager,
                "operator" or "operador" => UserRole.Operator,
                "viewer" or "visualizador" => UserRole.Viewer,
                _ => UserRole.Operator
            };
        }

        /// <summary>
        /// Muestra un Toast nativo
        /// </summary>
        public static async Task ExDisplayToastAsync(
            string message,
            ToastDuration duration = ToastDuration.Short,
            double fontSize = 14)
        {
            var toast = Toast.Make(message, duration, fontSize);
            await toast.Show();
        }

        /// <summary>
        /// Navega al perfil del usuario
        /// </summary>
        public async Task NavigateToProfileAsync()
        {
            await Current.GoToAsync("profile/edit");
        }
        

        /// <summary>
        /// Navega a la ayuda
        /// </summary>
        public async Task NavigateToHelpAsync()
        {
            await Current.GoToAsync("help");
        }

        /// <summary>
        /// Cierra sesión del usuario
        /// </summary>
        public async Task LogoutAsync()
        {
            bool confirm = await Current.DisplayAlert(
                "Cerrar Sesión",
                "¿Estás seguro que deseas cerrar sesión?",
                "Sí",
                "No");

            if (confirm)
            {
                // Limpiar datos de sesión
                Preferences.Clear();
                SecureStorage.RemoveAll();

                // Opcional: llamar al servicio de auth
                // await _authService.LogoutAsync();

                // Solución para CS0618: Usar Windows[0].Page en vez de MainPage
                await Shell.Current.GoToAsync("///login");
            }
        }

        // Cuando se presiona el item
        private async void OnMenuItemPressed(object sender, PointerEventArgs e)
        {
            if (sender is Border border)
            {
                // Animación de "press"
                await border.ScaleTo(0.96, 50, Easing.CubicOut);

                // Cambio temporal de color
                if (border.BindingContext is BaseShellItem shellItem && !shellItem.IsChecked)
                {
                    border.BackgroundColor = Color.FromArgb("#BBDEFB");
                }
            }
        }

        // Cuando se suelta el item
        private async void OnMenuItemReleased(object sender, PointerEventArgs e)
        {
            if (sender is Border border)
            {
                // Volver al tamaño normal
                await border.ScaleTo(1.0, 100, Easing.CubicOut);

                // Restaurar color si no está seleccionado
                await Task.Delay(150);
                if (border.BindingContext is BaseShellItem shellItem && !shellItem.IsChecked)
                {
                    border.BackgroundColor = Colors.White;
                }
            }
        }

    }

}

