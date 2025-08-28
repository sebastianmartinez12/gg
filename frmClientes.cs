using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmClientes : Form
    {
        private List<Cliente> clientes;

        public frmClientes(List<Cliente> lista)
        {
            InitializeComponent();
            clientes = lista;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                errorProvider1.SetError(txtNombre, "Ingrese un nombre");
                errorProvider1.SetError(txtApellido, "Ingrese un apellido");
                return;
            }

            Cliente c = new Cliente()
            {
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                Email = txtEmail.Text
            };
            clientes.Add(c);
            this.Close();
        }
    }
}