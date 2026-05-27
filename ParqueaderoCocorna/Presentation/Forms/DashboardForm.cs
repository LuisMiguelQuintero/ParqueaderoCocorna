using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using ParqueaderoCocorna.Service;
using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;

namespace ParqueaderoCocorna.Presentation.Forms
{
    public class DashboardForm : Form
    {
        private RegistryService _registryService;
        private TariffService _tariffService;
        private PaymentService _paymentService;
        private ReportService _reportService;
        private User _currentUser;

        // ✅ LABELS DE LAS 3 TARJETAS (todos como campos de clase)
        private Label labelActiveCount;
        private Label labelMovements;
        private Label labelRevenue;

        public DashboardForm(
            RegistryService registryService,
            TariffService tariffService,
            PaymentService paymentService,
            ReportService reportService,
            User currentUser)
        {
            _registryService = registryService;
            _tariffService = tariffService;
            _paymentService = paymentService;
            _reportService = reportService;
            _currentUser = currentUser;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Parqueadero Cocorna";
            this.Width = 1000;
            this.Height = 750;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Panel Superior (Header)
            var panelHeader = new Panel();
            panelHeader.BackColor = Color.FromArgb(25, 45, 85);
            panelHeader.Height = 80;
            panelHeader.Dock = DockStyle.Top;

            var labelTitle = new Label();
            labelTitle.Text = "Parqueadero Cocorna";
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Arial", 18, FontStyle.Bold);
            labelTitle.Location = new Point(30, 15);
            labelTitle.AutoSize = true;

            var labelSubtitle = new Label();
            labelSubtitle.Text = "Bienvenido al sistema de gestión de parqueadero";
            labelSubtitle.ForeColor = Color.FromArgb(200, 200, 200);
            labelSubtitle.Font = new Font("Arial", 10);
            labelSubtitle.Location = new Point(30, 45);
            labelSubtitle.AutoSize = true;

            var btnLogout = new Button();
            btnLogout.Text = "Cerrar Sesión";
            btnLogout.Location = new Point(850, 25);
            btnLogout.Width = 120;
            btnLogout.Height = 35;
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = new Font("Arial", 10, FontStyle.Bold);
            btnLogout.Click += (s, e) => this.Close();
            btnLogout.FlatStyle = FlatStyle.Flat;

            panelHeader.Controls.Add(labelTitle);
            panelHeader.Controls.Add(labelSubtitle);
            panelHeader.Controls.Add(btnLogout);

            // Panel Contenido Principal
            var panelContent = new Panel();
            panelContent.Dock = DockStyle.Fill;
            panelContent.AutoScroll = true;

            // Tarjetas de información
            var panelCards = new Panel();
            panelCards.Height = 120;
            panelCards.Dock = DockStyle.Top;
            panelCards.Padding = new Padding(30);

            // ✅ Tarjeta 1: Vehículos Activos
            var card1 = CreateInfoCard("Vehículos Activos", "0", Color.FromArgb(76, 175, 80), 20);
            labelActiveCount = (Label)card1.Controls["value"];
            panelCards.Controls.Add(card1);

            // ✅ Tarjeta 2: Movimientos Hoy - GUARDAR EL LABEL
            var card2 = CreateInfoCard("Movimientos Hoy", "0", Color.FromArgb(33, 150, 243), 320);
            labelMovements = (Label)card2.Controls["value"];  // ← ESTO FALTABA
            panelCards.Controls.Add(card2);

            // ✅ Tarjeta 3: Recaudado Hoy - GUARDAR EL LABEL
            var card3 = CreateInfoCard("Recaudado Hoy", "$0", Color.FromArgb(156, 39, 176), 620);
            labelRevenue = (Label)card3.Controls["value"];  // ← ESTO FALTABA
            panelCards.Controls.Add(card3);

            panelContent.Controls.Add(panelCards);

            // Título Menú
            var labelMenu = new Label();
            labelMenu.Text = "Menú Principal";
            labelMenu.Font = new Font("Arial", 14, FontStyle.Bold);
            labelMenu.ForeColor = Color.FromArgb(40, 40, 40);
            labelMenu.Location = new Point(30, 140);
            labelMenu.AutoSize = true;
            panelContent.Controls.Add(labelMenu);

            // Panel Grid de Botones
            var panelButtons = new Panel();
            panelButtons.Location = new Point(20, 180);
            panelButtons.Size = new Size(950, 450);
            panelButtons.AutoScroll = true;

            var btn1 = CreateMenuButton("Registrar Entrada", "Registrar ingreso de vehículo",
                Color.FromArgb(76, 175, 80), "→", 10, 10);
            btn1.Click += (s, e) => AbrirRegistrarEntrada();
            panelButtons.Controls.Add(btn1);

            var btn2 = CreateMenuButton("Registrar Salida", "Registrar salida y calcular tarifa",
                Color.FromArgb(33, 150, 243), "→", 320, 10);
            btn2.Click += (s, e) => AbrirRegistrarSalida();
            panelButtons.Controls.Add(btn2);

            var btn3 = CreateMenuButton("Reporte Diario", "Ver resumen del día actual",
                Color.FromArgb(156, 39, 176), "📋", 630, 10);
            btn3.Click += (s, e) => AbrirReporteDiario();
            panelButtons.Controls.Add(btn3);

            var btn4 = CreateMenuButton("Gestión de Tarifas", "Configurar tarifas por vehículo",
                Color.FromArgb(255, 152, 0), "$", 10, 220);
            btn4.Click += (s, e) => AbrirGestionTarifas();
            panelButtons.Controls.Add(btn4);

            var btn5 = CreateMenuButton("Historial", "Consultar historial completo",
                Color.FromArgb(63, 81, 181), "⏱", 320, 220);
            btn5.Click += (s, e) => AbrirHistorial();
            panelButtons.Controls.Add(btn5);

            panelContent.Controls.Add(panelButtons);

            this.Controls.Add(panelContent);
            this.Controls.Add(panelHeader);

            this.Load += (s, e) => LoadDashboardData();
        }

