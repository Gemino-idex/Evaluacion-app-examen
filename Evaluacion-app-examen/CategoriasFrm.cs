using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Evaluacion_app_examen.Modelos;

namespace Evaluacion_app_examen
{
    public partial class CategoriasFrm : Form
    {
        int cliente_id = 0;
        public CategoriasFrm()
        {
            InitializeComponent();
        }

        private void CategoriasFrm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Categorias.Obtener();
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["id"].Visible = false;
            }
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            string nombres = txtnombre.Text;
            bool resultado = false;
            if (cliente_id == 0)
            {
                resultado = Categorias.Crear(nombres);
            }
            else
            {
                resultado = Categorias.Editar(cliente_id, nombres);
            }
            if (resultado)
            {
                MessageBox.Show("Operacion Realizada Correctamente");
            }
            dataGridView1.DataSource = Categorias.Obtener();
            limpiar();
        }
        private void limpiar()
        {
            txtnombre.Clear();
            txtnombre.Focus();
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            txtnombre.Text = dataGridView1.CurrentRow.Cells["nombres"].Value.ToString();
            cliente_id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value.ToString());
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value.ToString());
            bool resultado = Categorias.Eliminar(id);
            if (resultado)
            {
                MessageBox.Show("Cliente Eliminado Correctamente");
            }
            dataGridView1.DataSource = Categorias.Obtener();
            limpiar();
        }
    }
}
