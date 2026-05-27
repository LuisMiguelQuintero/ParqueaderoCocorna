using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ParqueaderoCocorna.Service;
using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;

namespace ParqueaderoCocorna.Presentation.Forms
{
    public class RegistrarEntradaForm : Form
    {
        private RegistryService _registryService;
        private Label labelVehiculosActivos;
        private TextBox textPlaca;
        private ComboBox comboTipoVehiculo;
        private Panel panelVehiculosList;
        private Button btnRegistrar;

        public RegistrarEntradaForm(RegistryService registryService)
        {
            _registryService = registryService;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Parqueadero Cocorna";
            this.Width = 1000;
            this.Height = 750;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // ============ HEADER ============
            var panelHeader = new Panel();
            panelHeader.BackColor = Color.White;
            panelHeader.Height = 70;
            panelHeader.Dock = DockStyle.Top;
            panelHeader.BorderStyle = BorderStyle.FixedSingle;

            var logoLabel = new Label();
            logoLabel.Text = "🅿 Parqueadero Cocorna";
            logoLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            logoLabel.ForeColor = Color.FromArgb(25, 45, 85);
            logoLabel.Location = new Point(30, 15);
            logoLabel.AutoSize = true;

            var btnVolver = new Button();
            btnVolver.Text = "🏠 Inicio";
            btnVolver.Location = new Point(800, 18);
            btnVolver.Width = 80;
            btnVolver.Height = 35;
            btnVolver.BackColor = Color.FromArgb(240, 242, 245);
            btnVolver.ForeColor = Color.FromArgb(25, 45, 85);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Arial", 9);
            btnVolver.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            var btnLogout = new Button();
            btnLogout.Text = "Cerrar Sesión";
            btnLogout.Location = new Point(890, 18);
            btnLogout.Width = 90;
            btnLogout.Height = 35;
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Arial", 9);
            btnLogout.Click += (s, e) => Application.Exit();

            panelHeader.Controls.Add(logoLabel);
            panelHeader.Controls.Add(btnVolver);
            panelHeader.Controls.Add(btnLogout);

            // ============ CONTENIDO PRINCIPAL ============
            var panelContent = new Panel();
            panelContent.Dock = DockStyle.Fill;
            panelContent.AutoScroll = true;

            // Título
            var labelTitle = new Label();
            labelTitle.Text = "Registrar Entrada";
            labelTitle.Font = new Font("Arial", 24, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(40, 40, 40);
            labelTitle.Location = new Point(30, 20);
            labelTitle.AutoSize = true;
            panelContent.Controls.Add(labelTitle);

            var labelSubtitle = new Label();
            labelSubtitle.Text = "Regestre el ingreso de un vehículo al parqueadero";
            labelSubtitle.Font = new Font("Arial", 11);
            labelSubtitle.ForeColor = Color.FromArgb(120, 120, 120);
            labelSubtitle.Location = new Point(30, 55);
            labelSubtitle.AutoSize = true;
            panelContent.Controls.Add(labelSubtitle);

            // ============ PANEL IZQUIERDO: FORMULARIO ============
            var panelForm = new Panel();
            panelForm.Location = new Point(30, 100);
            panelForm.Size = new Size(500, 550);
            panelForm.BackColor = Color.White;
            panelForm.BorderStyle = BorderStyle.FixedSingle;

            // Card "Nuevo Ingreso"
            var panelCard = new Panel();
            panelCard.BackColor = Color.FromArgb(232, 245, 233);
            panelCard.Height = 70;
            panelCard.Dock = DockStyle.Top;

            var iconLabel = new Label();
            iconLabel.Text = "→";
            iconLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            iconLabel.ForeColor = Color.FromArgb(76, 175, 80);
            iconLabel.Location = new Point(15, 10);
            iconLabel.Size = new Size(50, 50);
            iconLabel.TextAlign = ContentAlignment.MiddleCenter;

            var titleCard = new Label();
            titleCard.Text = "Nuevo Ingreso";
            titleCard.Font = new Font("Arial", 12, FontStyle.Bold);
            titleCard.ForeColor = Color.FromArgb(40, 40, 40);
            titleCard.Location = new Point(75, 12);
            titleCard.AutoSize = true;

            var descCard = new Label();
            descCard.Text = "Complete los datos del vehículo";
            descCard.Font = new Font("Arial", 10);
            descCard.ForeColor = Color.FromArgb(120, 120, 120);
            descCard.Location = new Point(75, 38);
            descCard.AutoSize = true;

            panelCard.Controls.Add(iconLabel);
            panelCard.Controls.Add(titleCard);
            panelCard.Controls.Add(descCard);
            panelForm.Controls.Add(panelCard);

            // Línea separadora
            var separator = new Label();
            separator.BorderStyle = BorderStyle.Fixed3D;
            separator.Height = 1;
            separator.Location = new Point(0, 70);
            separator.Dock = DockStyle.Top;
            panelForm.Controls.Add(separator);

            // Formulario
            var panelFields = new Panel();
            panelFields.Location = new Point(20, 90);
            panelFields.Size = new Size(460, 350);

            // Campo Placa
            var labelPlaca = new Label();
            labelPlaca.Text = "Placa del Vehículo";
            labelPlaca.Font = new Font("Arial", 10, FontStyle.Bold);
            labelPlaca.ForeColor = Color.FromArgb(40, 40, 40);
            labelPlaca.Location = new Point(0, 0);
            labelPlaca.AutoSize = true;

            textPlaca = new TextBox();
            textPlaca.PlaceholderText = "Ej: ABC123";
            textPlaca.Font = new Font("Arial", 10);
            textPlaca.Location = new Point(0, 25);
            textPlaca.Width = 460;
            textPlaca.Height = 40;
            textPlaca.BorderStyle = BorderStyle.FixedSingle;

            // Campo Tipo de Vehículo
            var labelTipo = new Label();
            labelTipo.Text = "Tipo de Vehículo";
            labelTipo.Font = new Font("Arial", 10, FontStyle.Bold);
            labelTipo.ForeColor = Color.FromArgb(40, 40, 40);
            labelTipo.Location = new Point(0, 80);
            labelTipo.AutoSize = true;

            comboTipoVehiculo = new ComboBox();
            comboTipoVehiculo.Items.AddRange(new string[] { "Moto", "Carro", "Bus" });
            comboTipoVehiculo.SelectedIndex = 1;
            comboTipoVehiculo.Font = new Font("Arial", 10);
            comboTipoVehiculo.Location = new Point(0, 105);
            comboTipoVehiculo.Width = 460;
            comboTipoVehiculo.Height = 40;
            comboTipoVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;

            // Botón Registrar
            btnRegistrar = new Button();
            btnRegistrar.Text = "⊕ Registrar Entrada";
            btnRegistrar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.BackColor = Color.FromArgb(76, 175, 80);
            btnRegistrar.Location = new Point(0, 170);
            btnRegistrar.Width = 460;
            btnRegistrar.Height = 50;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.Click += BtnRegistrar_Click;

            panelFields.Controls.Add(labelPlaca);
            panelFields.Controls.Add(textPlaca);
            panelFields.Controls.Add(labelTipo);
            panelFields.Controls.Add(comboTipoVehiculo);
            panelFields.Controls.Add(btnRegistrar);

            panelForm.Controls.Add(panelFields);

            panelContent.Controls.Add(panelForm);

            // ============ PANEL DERECHO: VEHÍCULOS ACTIVOS ============
            var panelRight = new Panel();
            panelRight.Location = new Point(550, 100);
            panelRight.Size = new Size(400, 550);
            panelRight.BackColor = Color.White;
            panelRight.BorderStyle = BorderStyle.FixedSingle;

            var labelActivos = new Label();
            labelActivos.Text = "Vehículos en el Parqueadero";
            labelActivos.Font = new Font("Arial", 12, FontStyle.Bold);
            labelActivos.ForeColor = Color.FromArgb(40, 40, 40);
            labelActivos.Location = new Point(15, 15);
            labelActivos.AutoSize = true;

            labelVehiculosActivos = new Label();
            labelVehiculosActivos.Text = "Total: 0 vehículos activos";
            labelVehiculosActivos.Font = new Font("Arial", 10);
            labelVehiculosActivos.ForeColor = Color.FromArgb(120, 120, 120);
            labelVehiculosActivos.Location = new Point(15, 40);
            labelVehiculosActivos.AutoSize = true;

            panelVehiculosList = new Panel();
            panelVehiculosList.Location = new Point(15, 70);
            panelVehiculosList.Size = new Size(370, 450);
            panelVehiculosList.AutoScroll = true;

            panelRight.Controls.Add(labelActivos);
            panelRight.Controls.Add(labelVehiculosActivos);
            panelRight.Controls.Add(panelVehiculosList);

            panelContent.Controls.Add(panelRight);

            this.Controls.Add(panelContent);
            this.Controls.Add(panelHeader);

            // Cargar vehículos activos
            this.Load += (s, e) => CargarVehiculosActivos();
        }

        private void CargarVehiculosActivos()
        {
            try
            {
                var registros = _registryService.GetByDate(DateTime.Now);
                var activos = registros.FindAll(r => r.Status == RegistryStatus.Active);
                int count = activos.Count;

                labelVehiculosActivos.Text = $"Total: {count} vehículos activos";

                panelVehiculosList.Controls.Clear();

                if (count == 0)
                {
                    var labelVacio = new Label();
                    labelVacio.Text = "No hay vehículos activos";
                    labelVacio.Font = new Font("Arial", 10);
                    labelVacio.ForeColor = Color.FromArgb(150, 150, 150);
                    labelVacio.Location = new Point(0, 0);
                    labelVacio.AutoSize = true;
                    panelVehiculosList.Controls.Add(labelVacio);
                    return;
                }

                int yPosition = 0;
                foreach (var registry in activos)
                {
                    var vehicleCard = CreateVehicleCard(registry, yPosition);
                    panelVehiculosList.Controls.Add(vehicleCard);
                    yPosition += 90;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error al cargar vehículos: {ex.Message}", "Error");
            }
        }

        private Panel CreateVehicleCard(Registry registry, int yPosition)
        {
            var card = new Panel();
            card.Location = new Point(0, yPosition);
            card.Size = new Size(370, 80);
            card.BackColor = Color.FromArgb(248, 248, 248);
            card.BorderStyle = BorderStyle.FixedSingle;

            var labelPlaca = new Label();
            labelPlaca.Text = registry.Vehicle.Plate;
            labelPlaca.Font = new Font("Arial", 12, FontStyle.Bold);
            labelPlaca.ForeColor = Color.FromArgb(40, 40, 40);
            labelPlaca.Location = new Point(15, 10);
            labelPlaca.AutoSize = true;

            var labelTipo = new Label();
            labelTipo.Text = registry.Vehicle.Type.ToString();
            labelTipo.Font = new Font("Arial", 10);
            labelTipo.ForeColor = Color.FromArgb(120, 120, 120);
            labelTipo.Location = new Point(15, 35);
            labelTipo.AutoSize = true;

            var labelHora = new Label();
            labelHora.Text = $"Entrada: {registry.EntryTime:HH:mm tt}";
            labelHora.Font = new Font("Arial", 9);
            labelHora.ForeColor = Color.FromArgb(150, 150, 150);
            labelHora.Location = new Point(15, 55);
            labelHora.AutoSize = true;

            var labelHoraRight = new Label();
            labelHoraRight.Text = "Entrada";
            labelHoraRight.Font = new Font("Arial", 9);
            labelHoraRight.ForeColor = Color.FromArgb(150, 150, 150);
            labelHoraRight.Location = new Point(320, 10);
            labelHoraRight.AutoSize = true;

            var labelHoraValue = new Label();
            labelHoraValue.Text = registry.EntryTime.ToString("HH:mm tt");
            labelHoraValue.Font = new Font("Arial", 10, FontStyle.Bold);
            labelHoraValue.ForeColor = Color.FromArgb(40, 40, 40);
            labelHoraValue.Location = new Point(320, 35);
            labelHoraValue.AutoSize = true;

            card.Controls.Add(labelPlaca);
            card.Controls.Add(labelTipo);
            card.Controls.Add(labelHora);
            card.Controls.Add(labelHoraRight);
            card.Controls.Add(labelHoraValue);

            return card;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                string placa = textPlaca.Text.Trim();

                if (string.IsNullOrEmpty(placa))
                {
                    MessageBox.Show("Por favor ingresa la placa", "Validación");
                    return;
                }



                string tipoTexto = comboTipoVehiculo.SelectedItem.ToString();
                VehicleType tipo = tipoTexto == "Moto" ? VehicleType.Motorcycle :
                                   tipoTexto == "Carro" ? VehicleType.Car : VehicleType.Bus;

                var registry = _registryService.RegisterEntry(placa, tipo, "No especificada", "No especificado");

                MessageBox.Show($"✅ Entrada registrada para {placa}", "Éxito");

                textPlaca.Clear();
                comboTipoVehiculo.SelectedIndex = 1;
                CargarVehiculosActivos();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"❌ Error: {ex.Message}", "Error");
            }
        }
    }
}