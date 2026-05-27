using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;
using ParqueaderoCocorna.Service;

namespace ParqueaderoCocorna.Presentation.Forms
{
    public class HistorialCompletoForm : Form
    {
        private RegistryService _registryService;
        private List<Registry> _todosLosRegistros;

        // Labels de las 4 tarjetas superiores (campos de clase para actualizarlos)
        private Label labelTotalRegistros;
        private Label labelActivos;
        private Label labelSalidos;
        private Label labelTotalRecaudado;

        // Controles de filtros
        private TextBox txtBuscarPlaca;
        private ComboBox cmbTipoVehiculo;
        private ComboBox cmbEstado;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private CheckBox chkUsarFiltroFecha;
        private DataGridView gridResultados;

        public HistorialCompletoForm(RegistryService registryService)
        {
            _registryService = registryService;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Historial Completo - Parqueadero Cocorna";
            this.Width = 1400;
            this.Height = 850;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.AutoScroll = true;

            // ============ HEADER ============
            var panelHeader = new Panel();
            panelHeader.BackColor = Color.White;
            panelHeader.Height = 70;
            panelHeader.Dock = DockStyle.Top;

            var labelLogo = new Label();
            labelLogo.Text = "🅿 Parqueadero Cocorna";
            labelLogo.Font = new Font("Arial", 14, FontStyle.Bold);
            labelLogo.ForeColor = Color.FromArgb(40, 40, 40);
            labelLogo.Location = new Point(30, 20);
            labelLogo.AutoSize = true;
            panelHeader.Controls.Add(labelLogo);

            var btnInicio = new Button();
            btnInicio.Text = "🏠 Inicio";
            btnInicio.Location = new Point(1180, 18);
            btnInicio.Width = 90;
            btnInicio.Height = 35;
            btnInicio.BackColor = Color.White;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnInicio.Click += (s, e) => this.Close();
            panelHeader.Controls.Add(btnInicio);

            var btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(1280, 18);
            btnCerrar.Width = 90;
            btnCerrar.Height = 35;
            btnCerrar.BackColor = Color.FromArgb(220, 53, 69);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Arial", 9, FontStyle.Bold);
            btnCerrar.Click += (s, e) => this.Close();
            panelHeader.Controls.Add(btnCerrar);

            this.Controls.Add(panelHeader);

            // ============ TÍTULO ============
            var labelTitulo = new Label();
            labelTitulo.Text = "Historial Completo";
            labelTitulo.Font = new Font("Arial", 22, FontStyle.Bold);
            labelTitulo.ForeColor = Color.FromArgb(40, 40, 40);
            labelTitulo.Location = new Point(30, 85);
            labelTitulo.AutoSize = true;
            this.Controls.Add(labelTitulo);

            var labelSubtitulo = new Label();
            labelSubtitulo.Text = "Consulte todos los registros del parqueadero";
            labelSubtitulo.Font = new Font("Arial", 10);
            labelSubtitulo.ForeColor = Color.FromArgb(120, 120, 120);
            labelSubtitulo.Location = new Point(30, 130);
            labelSubtitulo.AutoSize = true;
            this.Controls.Add(labelSubtitulo);

            // ============ TARJETAS DE ESTADÍSTICAS ============
            var card1 = CrearTarjeta("Total Registros", "0", Color.FromArgb(33, 150, 243), 30, 160);
            labelTotalRegistros = (Label)card1.Controls["value"];
            this.Controls.Add(card1);

            var card2 = CrearTarjeta("Activos", "0", Color.FromArgb(255, 193, 7), 360, 160);
            labelActivos = (Label)card2.Controls["value"];
            this.Controls.Add(card2);

            var card3 = CrearTarjeta("Salidos", "0", Color.FromArgb(76, 175, 80), 690, 160);
            labelSalidos = (Label)card3.Controls["value"];
            this.Controls.Add(card3);

            var card4 = CrearTarjeta("Total Recaudado", "$0", Color.FromArgb(156, 39, 176), 1020, 160);
            labelTotalRecaudado = (Label)card4.Controls["value"];
            this.Controls.Add(card4);

            // ============ FILTROS DE BÚSQUEDA ============
            var labelFiltros = new Label();
            labelFiltros.Text = "Filtros de Búsqueda";
            labelFiltros.Font = new Font("Arial", 12, FontStyle.Bold);
            labelFiltros.ForeColor = Color.FromArgb(40, 40, 40);
            labelFiltros.Location = new Point(30, 300);
            labelFiltros.AutoSize = true;
            this.Controls.Add(labelFiltros);

            var labelFiltrosDesc = new Label();
            labelFiltrosDesc.Text = "Filtre los registros por diferentes criterios";
            labelFiltrosDesc.Font = new Font("Arial", 9);
            labelFiltrosDesc.ForeColor = Color.FromArgb(120, 120, 120);
            labelFiltrosDesc.Location = new Point(30, 325);
            labelFiltrosDesc.AutoSize = true;
            this.Controls.Add(labelFiltrosDesc);

            // Panel contenedor de filtros (fondo blanco)
            var panelFiltros = new Panel();
            panelFiltros.Location = new Point(30, 350);
            panelFiltros.Size = new Size(1320, 140);
            panelFiltros.BackColor = Color.White;
            panelFiltros.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelFiltros);

