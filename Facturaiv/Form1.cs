using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Facturaiv
{
    public partial class Form1 : Form
    {
        private ComboBox cmbProductos;
        private TextBox txtCantidad;
        private Button btnAgregar;
        private Button btnCalcular;
        private Button btnLimpiar;
        private DataGridView dgvFactura;

        private Label lblSubtotal;
        private Label lblIva;
        private Label lblDescuento;
        private Label lblTotalFinal;

        private Dictionary<string, double> productos = new Dictionary<string, double>()
        {
            {"Arroz", 50},
            {"Frijoles", 30},
            {"Carne Asada", 80},
            {"Maíz", 30},
            {"Leche", 60}
        };

        private double subtotal = 0;

        public Form1()
        {
            InitializeComponent();
            InicializarFormulario();
            CargarProductos();
        }

        private void InicializarFormulario()
        {
            this.Text = "Sistema de Factura";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label titulo = new Label();
            titulo.Text = "FACTURA DE PRODUCTOS";
            titulo.Font = new Font("Arial", 16, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Location = new Point(260, 20);

            Label lblProducto = new Label();
            lblProducto.Text = "Producto:";
            lblProducto.Location = new Point(50, 80);
            lblProducto.AutoSize = true;

            cmbProductos = new ComboBox();
            cmbProductos.Location = new Point(130, 75);
            cmbProductos.Size = new Size(200, 30);
            cmbProductos.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblCantidad = new Label();
            lblCantidad.Text = "Cantidad:";
            lblCantidad.Location = new Point(360, 80);
            lblCantidad.AutoSize = true;

            txtCantidad = new TextBox();
            txtCantidad.Location = new Point(430, 75);
            txtCantidad.Size = new Size(100, 30);

            btnAgregar = new Button();
            btnAgregar.Text = "Agregar";
            btnAgregar.Location = new Point(550, 72);
            btnAgregar.Size = new Size(80, 30);
            btnAgregar.Click += btnAgregar_Click;

            btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(650, 72);
            btnCalcular.Size = new Size(80, 30);
            btnCalcular.Click += btnCalcular_Click;

            dgvFactura = new DataGridView();
            dgvFactura.Location = new Point(50, 130);
            dgvFactura.Size = new Size(760, 250);
            dgvFactura.AllowUserToAddRows = false;
            dgvFactura.ReadOnly = true;
            dgvFactura.RowHeadersVisible = false;
            dgvFactura.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFactura.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvFactura.Columns.Add("Producto", "Producto");
            dgvFactura.Columns.Add("Precio", "Precio");
            dgvFactura.Columns.Add("Cantidad", "Cantidad");
            dgvFactura.Columns.Add("Total", "Total");

            lblSubtotal = new Label();
            lblSubtotal.Text = "Subtotal: C$ 0.00";
            lblSubtotal.Location = new Point(50, 420);
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Arial", 11, FontStyle.Bold);

            lblIva = new Label();
            lblIva.Text = "IVA (15%): C$ 0.00";
            lblIva.Location = new Point(50, 450);
            lblIva.AutoSize = true;
            lblIva.Font = new Font("Arial", 11, FontStyle.Bold);

            lblDescuento = new Label();
            lblDescuento.Text = "Descuento (17%): C$ 0.00";
            lblDescuento.Location = new Point(50, 480);
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Arial", 11, FontStyle.Bold);

            lblTotalFinal = new Label();
            lblTotalFinal.Text = "Total Final: C$ 0.00";
            lblTotalFinal.Location = new Point(50, 510);
            lblTotalFinal.AutoSize = true;
            lblTotalFinal.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTotalFinal.ForeColor = Color.DarkBlue;

            btnLimpiar = new Button();
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(650, 480);
            btnLimpiar.Size = new Size(100, 35);
            btnLimpiar.Click += btnLimpiar_Click;

            this.Controls.Add(titulo);
            this.Controls.Add(lblProducto);
            this.Controls.Add(cmbProductos);
            this.Controls.Add(lblCantidad);
            this.Controls.Add(txtCantidad);
            this.Controls.Add(btnAgregar);
            this.Controls.Add(btnCalcular);
            this.Controls.Add(dgvFactura);
            this.Controls.Add(lblSubtotal);
            this.Controls.Add(lblIva);
            this.Controls.Add(lblDescuento);
            this.Controls.Add(lblTotalFinal);
            this.Controls.Add(btnLimpiar);
        }

        private void CargarProductos()
        {
            foreach (var producto in productos.Keys)
            {
                cmbProductos.Items.Add(producto);
            }

            cmbProductos.SelectedIndex = 0;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Cantidad inválida");
                return;
            }

            string producto = cmbProductos.SelectedItem.ToString();
            double precio = productos[producto];
            double total = precio * cantidad;

            dgvFactura.Rows.Add(
                producto,
                precio.ToString("0.00"),
                cantidad,
                total.ToString("0.00")
            );

            subtotal += total;
            txtCantidad.Clear();
            txtCantidad.Focus();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double iva = subtotal * 0.15;
            double descuento = subtotal * 0.17;
            double totalFinal = subtotal + iva - descuento;

            lblSubtotal.Text = $"Subtotal: C$ {subtotal:0.00}";
            lblIva.Text = $"IVA (15%): C$ {iva:0.00}";
            lblDescuento.Text = $"Descuento (17%): C$ {descuento:0.00}";
            lblTotalFinal.Text = $"Total Final: C$ {totalFinal:0.00}";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvFactura.Rows.Clear();
            subtotal = 0;

            lblSubtotal.Text = "Subtotal: C$ 0.00";
            lblIva.Text = "IVA (15%): C$ 0.00";
            lblDescuento.Text = "Descuento (17%): C$ 0.00";
            lblTotalFinal.Text = "Total Final: C$ 0.00";

            txtCantidad.Clear();
            cmbProductos.SelectedIndex = 0;
            txtCantidad.Focus();
        }
    }
}