using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Capa_Entidad;
using Capa_Negocio;

namespace AplcacionCRUDItla
{
    public partial class Form1 : Form
    {
        ClassEntidad objent = new ClassEntidad();
        ClassNegocio objneg = new ClassNegocio();

        public Form1()
        {
            InitializeComponent();
        }


        void mantenimiento(String accion)
        {
            objent.IdContacto = codigotextBox.Text;
            objent.nombre = nombretextBox.Text;
            objent.telefono = telefonotextBox.Text;
            objent.email = emailtextBox.Text;
            objent.accion = accion;
            String men = objneg.N_mantenimiento_contactos(objent);
            MessageBox.Show(men, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        void limpiar()
        {
            codigotextBox.Clear();
            nombretextBox.Clear();
            telefonotextBox.Clear();
            emailtextBox.Clear();
            codigotextBox.Focus();
            dataGridView1.DataSource = objneg.N_listar_contactos();
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void registrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (codigotextBox.Text == "")
            {
                if (MessageBox.Show($"¿Deseas registrar a {nombretextBox.Text}?", "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                {
                    mantenimiento("1");
                    limpiar();
                }
            }
        }

        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (codigotextBox.Text != "")
            {
                if (MessageBox.Show($"�Deseas modificar a ${nombretextBox.Text}?", "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                {
                    mantenimiento("2");
                    limpiar();
                }
            }
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (codigotextBox.Text != "")
            {
                if (MessageBox.Show($"�Deseas eliminar a ${nombretextBox.Text}?", "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                {
                    mantenimiento("3");
                    limpiar();
                }
            }
        }

        private void BuscartextBox_TextChanged(object sender, EventArgs e)
        {
            if (BuscartextBox.Text != "")
            {
                objent.nombre = BuscartextBox.Text;
                DataTable dt = new DataTable();
                dt = objneg.N_buscar_contactos(objent);
                dataGridView1.DataSource = dt;
            }
            else
            {
                dataGridView1.DataSource = objneg.N_listar_contactos();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int fila = dataGridView1.CurrentCell.RowIndex;

            codigotextBox.Text = dataGridView1.Rows[fila].Cells[0].Value.ToString();
            nombretextBox.Text = dataGridView1.Rows[fila].Cells[1].Value.ToString();
            telefonotextBox.Text = dataGridView1.Rows[fila].Cells[2].Value.ToString();
            emailtextBox.Text = dataGridView1.Rows[fila].Cells[3].Value.ToString();

        }
    }
}