            // -------- FILA 1: Placa, Tipo, Estado --------
            var lblPlaca = new Label();
            lblPlaca.Text = "Buscar por Placa";
            lblPlaca.Font = new Font("Arial", 9);
            lblPlaca.ForeColor = Color.FromArgb(80, 80, 80);
            lblPlaca.Location = new Point(20, 15);
            lblPlaca.AutoSize = true;
            panelFiltros.Controls.Add(lblPlaca);

            txtBuscarPlaca = new TextBox();
            txtBuscarPlaca.Location = new Point(20, 38);
            txtBuscarPlaca.Width = 280;
            txtBuscarPlaca.Font = new Font("Arial", 10);
            txtBuscarPlaca.PlaceholderText = "Ej: ABC123";
            txtBuscarPlaca.TextChanged += (s, e) => AplicarFiltros();
            panelFiltros.Controls.Add(txtBuscarPlaca);

            var lblTipo = new Label();
            lblTipo.Text = "Tipo de Vehículo";
            lblTipo.Font = new Font("Arial", 9);
            lblTipo.ForeColor = Color.FromArgb(80, 80, 80);
            lblTipo.Location = new Point(330, 15);
            lblTipo.AutoSize = true;
            panelFiltros.Controls.Add(lblTipo);

            cmbTipoVehiculo = new ComboBox();
            cmbTipoVehiculo.Location = new Point(330, 38);
            cmbTipoVehiculo.Width = 280;
            cmbTipoVehiculo.Font = new Font("Arial", 10);
            cmbTipoVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoVehiculo.Items.AddRange(new object[] { "Todos los tipos", "Motorcycle", "Car", "Bus" });
            cmbTipoVehiculo.SelectedIndex = 0;
            cmbTipoVehiculo.SelectedIndexChanged += (s, e) => AplicarFiltros();
            panelFiltros.Controls.Add(cmbTipoVehiculo);

            var lblEstado = new Label();
            lblEstado.Text = "Estado";
            lblEstado.Font = new Font("Arial", 9);
            lblEstado.ForeColor = Color.FromArgb(80, 80, 80);
            lblEstado.Location = new Point(640, 15);
            lblEstado.AutoSize = true;
            panelFiltros.Controls.Add(lblEstado);

