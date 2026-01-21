using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using MySql.Data.MySqlClient;

namespace ProyectoTallerBD
{
    public partial class fmPrincipal : Form
    {
        public fmPrincipal()
        {
            InitializeComponent();
            personalizar();

        }

        private void personalizar()
        {
            subMenuAltas.Visible = false;
            subMenuBajas.Visible = false;
            subMenuCambio.Visible = false;
            subMenuConsulta.Visible = false;
        }

        private void ocultar()
        {
            if (subMenuAltas.Visible == true)
            {
                subMenuAltas.Visible = false;
            }

            if (subMenuBajas.Visible == true)
            {
                subMenuBajas.Visible = false;
            }

            if (subMenuCambio.Visible == true)
            {
                subMenuCambio.Visible = false;
            }

            if (subMenuConsulta.Visible == true)
            {
                subMenuConsulta.Visible = false;
            }
        }
        private void mostrar(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                ocultar();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
            }
        }

        private void AbrirForm(object FormSecundario)
        {

            if (this.panGeneral.Controls.Count > 0)
                this.panGeneral.Controls.RemoveAt(0);

            Form fh = FormSecundario as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;

            this.panGeneral.Controls.Add(fh);
            this.panGeneral.Tag = fh;
            fh.Show();


        }
        private void pbCerrar_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("La aplicacion se cerrara, todo el trabajo no guardado se perdera ¿Esta seguro?", "Advertencia",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                MessageBox.Show("Operacion Cancelada", "Advertencia",
                         MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void pbMax_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            pbMax.Visible = false;
            pbRestaurar.Visible = true;
        }

        private void pbMin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pbRestaurar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            pbRestaurar.Visible = false;
            pbMax.Visible = true;
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);


        private void fmPrincipal_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void panTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }



        private void panGeneral_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btAlta_Click(object sender, EventArgs e)
        {
            Program.OpDepartamento = 0;
            Program.OpEmpleado = 0;
            Program.OpPuesto = 0;
            mostrar(subMenuAltas);
        }

        private void atEmpleado_Click(object sender, EventArgs e)
        {
            
            Program.OpEmpleado = 1;
            AbrirForm(new fmEmpleados());



        }

        private void atDepartamento_Click(object sender, EventArgs e)
        {
            Program.OpDepartamento = 1;
            AbrirForm(new fmDepartamentos());

        }

        private void atPuesto_Click(object sender, EventArgs e)
        {
            Program.OpPuesto = 1;
            AbrirForm(new fmPuestos());

        }

        private void btBaja_Click(object sender, EventArgs e)
        {
            Program.OpDepartamento = 0;
            Program.OpEmpleado = 0;
            Program.OpPuesto = 0;
            mostrar(subMenuBajas);
        }

        private void bjEmpleado_Click(object sender, EventArgs e)
        {
            Program.OpEmpleado = 2;
            AbrirForm(new fmEmpleados());


        }

        private void bjDepto_Click(object sender, EventArgs e)
        {
            Program.OpDepartamento = 2;
            AbrirForm(new fmDepartamentos());

        }

        private void bjPuesto_Click(object sender, EventArgs e)
        {
            Program.OpPuesto = 2;
            AbrirForm(new fmPuestos());

        }

        private void btCambio_Click(object sender, EventArgs e)
        {
            Program.OpDepartamento = 0;
            Program.OpEmpleado = 0;
            Program.OpPuesto = 0;
            mostrar(subMenuCambio);
        }

        private void cbEmpleado_Click(object sender, EventArgs e)
        {
            Program.OpEmpleado = 3;
            if (MessageBox.Show("¿Desea modificar la fecha de fin de puesto?", "Aviso",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Program.cambioFin = true;
            }
            else
            {
                Program.cambioFin = false;
            }

            if (MessageBox.Show("¿Desea modificar la fecha del último salario?", "Aviso",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Program.cambioSal= true;
            }
            else
            {
                Program.cambioSal = false;
            }
            
            AbrirForm(new fmEmpleados());


        }

        private void cbDepto_Click(object sender, EventArgs e)
        {
            Program.OpDepartamento = 3;
            AbrirForm(new fmDepartamentos());

        }

        private void cbPuesto_Click(object sender, EventArgs e)
        {
            Program.OpPuesto = 3;
            AbrirForm(new fmPuestos());

        }

        private void btConsulta_Click(object sender, EventArgs e)
        {
            Program.OpDepartamento = 0;
            Program.OpEmpleado = 0;
            Program.OpPuesto = 0;
            mostrar(subMenuConsulta);
        }

        private void csEmpleado_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("¿Desea Consultar Usuarios por medio de su ID? " + "\n" + "(Si su respuesta es no, se buscara por nombre y apellidos)", "Aviso",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Program.opcConsulta = 1;
            }
            else
            {
                Program.opcConsulta = 2;
            }
            Program.OpEmpleado = 4;
            AbrirForm(new fmEmpleados());


        }

        private void btLogg_Click(object sender, EventArgs e)
        {
            if (this.panGeneral.Controls.Count > 0)
            {
                MessageBox.Show("No es posible cerrar la sesión actual, tarea en curso", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (MessageBox.Show("¿Desea cerrar la sesión actual?", "Advertencia",
               MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    Program.mensaje2 = 0;
                    Program.mensaje = 0;
                    Conecta desconectar = new Conecta();
                    desconectar.Desconectar();
                    this.Close();
                    Program.logg.Show();
                }
                else
                {

                }

            }
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            Program.OpDepartamento = 0;
            Program.OpEmpleado = 0;
            Program.OpPuesto = 0;
            if (this.panGeneral.Controls.Count > 0)
                this.panGeneral.Controls.RemoveAt(0);


        }


        private void csDepto_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("¿Desea Consultar departamentos por medio de su ID? " + "\n" + "(Si su respuesta es no, se buscara por su nombre)", "Aviso",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Program.opcConsulta = 1;
            }
            else
            {
                Program.opcConsulta = 2;
            }
            Program.OpDepartamento = 4;
            AbrirForm(new fmDepartamentos());
        }

        private void csPuesto_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("¿Desea Consultar Puestos por medio de su ID? " + "\n" + "(Si su respuesta es no, se buscara por su nombre)", "Aviso",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Program.opcConsulta = 1;
            }
            else
            {
                Program.opcConsulta = 2;
            }
            Program.OpPuesto = 4;
            AbrirForm(new fmPuestos());
        }
    }
}
