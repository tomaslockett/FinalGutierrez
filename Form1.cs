using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FinalGutierrez
{
    public partial class Form1 : Form
    {
        BLL.Cliente gestorCliente = new BLL.Cliente();
        BLL.Compra gestorCompra = new BLL.Compra();
        BLL.Producto gestorProducto = new BLL.Producto();

        List<BE.Cliente> clientes = new List<BE.Cliente>();
        //List<BE.Producto> productos = new List<BE.Producto>();
        List<BE.Compra> compras = new List<BE.Compra>();

        BE.Cliente clienteSeleccionado = null;
        //BE.Producto productoSelecciondo = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Enlazar();
        }
        public void Enlazar()
        {
            // Limpiar controles
            dataGridViewClientes.DataSource = null;
            dataGridViewCompras.DataSource = null;
            comboBoxProductos.SelectedItem = null;
            textBoxNombreCliente.Text = "";
            textBoxCantidad.Text = "";

            // Cargar datos izquierda
            clientes = gestorCliente.Listar();
            dataGridViewClientes.DataSource = clientes;

            // Cargar datos derecha
            comboBoxProductos.DataSource = gestorProducto.Listar();

            // Si hay uno seleccionado, mostrar sus datos
            if (clienteSeleccionado != null)
            {
                textBoxNombreCliente.Text = clienteSeleccionado.Nombre;
                compras = gestorCompra.ListarComprasCliente(clienteSeleccionado);
                dataGridViewCompras.DataSource = compras;
            }
        }

        private void buttonAlta_Click(object sender, EventArgs e)
        {
            // VALIDACIONES
            if (String.IsNullOrEmpty(textBoxNombreCliente.Text))
            {
                MessageBox.Show("Es necesario definir nombre");
                return;
            }


            // ------------------------------------------------------
            // LOGICA DE ALTA
            BE.Cliente cliente = new BE.Cliente();
            cliente.Nombre = textBoxNombreCliente.Text;
            gestorCliente.Grabar(cliente);
            clienteSeleccionado = cliente;

            // ------------------------------------------------------
            // RESFRECO EN PANTALLA
            Enlazar();
        }

        private void buttonBaja_Click(object sender, EventArgs e)
        {
            // VALIDACIONES
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar uno para borrar");
            }

            // ------------------------------------------------------
            // LOGICA DE BAJA
            gestorCliente.Borrar(clienteSeleccionado);
            clienteSeleccionado = null;

            // ------------------------------------------------------
            // RESFRECO EN PANTALLA
            Enlazar();
        }

        private void buttonModificacion_Click(object sender, EventArgs e)
        {
            // VALIDACIONES
            if (String.IsNullOrEmpty(textBoxNombreCliente.Text))
            {
                MessageBox.Show("Es necesario ingresar nombre");
                return;
            }

            // ------------------------------------------------------
            // LOGICA DE MODIFICACION
            clienteSeleccionado.Nombre = textBoxNombreCliente.Text;
            gestorCliente.Grabar(clienteSeleccionado);

            // ------------------------------------------------------
            // RESFRECO EN PANTALLA
            Enlazar();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            clienteSeleccionado = dataGridViewClientes.Rows[e.RowIndex].DataBoundItem as BE.Cliente;
            textBoxNombreCliente.Text = clienteSeleccionado.Nombre;
            //comboBoxTipo.SelectedItem = clienteSeleccionada.Tipo.ToString();
            //textBoxMonto.Text = clienteSeleccionada.Monto.ToString();
            //dateTimePickerValidez.Value = clienteSeleccionada.FechaValidez;

            Enlazar();
        }

        // ALTA COMPRA
        private void buttonAltaCompra_Click(object sender, EventArgs e)
        {
            // TODO: VALIDAR CLIENTE SELECCIONADO
           

            if (comboBoxProductos.SelectedItem == null)
            {
                MessageBox.Show("Es necesario elegir un producto");
                return;
            }

            if(String.IsNullOrEmpty(textBoxCantidad.Text))
            {
                MessageBox.Show("Es necesario seleccionar cantidad");
                return;
            }

            // ------------------------------------------------------
            // LOGICA DE ALTA
            //BE.Cliente cliente = new BE.Cliente();
            //BE.Producto producto = new BE.Producto();
            BE.Compra compra = new BE.Compra();

            // TODORELOCO
            //cliente.Nombre = textBoxNombreCliente.Text;
            compra.Cliente = clienteSeleccionado;
            compra.Producto = (BE.Producto)comboBoxProductos.SelectedItem;
            compra.Cantidad = int.Parse(textBoxCantidad.Text);
            gestorCompra.Grabar(compra);

            //productoSelecciondo = null;

            //clienteSeleccionado = null;

            // ------------------------------------------------------
            // RESFRECO EN PANTALLA
            Enlazar();

        }
    }
}
