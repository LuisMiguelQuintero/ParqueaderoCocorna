using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ParqueaderoCocorna.Service;
using ParqueaderoCocorna.Domain.Entities;

namespace ParqueaderoCocorna.Presentation.Forms
{
    public class ReporteDiarioForm : Form
    {
        private ReportService _reportService;
        private RegistryService _registryService;
        private Label labelFecha;
        private Label labelTotalVehiculos;
        private Label labelTotalSalidas;
        private Label labelTotalActivos;
        private Label labelTotalRecaudado;
        private Label labelMotos;
        private Label labelCarros;
        private Label labelBuses;
        private DataGridView gridMovimientos;

        public ReporteDiarioForm(ReportService reportService, RegistryService registryService)
        {
            _reportService = reportService;
            _registryService = registryService;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Parqueadero Cocorna";
            this.Width = 1200;
            this.Height = 850;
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
            labelTitle.Text = "Reporte Diario";
            labelTitle.Font = new Font("Arial", 24, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(40, 40, 40);
            labelTitle.Location = new Point(30, 20);
            labelTitle.AutoSize = true;
            panelContent.Controls.Add(labelTitle);

            labelFecha = new Label();
            labelFecha.Text = $"Resumen de actividad del día {DateTime.Now:d/M/yyyy}";
            labelFecha.Font = new Font("Arial", 11);
            labelFecha.ForeColor = Color.FromArgb(120, 120, 120);
            labelFecha.Location = new Point(30, 55);
            labelFecha.AutoSize = true;
            panelContent.Controls.Add(labelFecha);

            // ============ TARJETAS DE INFORMACIÓN ============
            var panelCards = new Panel();
            panelCards.Location = new Point(30, 100);
            panelCards.Size = new Size(1140, 120);
            panelCards.AutoScroll = true;

            // Tarjeta 1: Total Vehículos
            var card1 = CreateInfoCard("Total Vehículos", "0", "📅", Color.FromArgb(33, 150, 243), 0);
            labelTotalVehiculos = (Label)card1.Controls["value"];
            panelCards.Controls.Add(card1);

            // Tarjeta 2: Salidas
            var card2 = CreateInfoCard("Salidas", "0", "↗", Color.FromArgb(76, 175, 80), 280);
            labelTotalSalidas = (Label)card2.Controls["value"];
            panelCards.Controls.Add(card2);

            // Tarjeta 3: Activos
            var card3 = CreateInfoCard("Activos", "0", "🚗", Color.FromArgb(255, 152, 0), 560);
            labelTotalActivos = (Label)card3.Controls["value"];
            panelCards.Controls.Add(card3);

            // Tarjeta 4: Total Recaudado
            var card4 = CreateInfoCard("Total Recaudado", "$0", "$", Color.FromArgb(156, 39, 176), 840);
            labelTotalRecaudado = (Label)card4.Controls["value"];
            panelCards.Controls.Add(card4);

            panelContent.Controls.Add(panelCards);

            // ============ SECCIÓN: DISTRIBUCIÓN POR TIPO ============
            var labelDistribucion = new Label();
            labelDistribucion.Text = "Distribución por Tipo de Vehículo";
            labelDistribucion.Font = new Font("Arial", 12, FontStyle.Bold);
            labelDistribucion.ForeColor = Color.FromArgb(40, 40, 40);
            labelDistribucion.Location = new Point(30, 240);
            labelDistribucion.AutoSize = true;
            panelContent.Controls.Add(labelDistribucion);

            var panelDistribucion = new Panel();
            panelDistribucion.Location = new Point(30, 270);
            panelDistribucion.Size = new Size(1140, 120);

            // Tarjeta Motos
            var cardMotos = CreateTypeCard("Motos", "0", Color.FromArgb(66, 133, 244), 0);
            labelMotos = (Label)cardMotos.Controls["value"];
            panelDistribucion.Controls.Add(cardMotos);

            // Tarjeta Carros
            var cardCarros = CreateTypeCard("Carros", "0", Color.FromArgb(52, 168, 83), 360);
            labelCarros = (Label)cardCarros.Controls["value"];
            panelDistribucion.Controls.Add(cardCarros);

            // Tarjeta Buses
            var cardBuses = CreateTypeCard("Camionetas", "0", Color.FromArgb(251, 188, 4), 720);
            labelBuses = (Label)cardBuses.Controls["value"];
            panelDistribucion.Controls.Add(cardBuses);

            panelContent.Controls.Add(panelDistribucion);

            // ============ SECCIÓN: MOVIMIENTOS DEL DÍA ============
            var labelMovimientos = new Label();
            labelMovimientos.Text = "Movimientos del Día";
            labelMovimientos.Font = new Font("Arial", 12, FontStyle.Bold);
            labelMovimientos.ForeColor = Color.FromArgb(40, 40, 40);
            labelMovimientos.Location = new Point(30, 410);
            labelMovimientos.AutoSize = true;
            panelContent.Controls.Add(labelMovimientos);

            var labelMovDesc = new Label();
            labelMovDesc.Text = "Detalle de todas las transacciones";
            labelMovDesc.Font = new Font("Arial", 10);
            labelMovDesc.ForeColor = Color.FromArgb(120, 120, 120);
            labelMovDesc.Location = new Point(30, 435);
            labelMovDesc.AutoSize = true;
            panelContent.Controls.Add(labelMovDesc);

            // DataGrid
            gridMovimientos = new DataGridView();
            gridMovimientos.Location = new Point(30, 465);
            gridMovimientos.Size = new Size(1140, 300);
            gridMovimientos.BackgroundColor = Color.White;
            gridMovimientos.BorderStyle = BorderStyle.FixedSingle;
            gridMovimientos.AllowUserToAddRows = false;
            gridMovimientos.AllowUserToDeleteRows = false;
            gridMovimientos.ReadOnly = true;
            gridMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            gridMovimientos.Columns.Add("Placa", "Placa");
            gridMovimientos.Columns.Add("Tipo", "Tipo");
            gridMovimientos.Columns.Add("HoraEntrada", "Hora Entrada");
            gridMovimientos.Columns.Add("HoraSalida", "Hora Salida");
            gridMovimientos.Columns.Add("Estado", "Estado");
            gridMovimientos.Columns.Add("Total", "Total");

            panelContent.Controls.Add(gridMovimientos);

            this.Controls.Add(panelContent);
            this.Controls.Add(panelHeader);

            // Cargar datos
            this.Load += (s, e) => CargarReporte();
        }

        private Panel CreateInfoCard(string title, string value, string icon, Color color, int left)
        {
            var card = new Panel();
            card.Location = new Point(left, 0);
            card.Size = new Size(260, 100);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            // Borde izquierdo
            var borderPanel = new Panel();
            borderPanel.BackColor = color;
            borderPanel.Width = 6;
            borderPanel.Dock = DockStyle.Left;
            card.Controls.Add(borderPanel);

            // Icono
            var labelIcon = new Label();
            labelIcon.Text = icon;
            labelIcon.Font = new Font("Arial", 20);
            labelIcon.Location = new Point(180, 15);
            labelIcon.Size = new Size(60, 60);
            labelIcon.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(labelIcon);

            // Título
            var labelTitle = new Label();
            labelTitle.Text = title;
            labelTitle.Font = new Font("Arial", 10);
            labelTitle.ForeColor = Color.FromArgb(120, 120, 120);
            labelTitle.Location = new Point(20, 15);
            labelTitle.AutoSize = true;
            card.Controls.Add(labelTitle);

            // Valor
            var labelValue = new Label();
            labelValue.Name = "value";
            labelValue.Text = value;
            labelValue.Font = new Font("Arial", 18, FontStyle.Bold);
            labelValue.ForeColor = color;
            labelValue.Location = new Point(20, 40);
            labelValue.AutoSize = true;
            card.Controls.Add(labelValue);

            return card;
        }

        private Panel CreateTypeCard(string title, string value, Color color, int left)
        {
            var card = new Panel();
            card.Location = new Point(left, 0);
            card.Size = new Size(340, 100);
            card.BackColor = Color.FromArgb(245, 245, 245);
            card.BorderStyle = BorderStyle.FixedSingle;

            // Fondo coloreado sutil
            var bgPanel = new Panel();
            bgPanel.BackColor = Color.FromArgb(
                Math.Min(255, color.R + 40),
                Math.Min(255, color.G + 40),
                Math.Min(255, color.B + 40));
            bgPanel.Width = 100;
            bgPanel.Height = 100;
            bgPanel.Dock = DockStyle.Right;
            //bgPanel.Opacity = 0.1f;
            card.Controls.Add(bgPanel);

            // Título
            var labelTitle = new Label();
            labelTitle.Text = title;
            labelTitle.Font = new Font("Arial", 11);
            labelTitle.ForeColor = Color.FromArgb(120, 120, 120);
            labelTitle.Location = new Point(20, 20);
            labelTitle.AutoSize = true;
            card.Controls.Add(labelTitle);

            // Valor
            var labelValue = new Label();
            labelValue.Name = "value";
            labelValue.Text = value;
            labelValue.Font = new Font("Arial", 32, FontStyle.Bold);
            labelValue.ForeColor = color;
            labelValue.Location = new Point(20, 45);
            labelValue.AutoSize = true;
            card.Controls.Add(labelValue);

            return card;
        }

        private void CargarReporte()
        {
            try
            {
                // Generar reporte del día
                var reporte = _reportService.GenerateDailyReport(DateTime.Now);

                labelFecha.Text = $"Resumen de actividad del día {reporte.Date:d/M/yyyy}";
                labelTotalVehiculos.Text = reporte.TotalVehicles.ToString();
                labelTotalSalidas.Text = reporte.TotalVehicles.ToString();
                labelTotalActivos.Text = (_registryService.CountActive()).ToString();
                labelTotalRecaudado.Text = $"${reporte.TotalIncome}";
                labelMotos.Text = reporte.TotalMotorcycles.ToString();
                labelCarros.Text = reporte.TotalCars.ToString();
                labelBuses.Text = reporte.TotalBuses.ToString();

                // Cargar movimientos en la tabla
                var movimientos = _registryService.GetByDate(DateTime.Now);
                gridMovimientos.Rows.Clear();

                if (movimientos.Count == 0)
                {
                    var emptyRow = gridMovimientos.Rows.Add();
                    gridMovimientos.Rows[emptyRow].Cells[0].Value = "No hay movimientos registrados hoy";
                    return;
                }

                foreach (var mov in movimientos)
                {
                    gridMovimientos.Rows.Add(
                        mov.Vehicle.Plate,
                        mov.Vehicle.Type.ToString(),
                        mov.EntryTime.ToString("HH:mm tt"),
                        mov.ExitTime?.ToString("HH:mm tt") ?? "-",
                        mov.Status.ToString(),
                        mov.AmountPaid?.ToString("$#,##0") ?? "-"
                    );
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error al cargar reporte: {ex.Message}", "Error");
            }
        }
    }
}