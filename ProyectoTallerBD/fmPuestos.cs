using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProyectoTallerBD
{
    public partial class fmPuestos : Form
    {
        public fmPuestos()
        {
            InitializeComponent();


            if (Program.OpPuesto == 1)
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

            if (Program.OpPuesto == 2)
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



            if (Program.OpPuesto == 3)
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

            if (Program.OpPuesto == 4 && Program.opcConsulta == 1)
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
                ocultar1.Hide();
                ocultar3.Show();


            }

            if (Program.OpPuesto == 4 && Program.opcConsulta == 2)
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
                ocultar1.Hide();
                ocultar3.Show();
                ocultar1.Show();
                ocultar3.Hide();

            }


        }

        Conecta conectar = new Conecta();

        private void fmPuestos_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'empresaDataSet.puesto' Puede moverla o quitarla según sea necesario.
            this.puestoTableAdapter.Fill(this.empresaDataSet.puesto);

        }

        private void Añadir1_Click_1(object sender, EventArgs e)
        {
            try
            {

                if (MessageBox.Show("¿Son correctos los datos a insertar?", "Advertencia",
                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int id = int.Parse(numID.Value.ToString());
                    string nombre = txtNombre.Text;


                    string query = "INSERT INTO puesto (idpuesto,nompuesto) VALUES ('"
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

        private void Valida_Click_1(object sender, EventArgs e)
        {
            int id = int.Parse(numID.Value.ToString());
            MySqlCommand comandoid = new MySqlCommand("SELECT COUNT(*) from puesto where idpuesto = @id", conectar.establecerConexion());
            comandoid.Parameters.AddWithValue("@id", id);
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

        private void borra2_Click_1(object sender, EventArgs e)
        {
            {
                try
                {

                    Program.mensaje2 = 1;
                    conectar.Desconectar();
                    Program.mensaje2 = 0;


                    string puesto = cmPuesto.Text;
                    MySqlCommand comandopuesto = new MySqlCommand("select COUNT(*) from empleado, puesto where empleado.idpuesto = puesto.idpuesto and nompuesto =@nompuesto", conectar.establecerConexion());
                    comandopuesto.Parameters.AddWithValue("@nompuesto", puesto);
                    int count = Convert.ToInt32(comandopuesto.ExecuteScalar());

                    if (count == 0)
                    {
                        puesto = cmPuesto.Text;

                        string query = "DELETE FROM puesto where nompuesto = ('"
                                       + puesto + "')";

                        MySqlCommand borrar = new MySqlCommand(query, conectar.establecerConexion());
                        borrar.ExecuteNonQuery();


                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        MessageBox.Show("Registro borrado");
                    }
                    else
                    {
                        MessageBox.Show("El puesto contiene empleados", "Advertencia",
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

        private void Actualizar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Son correctos los datos a insertar?", "Advertencia",
                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    string puesto = cmPuestoSelec.Text;
                    string nombre = tbnomPuest.Text;


                    string query = "UPDATE puesto SET nompuesto = '" + nombre + "' where nompuesto = '" + puesto + "'";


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


                tbnomPuest.Text = "";

            }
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

     

        private void label1_Click(object sender, EventArgs e)
        {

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

                        MySqlCommand Consulta = new MySqlCommand("select * from puesto where idPuesto = @id;", conectar.establecerConexion());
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
                        nomb = cmPuesto.Text;


                        MySqlCommand Consulta = new MySqlCommand("select * from puesto where nomPuesto = @nombre;", conectar.establecerConexion()); ; ;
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

        private void ocultar1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

