using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;
using ParqueaderoCocorna.Service;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;  // ✅ AGREGAR ESTA LÍNEA
using System.Windows.Forms;

namespace ParqueaderoCocorna.Presentation.Forms
{
    public class GestionTarifasForm : Form
    {
        private TariffService _tariffService;
        private Label labelTarifaMoto;
        private Label labelTarifaCarro;
        private Label labelTarifaBus;

        public GestionTarifasForm(TariffService tariffService)
        {
            _tariffService = tariffService;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Parqueadero Cocorna";
            this.Width = 1200;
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
            btnVolver.Location = new Point(1000, 18);
            btnVolver.Width = 80;
            btnVolver.Height = 35;
            btnVolver.BackColor = Color.FromArgb(240, 242, 245);
            btnVolver.ForeColor = Color.FromArgb(25, 45, 85);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Arial", 9);
            btnVolver.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            var btnLogout = new Button();
            btnLogout.Text = "Cerrar Sesión";
            btnLogout.Location = new Point(1090, 18);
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
            labelTitle.Text = "Gestión de Tarifas";
            labelTitle.Font = new Font("Arial", 24, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(40, 40, 40);
            labelTitle.Location = new Point(30, 20);
            labelTitle.AutoSize = true;
            panelContent.Controls.Add(labelTitle);

            var labelSubtitle = new Label();
            labelSubtitle.Text = "Configure las tarifas por hora para cada tipo de vehículo";
            labelSubtitle.Font = new Font("Arial", 11);
            labelSubtitle.ForeColor = Color.FromArgb(120, 120, 120);
            labelSubtitle.Location = new Point(30, 55);
            labelSubtitle.AutoSize = true;
            panelContent.Controls.Add(labelSubtitle);

            // ============ TARJETAS DE TARIFAS ============
            // Tarjeta Motos
            var (cardMotoPanel, labelMoto) = CreateTariffCard("Moto", "Tarifa por hora", Color.FromArgb(66, 133, 244), 30, 100);
            labelTarifaMoto = labelMoto;
            panelContent.Controls.Add(cardMotoPanel);

            // Tarjeta Carros
            var (cardCarroPanel, labelCarro) = CreateTariffCard("Carro", "Tarifa por hora", Color.FromArgb(52, 168, 83), 380, 100);
            labelTarifaCarro = labelCarro;
            panelContent.Controls.Add(cardCarroPanel);

            // Tarjeta Buses
            var (cardBusPanel, labelBus) = CreateTariffCard("Camioneta", "Tarifa por hora", Color.FromArgb(251, 188, 4), 730, 100);
            labelTarifaBus = labelBus;
            panelContent.Controls.Add(cardBusPanel);

            // ============ SECCIÓN: INFORMACIÓN ============
            var panelInfo = new Panel();
            panelInfo.Location = new Point(30, 380);
            panelInfo.Size = new Size(1140, 280);
            panelInfo.BackColor = Color.FromArgb(227, 242, 253);
            panelInfo.BorderStyle = BorderStyle.FixedSingle;

            var iconInfo = new Label();
            iconInfo.Text = "$";
            iconInfo.Font = new Font("Arial", 28, FontStyle.Bold);
            iconInfo.ForeColor = Color.FromArgb(66, 133, 244);
            iconInfo.Location = new Point(30, 20);
            iconInfo.Size = new Size(60, 60);
            iconInfo.TextAlign = ContentAlignment.MiddleCenter;

            var titleInfo = new Label();
            titleInfo.Text = "Información sobre Tarifas";
            titleInfo.Font = new Font("Arial", 12, FontStyle.Bold);
            titleInfo.ForeColor = Color.FromArgb(40, 40, 40);
            titleInfo.Location = new Point(100, 30);
            titleInfo.AutoSize = true;

            panelInfo.Controls.Add(iconInfo);
            panelInfo.Controls.Add(titleInfo);

            // Puntos de información
            int infoY = 80;
            string[] infos = new string[]
            {
                "• Las tarifas se calculan por hora completa (se redondea hacia arriba)",
                "• Los cambios en las tarifas se aplican inmediatamente",
                "• Las tarifas anteriores no afectan vehículos ya salidos",
                "• Se recomienda establecer tarifas en múltiples de 100 o 500"
            };

            foreach (var info in infos)
            {
                var labelInfo = new Label();
                labelInfo.Text = info;
                labelInfo.Font = new Font("Arial", 10);
                labelInfo.ForeColor = Color.FromArgb(60, 60, 60);
                labelInfo.Location = new Point(30, infoY);
                labelInfo.Width = 1080;
                labelInfo.AutoSize = true;
                //labelInfo.WordWrap = true;
                panelInfo.Controls.Add(labelInfo);
                infoY += 45;
            }

            panelContent.Controls.Add(panelInfo);

            this.Controls.Add(panelContent);
            this.Controls.Add(panelHeader);

            // Cargar tarifas
            this.Load += (s, e) => CargarTarifas();
        }

        private (Panel card, Label tariffLabel) CreateTariffCard(string title, string subtitle, Color color, int left, int top)
        {
            var card = new Panel();
            card.Location = new Point(left, top);
            card.Size = new Size(330, 240);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            // Panel superior coloreado
            var topPanel = new Panel();
            topPanel.BackColor = color;
            topPanel.Height = 70;
            topPanel.Dock = DockStyle.Top;

            var iconLabel = new Label();
            iconLabel.Text = "$";
            iconLabel.Font = new Font("Arial", 28, FontStyle.Bold);
            iconLabel.ForeColor = Color.White;
            iconLabel.Location = new Point(15, 8);
            iconLabel.Size = new Size(50, 50);
            iconLabel.TextAlign = ContentAlignment.MiddleCenter;

            var titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(75, 10);
            titleLabel.AutoSize = true;

            var subtitleLabel = new Label();
            subtitleLabel.Text = subtitle;
            subtitleLabel.Font = new Font("Arial", 9);
            subtitleLabel.ForeColor = Color.FromArgb(230, 230, 230);
            subtitleLabel.Location = new Point(75, 35);
            subtitleLabel.AutoSize = true;

            topPanel.Controls.Add(iconLabel);
            topPanel.Controls.Add(titleLabel);
            topPanel.Controls.Add(subtitleLabel);
            card.Controls.Add(topPanel);

            // Contenido
            var panelContent = new Panel();
            panelContent.Location = new Point(20, 90);
            panelContent.Size = new Size(290, 130);

            var labelActual = new Label();
            labelActual.Text = "Tarifa Actual";
            labelActual.Font = new Font("Arial", 10);
            labelActual.ForeColor = Color.FromArgb(120, 120, 120);
            labelActual.Location = new Point(0, 0);
            labelActual.AutoSize = true;

            var labelTariff = new Label();
            labelTariff.Name = "tariff";
            labelTariff.Text = "$0";
            labelTariff.Font = new Font("Arial", 24, FontStyle.Bold);
            labelTariff.ForeColor = Color.FromArgb(40, 40, 40);
            labelTariff.Location = new Point(0, 25);
            labelTariff.AutoSize = true;

            var labelPorHora = new Label();
            labelPorHora.Text = "por hora";
            labelPorHora.Font = new Font("Arial", 10);
            labelPorHora.ForeColor = Color.FromArgb(150, 150, 150);
            labelPorHora.Location = new Point(0, 60);
            labelPorHora.AutoSize = true;

            var btnEditar = new Button();
            btnEditar.Text = "✏ Editar Tarifa";
            btnEditar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnEditar.ForeColor = Color.White;
            btnEditar.BackColor = Color.FromArgb(63, 81, 181);
            btnEditar.Location = new Point(0, 90);
            btnEditar.Width = 290;
            btnEditar.Height = 40;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.Tag = title;
            btnEditar.Click += BtnEditar_Click;

            panelContent.Controls.Add(labelActual);
            panelContent.Controls.Add(labelTariff);
            panelContent.Controls.Add(labelPorHora);
            panelContent.Controls.Add(btnEditar);

            card.Controls.Add(panelContent);

            return (card, labelTariff); // ✅ DEVUELVE AMBOS
        }

        private void CargarTarifas()
        {
            try
            {
                var tarifas = _tariffService.GetActive();
                System.Diagnostics.Debug.WriteLine($"✅ Tarifas cargadas: {tarifas.Count}");

                foreach (var t in tarifas)
                {
                    System.Diagnostics.Debug.WriteLine($"DEBUG: Type={t.Type}, BasePrice={t.BasePrice}, Active={t.Active}");
                }

                Tariff? tarifaMoto = null;
                Tariff? tarifaCarro = null;
                Tariff? tarifaBus = null;

                foreach (var tarifa in tarifas)
                {
                    System.Diagnostics.Debug.WriteLine($"Comparando: {tarifa.Type} == {TariffType.Motorcycle}?");

                    if (tarifa.Type == TariffType.Motorcycle)
                    {
                        tarifaMoto = tarifa;
                        System.Diagnostics.Debug.WriteLine($"✅ Encontró MOTO: ${tarifa.BasePrice}");
                    }
                    else if (tarifa.Type == TariffType.Car)
                    {
                        tarifaCarro = tarifa;
                        System.Diagnostics.Debug.WriteLine($"✅ Encontró CARRO: ${tarifa.BasePrice}");
                    }
                    else if (tarifa.Type == TariffType.Bus)
                    {
                        tarifaBus = tarifa;
                        System.Diagnostics.Debug.WriteLine($"✅ Encontró BUS: ${tarifa.BasePrice}");
                    }
                }

                System.Diagnostics.Debug.WriteLine($"Final - Moto: {tarifaMoto?.BasePrice}, Carro: {tarifaCarro?.BasePrice}, Bus: {tarifaBus?.BasePrice}");

                if (labelTarifaMoto != null)
                    labelTarifaMoto.Text = tarifaMoto != null ? $"${tarifaMoto.BasePrice}" : "$0";
                if (labelTarifaCarro != null)
                    labelTarifaCarro.Text = tarifaCarro != null ? $"${tarifaCarro.BasePrice}" : "$0";
                if (labelTarifaBus != null)
                    labelTarifaBus.Text = tarifaBus != null ? $"${tarifaBus.BasePrice}" : "$0";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error al cargar tarifas: {ex.Message}", "Error");
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            string tipoVehiculo = btn.Tag.ToString();

            var form = new Form();
            form.Text = $"Editar Tarifa - {tipoVehiculo}";
            form.Width = 400;
            form.Height = 250;
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;

            var labelPrecio = new Label();
            labelPrecio.Text = "Nueva Tarifa Base ($):";
            labelPrecio.Font = new Font("Arial", 10);
            labelPrecio.Location = new Point(30, 30);
            labelPrecio.AutoSize = true;

            var textPrecio = new TextBox();
            textPrecio.Font = new Font("Arial", 10);
            textPrecio.Location = new Point(30, 60);
            textPrecio.Width = 340;
            textPrecio.Height = 35;

            var labelAdicional = new Label();
            labelAdicional.Text = "Tarifa Adicional (por hora extra):";
            labelAdicional.Font = new Font("Arial", 10);
            labelAdicional.Location = new Point(30, 110);
            labelAdicional.AutoSize = true;

            var textAdicional = new TextBox();
            textAdicional.Font = new Font("Arial", 10);
            textAdicional.Location = new Point(30, 140);
            textAdicional.Width = 340;
            textAdicional.Height = 35;

            var btnGuardar = new Button();
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(140, 195);
            btnGuardar.Width = 100;
            btnGuardar.Height = 35;
            btnGuardar.BackColor = Color.FromArgb(52, 168, 83);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Click += (s, e) =>
            {
                try
                {
                    if (!decimal.TryParse(textPrecio.Text, out decimal precio) ||
                        !decimal.TryParse(textAdicional.Text, out decimal adicional))
                    {
                        MessageBox.Show("Por favor ingresa valores numéricos válidos", "Validación");
                        return;
                    }

                    TariffType tipo = tipoVehiculo == "Moto" ? TariffType.Motorcycle :
                                      tipoVehiculo == "Carro" ? TariffType.Car : TariffType.Bus;

                    _tariffService.CreateOrUpdate(tipo, precio, adicional);
                    MessageBox.Show($"✅ Tarifa de {tipoVehiculo} actualizada correctamente", "Éxito");

                    form.DialogResult = DialogResult.OK;
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"❌ Error: {ex.Message}", "Error");
                }
            };

            form.Controls.Add(labelPrecio);
            form.Controls.Add(textPrecio);
            form.Controls.Add(labelAdicional);
            form.Controls.Add(textAdicional);
            form.Controls.Add(btnGuardar);

            form.ShowDialog();

            // ✅ AGREGA ESTA LÍNEA
            CargarTarifas();
        }
    }
}