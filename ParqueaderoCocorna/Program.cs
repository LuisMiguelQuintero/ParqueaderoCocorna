using System;
using System.Windows.Forms;
using ParqueaderoCocorna.Configuration;
using ParqueaderoCocorna.Repository;
using ParqueaderoCocorna.Service;
using ParqueaderoCocorna.Presentation.Forms;

namespace ParqueaderoCocorna
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Inicializar conexión a BD PRIMERO (Singleton)
                var dbConnection = DatabaseConnection.Instance;
                System.Diagnostics.Debug.WriteLine("Conexión a BD inicializada");

                // Pequeño delay para asegurar que la conexión está lista
                System.Threading.Thread.Sleep(500);

                // Crear repositorios
                IRegistryRepository registryRepository = new RegistryRepository();
                IUserRepository userRepository = new UserRepository();
                ITariffRepository tariffRepository = new TariffRepository();
                IReportRepository reportRepository = new ReportRepository();

                // Crear servicios
                var userService = new UserService(userRepository);
                var registryService = new RegistryService(registryRepository);
                var tariffService = new TariffService(tariffRepository);
                var paymentService = new PaymentService(registryRepository, tariffService);
                var reportService = new ReportService(reportRepository, registryRepository);

                // Mostrar formulario de login
                var loginForm = new LoginForm(userService);

                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Si login fue exitoso, mostrar dashboard
                    var dashboardForm = new DashboardForm(
                        registryService,
                        tariffService,
                        paymentService,
                        reportService,
                        loginForm.LoggedInUser);

                    Application.Run(dashboardForm);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    $"Error: {ex.Message}\n\n" +
                    $"Stack: {ex.StackTrace}",
                    "Error de Inicialización",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}