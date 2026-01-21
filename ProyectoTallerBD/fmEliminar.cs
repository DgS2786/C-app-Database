using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoTallerBD
{
    public partial class fmEliminar : Form
    {
        public fmEliminar()
        {
            InitializeComponent();

            if(Program.OpEmpleado == 4 || Program.OpDepartamento == 4 || Program.OpPuesto == 4)
            {
                btCancelar.Text = "Terminar consulta";
                btClear.Hide();
            }

            if (Program.OpEmpleado == 2)
            {
                btCancelar.Text = "Cancelar Operación";
                btClear.Show();
            }
        }
        Conecta conectar = new Conecta();
        private void btClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Esta seguro de eliminar este usuario? Este cambio no se puede revertir", "Advertencia",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "delete from empleado where idEmpleado = @id;";
                MySqlCommand Borrar = new MySqlCommand(query, conectar.establecerConexion());
                Borrar.Parameters.AddWithValue("@id", Program.idBorrar);
                Borrar.ExecuteNonQuery();

                Program.mensaje2 = 1;
                conectar.Desconectar();
                Program.mensaje2 = 0;

                MessageBox.Show("Operación Realizada con éxito, Cerrando Ventana", "Advertencia",
                         MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
            else
            {
                MessageBox.Show("Operación Cancelada, Cerrando Ventana", "Advertencia",
                         MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Se cerrara la ventana actual, ¿Esta seguro?", "Advertencia",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {
                MessageBox.Show("Se continuára en la ventana actual", "Advertencia",
                         MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
