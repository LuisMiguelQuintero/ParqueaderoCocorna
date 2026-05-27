using System;
using System.Windows.Forms;
using ParqueaderoCocorna.Service;
using ParqueaderoCocorna.Exception;

namespace ParqueaderoCocorna.Presentation.Forms
{
    public class LoginForm : Form
    {
        private UserService _userService;
        private TextBox textEmail;
        private TextBox textPassword;
        public Domain.Entities.User LoggedInUser { get; private set; }

        public LoginForm(UserService userService)
        {
            _userService = userService;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Parqueadero Cocorna - Login";
            this.Width = 350;
            this.Height = 300;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Label Email
            var labelEmail = new Label();
            labelEmail.Text = "Email:";
            labelEmail.Location = new System.Drawing.Point(30, 30);
            labelEmail.AutoSize = true;

            // TextBox Email
            textEmail = new TextBox();
            textEmail.Location = new System.Drawing.Point(30, 60);
            textEmail.Width = 280;
            textEmail.Text = "operator@parking.com";

            // Label Password
            var labelPassword = new Label();
            labelPassword.Text = "Contraseña:";
            labelPassword.Location = new System.Drawing.Point(30, 100);
            labelPassword.AutoSize = true;

            // TextBox Password
            textPassword = new TextBox();
            textPassword.Location = new System.Drawing.Point(30, 130);
            textPassword.Width = 280;
            textPassword.UseSystemPasswordChar = true;
            textPassword.Text = "1234";

            // Button Login
            var btnLogin = new Button();
            btnLogin.Text = "Iniciar Sesión";
            btnLogin.Location = new System.Drawing.Point(30, 180);
            btnLogin.Width = 130;
            btnLogin.Click += BtnLogin_Click;

            // Button Exit
            var btnExit = new Button();
            btnExit.Text = "Salir";
            btnExit.Location = new System.Drawing.Point(180, 180);
            btnExit.Width = 130;
            btnExit.Click += (s, e) => this.Close();

            this.Controls.Add(labelEmail);
            this.Controls.Add(textEmail);
            this.Controls.Add(labelPassword);
            this.Controls.Add(textPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnExit);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string email = textEmail.Text;
                string password = textPassword.Text;

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Por favor ingresa email y contraseña", "Validación");
                    return;
                }

                var user = _userService.Login(email, password);
                LoggedInUser = user;

                MessageBox.Show($"¡Bienvenido {user.Name}!", "Login Exitoso");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (InvalidCredentialsException)
            {
                MessageBox.Show("Correo o contraseña incorrectos", "Error de Login");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }
    }
}