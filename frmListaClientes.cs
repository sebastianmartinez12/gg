using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmListaClientes : Form
    {
        private List<Cliente> clientes = new List<Cliente>();

        public frmListaClientes()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = clientes;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            frmClientes form = new frmClientes(clientes);
            form.ShowDialog();
            CargarClientes();
        }
    }

    public class Cliente
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
    }
}