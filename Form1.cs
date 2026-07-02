using System.Collections.Generic;
using System.Linq;

namespace AgendaElectronica
{
    public partial class Form1 : Form
    {
        List<Persona> agenda = new List<Persona>();
        public Form1()
        {
            InitializeComponent();
            cmbGenero.Items.Add("Masculino");
            cmbGenero.Items.Add("Femenino");

            cmbEstadoCivil.Items.Add("Soltero/a");
            cmbEstadoCivil.Items.Add("Casado/a");
            cmbEstadoCivil.Items.Add("Divorciado/a");
            cmbEstadoCivil.Items.Add("Viudo/a");
        }
        private void ActualizarTabla()
        {
            dgvAgenda.DataSource = null;
            dgvAgenda.DataSource = agenda;

            dgvAgenda.AutoGenerateColumns = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Persona p = new Persona();

            p.Nombre = txtNombre.Text;
            p.Apellido = txtApellido.Text;
            p.Direccion = txtDireccion.Text;
            p.Movil = txtMovil.Text;
            p.Telefono = txtTelefono.Text;
            p.Correo = txtCorreo.Text;

            agenda.Add(p);

            ActualizarTabla();

            MessageBox.Show("Registro agregado correctamente");
        }

        private void textNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbEstadoCivil_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Persona persona = agenda.FirstOrDefault(
        x => x.Nombre == txtNombre.Text);

            if (persona != null)
            {
                txtApellido.Text = persona.Apellido;
                txtDireccion.Text = persona.Direccion;
                txtMovil.Text = persona.Movil;
                txtTelefono.Text = persona.Telefono;
                txtCorreo.Text = persona.Correo;

                cmbGenero.Text = persona.Genero;
                cmbEstadoCivil.Text = persona.EstadoCivil;

                if (DateTime.TryParse(persona.FechaNacimiento, out DateTime fecha))
                {
                    dtpFecha.Value = fecha;
                }
                else
                {
                    dtpFecha.Value = DateTime.Now;
                }

                MessageBox.Show("Registro encontrado");
            }
            else
            {
                MessageBox.Show("No se encontró el registro");

            }
        }
        private void btnModificar_Click(object sender, EventArgs e)
        {
            Persona persona = agenda.FirstOrDefault(x =>
         x.Nombre.Trim().ToLower() == txtNombre.Text.Trim().ToLower());

            if (persona != null)
            {
                persona.Apellido = txtApellido.Text;
                persona.Direccion = txtDireccion.Text;
                persona.Movil = txtMovil.Text;
                persona.Telefono = txtTelefono.Text;
                persona.Correo = txtCorreo.Text;

                persona.Genero = cmbGenero.Text;
                persona.EstadoCivil = cmbEstadoCivil.Text;

                persona.FechaNacimiento = dtpFecha.Value.ToShortDateString();

                ActualizarTabla();

                MessageBox.Show("Registro modificado correctamente");
            }
            else
            {
                MessageBox.Show("No se encontró el registro");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Persona persona = agenda.FirstOrDefault(x =>
           x.Nombre.Trim().ToLower() == txtNombre.Text.Trim().ToLower());

            if (persona != null)
            {
                agenda.Remove(persona);
                ActualizarTabla();
                MessageBox.Show("Registro eliminado");
            }
            else
            {
                MessageBox.Show("No se encontró el registro");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtDireccion.Text = "";
            txtMovil.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";

            cmbGenero.SelectedIndex = -1;
            cmbEstadoCivil.SelectedIndex = -1;

            dtpFecha.Value = DateTime.Now;
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dgvAgenda_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNombre.Text = dgvAgenda.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtApellido.Text = dgvAgenda.Rows[e.RowIndex].Cells[1].Value.ToString();
                dtpFecha.Value = Convert.ToDateTime(dgvAgenda.Rows[e.RowIndex].Cells[2].Value);
                txtDireccion.Text = dgvAgenda.Rows[e.RowIndex].Cells[3].Value.ToString();
                cmbGenero.Text = dgvAgenda.Rows[e.RowIndex].Cells[4].Value.ToString();
                cmbEstadoCivil.Text = dgvAgenda.Rows[e.RowIndex].Cells[5].Value.ToString();
                txtMovil.Text = dgvAgenda.Rows[e.RowIndex].Cells[6].Value.ToString();
                txtTelefono.Text = dgvAgenda.Rows[e.RowIndex].Cells[7].Value.ToString();
                txtCorreo.Text = dgvAgenda.Rows[e.RowIndex].Cells[8].Value.ToString();
            }
        }
    }
}
