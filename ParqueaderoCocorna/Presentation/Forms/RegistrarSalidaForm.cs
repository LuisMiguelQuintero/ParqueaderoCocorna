using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;
using ParqueaderoCocorna.Service;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ParqueaderoCocorna.Presentation.Forms
{
    public class RegistrarSalidaForm : Form
    {
        private RegistryService _registryService;
        private TariffService _tariffService;
        private ListBox listVehiculos;
        private Panel panelCalculoTarifa;
        private Label labelTiempo;
        private Label labelTarifa;
        private Label labelTotal;
        private Button btnConfirmar;
        private Registry _vehiculoSeleccionado;
        private PaymentService _paymentService;

        public RegistrarSalidaForm(RegistryService registryService, TariffService tariffService, PaymentService paymentService)
        {
            _registryService = registryService;
            _tariffService = tariffService;
            _paymentService = paymentService;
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
            labelTitle.Text = "Registrar Salida";
            labelTitle.Font = new Font("Arial", 24, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(40, 40, 40);
            labelTitle.Location = new Point(30, 20);
            labelTitle.AutoSize = true;
            panelContent.Controls.Add(labelTitle);

            var labelSubtitle = new Label();
            labelSubtitle.Text = "Seleccione el vehículo que va a salir del parqueadero";
            labelSubtitle.Font = new Font("Arial", 11);
            labelSubtitle.ForeColor = Color.FromArgb(120, 120, 120);
            labelSubtitle.Location = new Point(30, 55);
            labelSubtitle.AutoSize = true;
            panelContent.Controls.Add(labelSubtitle);

            // ============ PANEL IZQUIERDO: VEHÍCULOS ACTIVOS ============
            var panelLeft = new Panel();
            panelLeft.Location = new Point(30, 100);
            panelLeft.Size = new Size(500, 550);
            panelLeft.BackColor = Color.White;
            panelLeft.BorderStyle = BorderStyle.FixedSingle;

            // Card "Vehículos Activos"
            var panelCard = new Panel();
            panelCard.BackColor = Color.FromArgb(227, 242, 253);
            panelCard.Height = 70;
            panelCard.Dock = DockStyle.Top;

            var iconLabel = new Label();
            iconLabel.Text = "→";
            iconLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            iconLabel.ForeColor = Color.FromArgb(33, 150, 243);
            iconLabel.Location = new Point(15, 10);
            iconLabel.Size = new Size(50, 50);
            iconLabel.TextAlign = ContentAlignment.MiddleCenter;

            var titleCard = new Label();
            titleCard.Text = "Vehículos Activos";
            titleCard.Font = new Font("Arial", 12, FontStyle.Bold);
            titleCard.ForeColor = Color.FromArgb(40, 40, 40);
            titleCard.Location = new Point(75, 12);
            titleCard.AutoSize = true;

            var descCard = new Label();
            descCard.Text = "Seleccione un vehículo";
            descCard.Font = new Font("Arial", 10);
            descCard.ForeColor = Color.FromArgb(120, 120, 120);
            descCard.Location = new Point(75, 38);
            descCard.AutoSize = true;

            panelCard.Controls.Add(iconLabel);
            panelCard.Controls.Add(titleCard);
            panelCard.Controls.Add(descCard);
            panelLeft.Controls.Add(panelCard);

            // Línea separadora
            var separator = new Label();
            separator.BorderStyle = BorderStyle.Fixed3D;
            separator.Height = 1;
            separator.Location = new Point(0, 70);
            separator.Dock = DockStyle.Top;
            panelLeft.Controls.Add(separator);

            // Lista de vehículos
            listVehiculos = new ListBox();
            listVehiculos.Location = new Point(15, 90);
            listVehiculos.Size = new Size(470, 400);
            listVehiculos.Font = new Font("Arial", 10);
            listVehiculos.BorderStyle = BorderStyle.FixedSingle;
            listVehiculos.SelectedIndexChanged += ListVehiculos_SelectedIndexChanged;

            panelLeft.Controls.Add(listVehiculos);

            panelContent.Controls.Add(panelLeft);

            // ============ PANEL DERECHO: CÁLCULO DE TARIFA ============
            var panelRight = new Panel();
            panelRight.Location = new Point(550, 100);
            panelRight.Size = new Size(400, 550);
            panelRight.BackColor = Color.White;
            panelRight.BorderStyle = BorderStyle.FixedSingle;

            // Card "Cálculo de Tarifa"
            var panelCardRight = new Panel();
            panelCardRight.BackColor = Color.FromArgb(237, 230, 245);
            panelCardRight.Height = 70;
            panelCardRight.Dock = DockStyle.Top;

            var iconLabelRight = new Label();
            iconLabelRight.Text = "📋";
            iconLabelRight.Font = new Font("Arial", 24);
            iconLabelRight.Location = new Point(15, 10);
            iconLabelRight.Size = new Size(50, 50);
            iconLabelRight.TextAlign = ContentAlignment.MiddleCenter;

            var titleCardRight = new Label();
            titleCardRight.Text = "Cálculo de Tarifa";
            titleCardRight.Font = new Font("Arial", 12, FontStyle.Bold);
            titleCardRight.ForeColor = Color.FromArgb(40, 40, 40);
            titleCardRight.Location = new Point(75, 12);
            titleCardRight.AutoSize = true;

            var descCardRight = new Label();
            descCardRight.Text = "Detalles del cobro";
            descCardRight.Font = new Font("Arial", 10);
            descCardRight.ForeColor = Color.FromArgb(120, 120, 120);
            descCardRight.Location = new Point(75, 38);
            descCardRight.AutoSize = true;

            panelCardRight.Controls.Add(iconLabelRight);
            panelCardRight.Controls.Add(titleCardRight);
            panelCardRight.Controls.Add(descCardRight);
            panelRight.Controls.Add(panelCardRight);

            // Línea separadora
            var separatorRight = new Label();
            separatorRight.BorderStyle = BorderStyle.Fixed3D;
            separatorRight.Height = 1;
            separatorRight.Location = new Point(0, 70);
            separatorRight.Dock = DockStyle.Top;
            panelRight.Controls.Add(separatorRight);

            // Panel cálculo vacío inicialmente
            panelCalculoTarifa = new Panel();
            panelCalculoTarifa.Location = new Point(15, 90);
            panelCalculoTarifa.Size = new Size(370, 400);

            var labelVacio = new Label();
            labelVacio.Text = "Seleccione un vehículo para ver el cálculo";
            labelVacio.Font = new Font("Arial", 11);
            labelVacio.ForeColor = Color.FromArgb(150, 150, 150);
            labelVacio.Location = new Point(50, 170);
            labelVacio.AutoSize = true;
            panelCalculoTarifa.Controls.Add(labelVacio);

            panelRight.Controls.Add(panelCalculoTarifa);

            panelContent.Controls.Add(panelRight);

            this.Controls.Add(panelContent);
            this.Controls.Add(panelHeader);

            // Cargar vehículos
            this.Load += (s, e) => CargarVehiculosActivos();
        }

        private void CargarVehiculosActivos()
        {
            try
            {
                // Cargar TODOS los registros, no solo de hoy
                var todosLosRegistros = _registryService.GetAll();
                var activos = todosLosRegistros.FindAll(r => r.Status == RegistryStatus.Active);

                listVehiculos.DisplayMember = null;
                listVehiculos.Items.Clear();

                foreach (var registry in activos)
                {
                    listVehiculos.Items.Add(registry);
                }

                if (activos.Count == 0)
                {
                    MessageBox.Show("No hay vehículos activos", "Información");
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error al cargar vehículos: {ex.Message}", "Error");
            }
        }

        private void ListVehiculos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listVehiculos.SelectedItem == null)
                return;

            _vehiculoSeleccionado = (Registry)listVehiculos.SelectedItem;
            MostrarCalculoTarifa();
        }

        private void MostrarCalculoTarifa()
        {
            if (_vehiculoSeleccionado == null)
                return;

            panelCalculoTarifa.Controls.Clear();

            // Registrar salida
            var registroSalida = _vehiculoSeleccionado;
            registroSalida.ExitTime = DateTime.Now;

            long minutosEstacionado = (long)(registroSalida.ExitTime.Value - registroSalida.EntryTime).TotalMinutes;

            // Obtener tarifa
            var tarifa = _tariffService.GetByType(registroSalida.Vehicle.Type);

            // Crear tarjetas de información
            var yPos = 20;

            // Tarjeta Placa
            var labelPlaca = new Label();
            labelPlaca.Text = _vehiculoSeleccionado.Vehicle.Plate;
            labelPlaca.Font = new Font("Arial", 14, FontStyle.Bold);
            labelPlaca.ForeColor = Color.FromArgb(40, 40, 40);
            labelPlaca.Location = new Point(20, yPos);
            labelPlaca.AutoSize = true;
            panelCalculoTarifa.Controls.Add(labelPlaca);

            yPos += 40;

            // Hora entrada
            var labelEntrada = new Label();
            labelEntrada.Text = "Hora Entrada:";
            labelEntrada.Font = new Font("Arial", 10);
            labelEntrada.ForeColor = Color.FromArgb(120, 120, 120);
            labelEntrada.Location = new Point(20, yPos);
            labelEntrada.AutoSize = true;

            var labelEntradaValue = new Label();
            labelEntradaValue.Text = _vehiculoSeleccionado.EntryTime.ToString("HH:mm tt");
            labelEntradaValue.Font = new Font("Arial", 10, FontStyle.Bold);
            labelEntradaValue.ForeColor = Color.FromArgb(40, 40, 40);
            labelEntradaValue.Location = new Point(280, yPos);
            labelEntradaValue.AutoSize = true;

            panelCalculoTarifa.Controls.Add(labelEntrada);
            panelCalculoTarifa.Controls.Add(labelEntradaValue);

            yPos += 35;

            // Hora salida
            var labelSalida = new Label();
            labelSalida.Text = "Hora Salida:";
            labelSalida.Font = new Font("Arial", 10);
            labelSalida.ForeColor = Color.FromArgb(120, 120, 120);
            labelSalida.Location = new Point(20, yPos);
            labelSalida.AutoSize = true;

            var labelSalidaValue = new Label();
            labelSalidaValue.Text = _vehiculoSeleccionado.ExitTime?.ToString("HH:mm tt") ?? "-";
            labelSalidaValue.Font = new Font("Arial", 10, FontStyle.Bold);
            labelSalidaValue.ForeColor = Color.FromArgb(40, 40, 40);
            labelSalidaValue.Location = new Point(280, yPos);
            labelSalidaValue.AutoSize = true;

            panelCalculoTarifa.Controls.Add(labelSalida);
            panelCalculoTarifa.Controls.Add(labelSalidaValue);

            yPos += 35;

            // Tiempo estacionado
            labelTiempo = new Label();
            labelTiempo.Text = $"Tiempo: {minutosEstacionado} minutos";
            labelTiempo.Font = new Font("Arial", 10, FontStyle.Bold);
            labelTiempo.ForeColor = Color.FromArgb(76, 175, 80);
            labelTiempo.Location = new Point(20, yPos);
            labelTiempo.AutoSize = true;
            panelCalculoTarifa.Controls.Add(labelTiempo);

            yPos += 50;

            // Línea separadora
            var sep = new Label();
            sep.BorderStyle = BorderStyle.Fixed3D;
            sep.Width = 330;
            sep.Height = 1;
            sep.Location = new Point(20, yPos);
            panelCalculoTarifa.Controls.Add(sep);

            yPos += 20;

            // Tarifa base
            var labelTarifaBase = new Label();
            labelTarifaBase.Text = "Tarifa Base:";
            labelTarifaBase.Font = new Font("Arial", 10);
            labelTarifaBase.ForeColor = Color.FromArgb(120, 120, 120);
            labelTarifaBase.Location = new Point(20, yPos);
            labelTarifaBase.AutoSize = true;

            var labelTarifaBaseValue = new Label();
            labelTarifaBaseValue.Text = $"${tarifa.BasePrice}";
            labelTarifaBaseValue.Font = new Font("Arial", 10, FontStyle.Bold);
            labelTarifaBaseValue.ForeColor = Color.FromArgb(40, 40, 40);
            labelTarifaBaseValue.Location = new Point(280, yPos);
            labelTarifaBaseValue.AutoSize = true;

            panelCalculoTarifa.Controls.Add(labelTarifaBase);
            panelCalculoTarifa.Controls.Add(labelTarifaBaseValue);

            yPos += 35;

            // Total a pagar (simulado)
            labelTotal = new Label();
            labelTotal.Text = $"Total: ${tarifa.BasePrice}";
            labelTotal.Font = new Font("Arial", 14, FontStyle.Bold);
            labelTotal.ForeColor = Color.FromArgb(156, 39, 176);
            labelTotal.Location = new Point(20, yPos);
            labelTotal.AutoSize = true;
            panelCalculoTarifa.Controls.Add(labelTotal);

            yPos += 60;

            // Botón Confirmar
            btnConfirmar = new Button();
            btnConfirmar.Text = "✓ Confirmar Salida";
            btnConfirmar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.BackColor = Color.FromArgb(33, 150, 243);
            btnConfirmar.Location = new Point(20, yPos);
            btnConfirmar.Width = 330;
            btnConfirmar.Height = 45;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.Cursor = Cursors.Hand;
            btnConfirmar.Click += BtnConfirmar_Click;
            panelCalculoTarifa.Controls.Add(btnConfirmar);
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (_vehiculoSeleccionado == null)
                return;

            try
            {
                var registro = _registryService.RegisterExit(_vehiculoSeleccionado.Vehicle.Plate);

                // ✅ CONFIRMAR PAGO para calcular el monto
                _paymentService.ConfirmPayment(registro.Id);

                MessageBox.Show($"✅ Salida registrada exitosamente\nTiempo: {registro.MinutesParked} minutos\nTotal: ${registro.AmountPaid}", "Éxito");

                CargarVehiculosActivos();
                listVehiculos.SelectedIndex = -1;
                _vehiculoSeleccionado = null;
                panelCalculoTarifa.Controls.Clear();

                var labelVacio = new Label();
                labelVacio.Text = "Seleccione un vehículo para ver el cálculo";
                labelVacio.Font = new Font("Arial", 11);
                labelVacio.ForeColor = Color.FromArgb(150, 150, 150);
                labelVacio.Location = new Point(50, 170);
                labelVacio.AutoSize = true;
                panelCalculoTarifa.Controls.Add(labelVacio);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"❌ Error: {ex.Message}", "Error");
            }
        }
    }
}