            cmbEstado = new ComboBox();
            cmbEstado.Location = new Point(640, 38);
            cmbEstado.Width = 280;
            cmbEstado.Font = new Font("Arial", 10);
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.AddRange(new object[] { "Todos", "Active", "Finalized" });
            cmbEstado.SelectedIndex = 0;
            cmbEstado.SelectedIndexChanged += (s, e) => AplicarFiltros();
            panelFiltros.Controls.Add(cmbEstado);

            // -------- FILA 2: Rango de Fechas --------
            chkUsarFiltroFecha = new CheckBox();
            chkUsarFiltroFecha.Text = "Filtrar por Rango de Fechas (Entrada o Salida)";
            chkUsarFiltroFecha.Location = new Point(20, 80);
            chkUsarFiltroFecha.Font = new Font("Arial", 9, FontStyle.Bold);
            chkUsarFiltroFecha.ForeColor = Color.FromArgb(40, 40, 40);
            chkUsarFiltroFecha.AutoSize = true;
            chkUsarFiltroFecha.CheckedChanged += (s, e) =>
            {
                dtpDesde.Enabled = chkUsarFiltroFecha.Checked;
                dtpHasta.Enabled = chkUsarFiltroFecha.Checked;
                AplicarFiltros();
            };
            panelFiltros.Controls.Add(chkUsarFiltroFecha);

            var lblDesde = new Label();
            lblDesde.Text = "Desde:";
            lblDesde.Font = new Font("Arial", 9);
            lblDesde.ForeColor = Color.FromArgb(80, 80, 80);
            lblDesde.Location = new Point(330, 105);
            lblDesde.AutoSize = true;
            panelFiltros.Controls.Add(lblDesde);

            dtpDesde = new DateTimePicker();
            dtpDesde.Location = new Point(380, 102);
            dtpDesde.Width = 200;
            dtpDesde.Font = new Font("Arial", 10);
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Value = DateTime.Now.AddDays(-30);
            dtpDesde.Enabled = false;
            dtpDesde.ValueChanged += (s, e) => { if (chkUsarFiltroFecha.Checked) AplicarFiltros(); };
            panelFiltros.Controls.Add(dtpDesde);

            var lblHasta = new Label();
            lblHasta.Text = "Hasta:";
            lblHasta.Font = new Font("Arial", 9);
            lblHasta.ForeColor = Color.FromArgb(80, 80, 80);
            lblHasta.Location = new Point(600, 105);
            lblHasta.AutoSize = true;
            panelFiltros.Controls.Add(lblHasta);

            dtpHasta = new DateTimePicker();
            dtpHasta.Location = new Point(650, 102);
            dtpHasta.Width = 200;
            dtpHasta.Font = new Font("Arial", 10);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Value = DateTime.Now;
            dtpHasta.Enabled = false;
            dtpHasta.ValueChanged += (s, e) => { if (chkUsarFiltroFecha.Checked) AplicarFiltros(); };
            panelFiltros.Controls.Add(dtpHasta);

            var btnLimpiarFecha = new Button();
            btnLimpiarFecha.Text = "🔄 Limpiar Fecha";
            btnLimpiarFecha.Location = new Point(880, 100);
            btnLimpiarFecha.Width = 140;
            btnLimpiarFecha.Height = 30;
            btnLimpiarFecha.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiarFecha.ForeColor = Color.White;
            btnLimpiarFecha.FlatStyle = FlatStyle.Flat;
            btnLimpiarFecha.Font = new Font("Arial", 9);
            btnLimpiarFecha.Click += (s, e) =>
            {
                chkUsarFiltroFecha.Checked = false;
                dtpDesde.Value = DateTime.Now.AddDays(-30);
                dtpHasta.Value = DateTime.Now;
            };
            panelFiltros.Controls.Add(btnLimpiarFecha);

            // ============ TABLA DE RESULTADOS ============
            var labelResultados = new Label();
            labelResultados.Text = "Resultados";
            labelResultados.Font = new Font("Arial", 12, FontStyle.Bold);
            labelResultados.ForeColor = Color.FromArgb(40, 40, 40);
            labelResultados.Location = new Point(30, 510);
            labelResultados.AutoSize = true;
            this.Controls.Add(labelResultados);

