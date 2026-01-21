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
    public partial class fmDepartamentos : Form
    {
        public fmDepartamentos()
        {
            InitializeComponent();

           
            if (Program.OpDepartamento == 2)
            {
                ocultar1.Show();
                ocultar2.Show();
                ocultar3.Hide();
                ocultar4.Show();
                ocultar5.Show();
                Valida.Hide();
                Añadir1.Hide();
                Actualizar.Hide();
                borra2.Show();
                btConsulta.Hide();

            }


            if (Program.OpDepartamento == 1)
            {
                ocultar1.Hide();
                ocultar2.Show();
                ocultar3.Show();
                ocultar4.Show();
                ocultar5.Show();
                Añadir1.Hide();
                Actualizar.Hide();
                borra2.Hide();
                btConsulta.Hide();

            }

            if (Program.OpDepartamento == 3)
            {
                ocultar1.Show();
                ocultar2.Show();
                ocultar3.Show();
                ocultar4.Hide();
                ocultar5.Hide();
                Valida.Hide();
                Añadir1.Hide();
                Actualizar.Show();
                borra2.Hide();
                btConsulta.Hide();

            }

            if (Program.OpDepartamento == 4)
            {
                Valida.Hide();
                ocultar1.Hide();
                ocultar2.Show();
                ocultar3.Show();
                ocultar4.Show();
                ocultar5.Show();
                Añadir1.Hide();
                Actualizar.Hide();
                borra2.Hide();
                btConsulta.Show();
            }

            if(Program.opcConsulta == 1)
            {
                ocultar1.Hide();
                ocultar3.Show();
            }

            if (Program.opcConsulta == 2)
            {
                ocultar1.Show();
                ocultar3.Hide();
            }


        }

        Conecta conectar = new Conecta();

        private void fmDepartamentos_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'departamentoDataSet.departamento' Puede moverla o quitarla según sea necesario.
            this.departamentoTableAdapter.Fill(this.departamentoDataSet.departamento);


        }

        private void btAceptar_Click(object sender, EventArgs e)
        {
            
        }

        private void btTerminado_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Cerrar pestaña actual? Se perdera el trabajo no guardado", "Advertencia",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {
                MessageBox.Show("Operacion Cancelada", "Advertencia",
                         MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmDepto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

     
        private void btborrar_Click(object sender, EventArgs e)
        {
            
        }

        private void borra2_Click(object sender, EventArgs e)
        {
                {
                    


                    try
                    {

                    Program.mensaje2 = 1;
                    conectar.Desconectar();
                    Program.mensaje2 = 0;


                    string depto = cmDepto.Text;
                    MySqlCommand comandodepto = new MySqlCommand("select COUNT(*) from empleado, departamento where empleado.idDepartamento = departamento.idDepartamento and depto =@depto", conectar.establecerConexion());
                    comandodepto.Parameters.AddWithValue("@depto", depto);
                    int count = Convert.ToInt32(comandodepto.ExecuteScalar());

                    if (count == 0)
                    {
                        depto = cmDepto.Text;

                        string query = "DELETE FROM departamento where depto = ('"
                                       + depto + "')";

                        MySqlCommand borrar = new MySqlCommand(query, conectar.establecerConexion());
                        borrar.ExecuteNonQuery();


                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        MessageBox.Show("Registro borrado");
                    }
                    else
                    {
                   MessageBox.Show("El departamento contiene empleados", "Advertencia",
                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                 }
                catch (MySqlException ex)
                    {
                        MessageBox.Show("Ocurrio un error inesperado, intente denuevo: " + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ocurrio un error inesperado, intente denuevo" + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;
                        //btValidar.Show();
                        numID.Value = 1;

                    
                    }


                }
            }

        private void Añadir1_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Son correctos los datos a insertar?", "Advertencia",
                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int id = int.Parse(numID.Value.ToString());
                    string nombre = txtNombre.Text;


                    string query = "INSERT INTO departamento (idDepartamento,depto) VALUES ('"
                                   + id + "','"
                                   + nombre + "')";


                    MySqlCommand insertar = new MySqlCommand(query, conectar.establecerConexion());
                    insertar.ExecuteNonQuery();


                    Program.mensaje2 = 1;
                    conectar.Desconectar();
                    Program.mensaje2 = 0;

                   
                    MessageBox.Show("Registro guardado");
                }
                else
                {
                    MessageBox.Show("Operacion Cancelada con exito", "Advertencia",
                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ocurrio un error inesperado, intente denuevo: " + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Program.mensaje2 = 1;
                conectar.Desconectar();
                Program.mensaje2 = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un error inesperado, intente denuevo" + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Program.mensaje2 = 1;
                conectar.Desconectar();
                Program.mensaje2 = 0;


                numID.Value = 1;


                txtNombre.Text = "";
                Añadir1.Hide();
                Valida.Show();
                ocultar2.Show();

            }
        }

        private void Actualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Son correctos los datos a insertar?", "Advertencia",
                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    string depto = cmDeptoN.Text;
                    string nombre = txtNombreN.Text;


                    string query = "UPDATE departamento SET depto = '" + nombre + "' where depto = '"+depto+ "'";


                    MySqlCommand insertar = new MySqlCommand(query, conectar.establecerConexion());
                    insertar.ExecuteNonQuery();


                    Program.mensaje2 = 1;
                    conectar.Desconectar();
                    Program.mensaje2 = 0;


                    MessageBox.Show("Registro editado");
                }
                else
                {
                    MessageBox.Show("Operacion Cancelada con exito", "Advertencia",
                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ocurrio un error inesperado, intente denuevo: " + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Program.mensaje2 = 1;
                conectar.Desconectar();
                Program.mensaje2 = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un error inesperado, intente denuevo" + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Program.mensaje2 = 1;
                conectar.Desconectar();
                Program.mensaje2 = 0;


                numID.Value = 1;


                txtNombreN.Text = "";

            }
        }

        private void Valida_Click(object sender, EventArgs e)
        {
             int id = int.Parse(numID.Value.ToString());
             MySqlCommand comandoid = new MySqlCommand("SELECT COUNT(*) from departamento where idDepartamento = @id", conectar.establecerConexion());
            comandoid.Parameters.AddWithValue("@id",id);
            int count = Convert.ToInt32(comandoid.ExecuteScalar());

            if (count == 0)
    {
                ocultar2.Hide();
                Añadir1.Show();
                Valida.Hide();
    }
    else
    {
                MessageBox.Show("La id ya existe", "Advertencia",
                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                  }
        }

        private void btConsulta_Click(object sender, EventArgs e)
        {
            try
            {


                if (Program.opcConsulta == 1)
                {
                    try
                    {
                        int id = 0;
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        id = int.Parse(numID.Value.ToString());

                        MySqlCommand Consulta = new MySqlCommand("select * from departamento where idDepartamento = @id;", conectar.establecerConexion());
                        Consulta.Parameters.AddWithValue("@id", id);
                        MySqlDataAdapter data = new MySqlDataAdapter(Consulta);
                        DataTable tabla = new DataTable();
                        data.Fill(tabla);

                        fmEliminar visualizar = new fmEliminar();
                        visualizar.lvEliminar.View = View.Details;
                        visualizar.lvEliminar.GridLines = true;
                        visualizar.lvEliminar.FullRowSelect = true;

                        visualizar.lvEliminar.Columns.Add(tabla.Columns[0].ToString(), 70);
                        visualizar.lvEliminar.Columns.Add(tabla.Columns[1].ToString(), 70);

                        foreach (DataRow renglon in tabla.Rows)
                        {
                            string[] arr = new string[2];
                            ListViewItem itm = new ListViewItem();

                            for (int i = 0; i < 2; i++)
                            {
                                arr[i] = renglon[i].ToString();
                                itm = new ListViewItem(arr);
                            }

                            visualizar.lvEliminar.Items.Add(itm);
                        }


                        visualizar.ShowDialog();




                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Ocurrio un error inesperado, intente denuevo: " + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ocurrio un error inesperado, intente denuevo" + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;
                        numID.Value = 1;
                        ocultar2.Show();
                        ocultar3.Show();
                        Program.opcConsulta = 0;

                    }
                    //select idEmpleado, nombre, paterno, materno, depto, nomPuesto, fechaNac, genero, fecha_inipues, fecha_finpues, salario, fecha_inisal, fecha_finsal from empleado, departamento, puesto where Empleado.idDepartamento = departamento.idDepartamento and empleado.idPuesto = puesto.idPuesto and idEmpleado = @id;

                }

                if (Program.opcConsulta == 2)
                {
                    try
                    {
                        string nomb = "";
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;
                        nomb = cmDepto.Text;


                        MySqlCommand Consulta = new MySqlCommand("select * from departamento where depto = @nombre;", conectar.establecerConexion()); ; ;
                        Consulta.Parameters.AddWithValue("@nombre", nomb);
                        MySqlDataAdapter data = new MySqlDataAdapter(Consulta);
                        DataTable tabla = new DataTable();
                        data.Fill(tabla);

                        fmEliminar visualizar = new fmEliminar();
                        visualizar.lvEliminar.View = View.Details;
                        visualizar.lvEliminar.GridLines = true;
                        visualizar.lvEliminar.FullRowSelect = true;

                        visualizar.lvEliminar.Columns.Add(tabla.Columns[0].ToString(), 70);
                        visualizar.lvEliminar.Columns.Add(tabla.Columns[1].ToString(), 70);



                        foreach (DataRow renglon in tabla.Rows)
                        {
                            string[] arr = new string[2];
                            ListViewItem itm = new ListViewItem();

                            for (int i = 0; i < 2; i++)
                            {
                                arr[i] = renglon[i].ToString();
                                itm = new ListViewItem(arr);
                            }

                            visualizar.lvEliminar.Items.Add(itm);
                        }


                        visualizar.ShowDialog();




                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Ocurrio un error inesperado, intente denuevo: " + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ocurrio un error inesperado, intente denuevo" + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;
                        Program.opcConsulta = 0;



                    }



                }


            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ocurrio un error inesperado, intente denuevo: " + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Program.mensaje2 = 1;
                conectar.Desconectar();
                Program.mensaje2 = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un error inesperado, intente denuevo" + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                Program.mensaje2 = 1;
                conectar.Desconectar();
                Program.mensaje2 = 0;
                Program.opcConsulta = 0;


            }
        }

        private void ocultar3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