        private Panel CreateInfoCard(string title, string value, Color color, int left)
        {
            var card = new Panel();
            card.Location = new Point(left, 20);
            card.Size = new Size(280, 80);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;

            var borderPanel = new Panel();
            borderPanel.BackColor = color;
            borderPanel.Width = 8;
            borderPanel.Dock = DockStyle.Left;
            card.Controls.Add(borderPanel);

            var labelTitle = new Label();
            labelTitle.Text = title;
            labelTitle.Font = new Font("Arial", 10);
            labelTitle.ForeColor = Color.FromArgb(100, 100, 100);
            labelTitle.Location = new Point(20, 10);
            labelTitle.AutoSize = true;
            card.Controls.Add(labelTitle);

            var labelValue = new Label();
            labelValue.Name = "value";
            labelValue.Text = value;
            labelValue.Font = new Font("Arial", 24, FontStyle.Bold);
            labelValue.ForeColor = color;
            labelValue.Location = new Point(20, 35);
            labelValue.AutoSize = true;
            card.Controls.Add(labelValue);

            card.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(220, 220, 220)), 0, 0, card.Width - 1, card.Height - 1);
            };

            return card;
        }

        private Button CreateMenuButton(string title, string description, Color color, string icon, int left, int top)
        {
            var btn = new Button();
            btn.Location = new Point(left, top);
            btn.Size = new Size(300, 180);
            btn.BackColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 220);
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;

            var colorPanel = new Panel();
            colorPanel.BackColor = color;
            colorPanel.Size = new Size(300, 60);
            colorPanel.Location = new Point(0, 0);
            btn.Controls.Add(colorPanel);

            var labelIcon = new Label();
            labelIcon.Text = icon;
            labelIcon.Font = new Font("Arial", 28);
            labelIcon.ForeColor = Color.White;
            labelIcon.Location = new Point(120, 8);
            labelIcon.Size = new Size(60, 50);
            labelIcon.TextAlign = ContentAlignment.MiddleCenter;
            colorPanel.Controls.Add(labelIcon);

            var labelTitle = new Label();
            labelTitle.Text = title;
            labelTitle.Font = new Font("Arial", 11, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(40, 40, 40);
            labelTitle.Location = new Point(15, 75);
            labelTitle.Width = 270;
            labelTitle.TextAlign = ContentAlignment.TopCenter;
            btn.Controls.Add(labelTitle);

            var labelDesc = new Label();
            labelDesc.Text = description;
            labelDesc.Font = new Font("Arial", 9);
            labelDesc.ForeColor = Color.FromArgb(120, 120, 120);
            labelDesc.Location = new Point(15, 105);
            labelDesc.Width = 270;
            labelDesc.Height = 60;
            labelDesc.TextAlign = ContentAlignment.TopCenter;
            btn.Controls.Add(labelDesc);

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(250, 250, 250);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.White;

            return btn;
        }

        // ✅ MÉTODO PRINCIPAL - Carga TODAS las estadísticas
        private void LoadDashboardData()
        {
            try
            {
                // 1️⃣ VEHÍCULOS ACTIVOS (vehículos sin salida registrada)
                int activos = _registryService.CountActive();
                labelActiveCount.Text = activos.ToString();

                // 2️⃣ MOVIMIENTOS HOY (todas las salidas registradas hoy)
                var salidasHoy = _registryService.GetByExitDate(DateTime.Now);
                int movimientos = salidasHoy.Count();
                labelMovements.Text = movimientos.ToString();

                // 3️⃣ RECAUDADO HOY (suma de AmountPaid de salidas finalizadas hoy)
                decimal recaudado = (decimal)salidasHoy
                    .Where(r => r.Status == RegistryStatus.Finalized)
                    .Sum(r => r.AmountPaid);
                labelRevenue.Text = $"${recaudado:N0}";
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error LoadDashboardData: {ex.Message}");
            }
        }

        // ============ MÉTODOS PARA ABRIR FORMULARIOS ============

        private void AbrirRegistrarEntrada()
        {
            try
            {
                var form = new RegistrarEntradaForm(_registryService);
                form.ShowDialog();
                LoadDashboardData();  // ✅ Recarga al cerrar
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private void AbrirRegistrarSalida()
        {
            try
            {
                var form = new RegistrarSalidaForm(_registryService, _tariffService, _paymentService);
                form.ShowDialog();
                LoadDashboardData();  // ✅ Recarga al cerrar
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private void AbrirReporteDiario()
        {
            try
            {
                var form = new ReporteDiarioForm(_reportService, _registryService);
                form.ShowDialog();
                LoadDashboardData();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private void AbrirGestionTarifas()
        {
            try
            {
                var form = new GestionTarifasForm(_tariffService);
                form.ShowDialog();
                LoadDashboardData();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private void AbrirHistorial()
        {
            try
            {
                var form = new HistorialCompletoForm(_registryService);
                form.ShowDialog();
                LoadDashboardData();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }
    }
}