            var labelResultadosDesc = new Label();
            labelResultadosDesc.Text = "Lista completa de vehículos registrados";
            labelResultadosDesc.Font = new Font("Arial", 9);
            labelResultadosDesc.ForeColor = Color.FromArgb(120, 120, 120);
            labelResultadosDesc.Location = new Point(30, 535);
            labelResultadosDesc.AutoSize = true;
            this.Controls.Add(labelResultadosDesc);

            gridResultados = new DataGridView();
            gridResultados.Location = new Point(30, 560);
            gridResultados.Size = new Size(1320, 240);
            gridResultados.BackgroundColor = Color.White;
            gridResultados.BorderStyle = BorderStyle.FixedSingle;
            gridResultados.AllowUserToAddRows = false;
            gridResultados.AllowUserToDeleteRows = false;
            gridResultados.ReadOnly = true;
            gridResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridResultados.RowHeadersVisible = false;
            gridResultados.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            gridResultados.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            gridResultados.ColumnHeadersHeight = 35;
            gridResultados.EnableHeadersVisualStyles = false;
            gridResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            gridResultados.Columns.Add("Placa", "Placa");
            gridResultados.Columns.Add("Tipo", "Tipo");
            gridResultados.Columns.Add("FechaEntrada", "Fecha Entrada");
            gridResultados.Columns.Add("HoraEntrada", "Hora Entrada");
            gridResultados.Columns.Add("HoraSalida", "Hora Salida");
            gridResultados.Columns.Add("Duracion", "Duración");
            gridResultados.Columns.Add("Estado", "Estado");
            gridResultados.Columns.Add("Total", "Total");

            this.Controls.Add(gridResultados);

            // Cargar datos al iniciar
            this.Load += (s, e) => CargarDatos();
        }

