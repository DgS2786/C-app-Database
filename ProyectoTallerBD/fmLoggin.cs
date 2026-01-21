using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace ProyectoTallerBD
{
    public partial class fmLoggin : Form
    {
        public fmLoggin()
        {
            InitializeComponent();
        }

     




        private void bt1_Click(object sender, EventArgs e)
        {

                Program.mensaje = 0;
                Program.mensaje2 = 0;
                Program.user = txtUser.Text;
                Program.password = txtPass.Text;
                Conecta conectar = new Conecta();
                conectar.establecerConexion();
            if(Program.valido == 0)
            {
                Program.logg.Hide();
                fmPrincipal fm2 = new fmPrincipal();
                fm2.StartPosition = FormStartPosition.CenterScreen;
                fm2.Show();
            }

            txtUser.Clear();
            txtPass.Clear();
            txtUser.Text = "Usuario";
            txtPass.Text = "Contraseña";
            txtPass.UseSystemPasswordChar = false;





        }

        private void pbCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fmLoggin_Load(object sender, EventArgs e)
        {

        }

        private void txtUser_Enter(object sender, EventArgs e)
        {
            if(txtUser.Text == "Usuario")
            {
                txtUser.Text = "";
                
            }
        }

        private void txtUser_Leave(object sender, EventArgs e)
        {
            if (txtUser.Text == "")
            {
                txtUser.Text = "Usuario";

            }
        }
        private void txtPass_Enter_1(object sender, EventArgs e)
        {
            if (txtPass.Text == "Contraseña")
            {
                txtPass.Text = "";
                txtPass.UseSystemPasswordChar = true;

            }
        }

        private void txtPass_Leave_1(object sender, EventArgs e)
        {
            if (txtPass.Text == "")
            {
                txtPass.Text = "Contraseña";
                txtPass.UseSystemPasswordChar = false;

            }
        }
    }
}