        // ============ MÉTODO PARA CREAR TARJETAS ============
        private Panel CrearTarjeta(string titulo, string valor, Color color, int left, int top)
        {
            var card = new Panel();
            card.Location = new Point(left, top);
            card.Size = new Size(310, 110);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;

            // Borde izquierdo colorido
            var borderPanel = new Panel();
            borderPanel.BackColor = color;
            borderPanel.Width = 6;
            borderPanel.Dock = DockStyle.Left;
            card.Controls.Add(borderPanel);

            var lblTitulo = new Label();
            lblTitulo.Text = titulo;
            lblTitulo.Font = new Font("Arial", 10);
            lblTitulo.ForeColor = Color.FromArgb(100, 100, 100);
            lblTitulo.Location = new Point(25, 15);
            lblTitulo.AutoSize = true;
            card.Controls.Add(lblTitulo);

            var lblValor = new Label();
            lblValor.Name = "value";
            lblValor.Text = valor;
            lblValor.Font = new Font("Arial", 24, FontStyle.Bold);
            lblValor.ForeColor = color;
            lblValor.Location = new Point(25, 45);
            lblValor.AutoSize = true;
            card.Controls.Add(lblValor);

            // Borde gris
            card.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(220, 220, 220)), 0, 0, card.Width - 1, card.Height - 1);
            };

            return card;
        }

        // ============ CARGAR DATOS DESDE BD ============
        private void CargarDatos()
        {
            try
            {
                _todosLosRegistros = _registryService.GetAll();
                AplicarFiltros();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error al cargar historial: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============ APLICAR FILTROS Y RECARGAR TABLA + TARJETAS ============
        private void AplicarFiltros()
        {
            if (_todosLosRegistros == null) return;

            IEnumerable<Registry> filtrados = _todosLosRegistros;

            // 1️⃣ FILTRO POR PLACA
            if (!string.IsNullOrWhiteSpace(txtBuscarPlaca.Text))
            {
                string buscar = txtBuscarPlaca.Text.Trim().ToUpper();
                filtrados = filtrados.Where(r =>
                    r.Vehicle != null && r.Vehicle.Plate != null &&
                    r.Vehicle.Plate.ToUpper().Contains(buscar));
            }

            // 2️⃣ FILTRO POR TIPO DE VEHÍCULO
            if (cmbTipoVehiculo.SelectedIndex > 0)
            {
                string tipoSeleccionado = cmbTipoVehiculo.SelectedItem.ToString();
                filtrados = filtrados.Where(r =>
                    r.Vehicle != null && r.Vehicle.Type.ToString() == tipoSeleccionado);
            }

            // 3️⃣ FILTRO POR ESTADO
            if (cmbEstado.SelectedIndex > 0)
            {
                string estadoSeleccionado = cmbEstado.SelectedItem.ToString();
                filtrados = filtrados.Where(r => r.Status.ToString() == estadoSeleccionado);
            }

            // 4️⃣ FILTRO POR RANGO DE FECHAS (Entrada O Salida)
            if (chkUsarFiltroFecha.Checked)
            {
                DateTime desde = dtpDesde.Value.Date;
                DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1); // Hasta el final del día

                filtrados = filtrados.Where(r =>
                    (r.EntryTime >= desde && r.EntryTime <= hasta) ||
                    (r.ExitTime.HasValue && r.ExitTime.Value >= desde && r.ExitTime.Value <= hasta)
                );
            }

            var lista = filtrados.ToList();

            // ============ ACTUALIZAR TARJETAS CON DATOS FILTRADOS ============
            ActualizarTarjetas(lista);

            // ============ ACTUALIZAR TABLA ============
            ActualizarTabla(lista);
        }

        // ============ ACTUALIZAR LAS 4 TARJETAS SUPERIORES ============
        private void ActualizarTarjetas(List<Registry> registros)
        {
            // Total de registros filtrados
            labelTotalRegistros.Text = registros.Count.ToString();

            // Activos en el filtro
            int activos = registros.Count(r => r.Status == RegistryStatus.Active);
            labelActivos.Text = activos.ToString();

            // Salidos (Finalizados) en el filtro
            int salidos = registros.Count(r => r.Status == RegistryStatus.Finalized);
            labelSalidos.Text = salidos.ToString();

            // Total recaudado en el filtro (suma AmountPaid de finalizados)
            decimal totalRecaudado = registros
                .Where(r => r.Status == RegistryStatus.Finalized && r.AmountPaid.HasValue)
                .Sum(r => r.AmountPaid.Value);

            labelTotalRecaudado.Text = $"${totalRecaudado:N2}";
        }

        // ============ ACTUALIZAR TABLA DE RESULTADOS ============
        private void ActualizarTabla(List<Registry> registros)
        {
            gridResultados.Rows.Clear();

            foreach (var r in registros.OrderByDescending(x => x.EntryTime))
            {
                string placa = r.Vehicle?.Plate ?? "-";
                string tipo = r.Vehicle?.Type.ToString() ?? "-";
                string fechaEntrada = r.EntryTime.ToString("d/M/yyyy");
                string horaEntrada = r.EntryTime.ToString("HH:mm tt").ToLower();
                string horaSalida = r.ExitTime.HasValue ? r.ExitTime.Value.ToString("HH:mm tt").ToLower() : "-";

                string duracion = "-";
                if (r.MinutesParked.HasValue)
                {
                    long minutos = r.MinutesParked.Value;
                    long horas = minutos / 60;
                    long mins = minutos % 60;
                    duracion = $"{horas}h {mins}m";
                }

                string estado = r.Status.ToString();
                string total = r.AmountPaid.HasValue ? $"${r.AmountPaid.Value:N0}" : "-";

                gridResultados.Rows.Add(placa, tipo, fechaEntrada, horaEntrada, horaSalida, duracion, estado, total);
            }
        }
    }
}