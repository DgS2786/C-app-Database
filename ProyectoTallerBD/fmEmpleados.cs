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
    public partial class fmEmpleados : Form
    {
        int id = 0;
        int idDepto = 0;
        int idPuesto = 0;
        string nombre = "";
        string paterno = "";
        string materno = "";
        string nacimiento = "";
        string genero = "";
        string fcIL = "";
        string fcFL = "";
        string fcPS = "";
        string fcUS = "";
        double salario = 0;
        public fmEmpleados()
        {
            InitializeComponent();
            

            if (Program.OpEmpleado == 4 || Program.OpEmpleado == 2 || Program.OpEmpleado == 3)
            {
                btValidar.Text = "Buscar";
            }
            if (Program.opcConsulta == 2)
            {
               
                btAceptar.Hide();
                btClear.Hide(); 
                ocultar3.Show();
                ocultar4.Hide();

            }


            if (Program.OpEmpleado == 3)
            {
                btAceptar.Text = "Actualizar";
                btAceptar.Hide();
                btClear.Hide();
                ocultar3.Show();
                ocultar4.Hide();
               
            }

            if (Program.OpEmpleado == 1)
            {
                btValidar.Text = "Validar ID";
                btAceptar.Text = "Añadir";
                btAceptar.Hide();
                btClear.Hide();
                ocultar3.Show();
                ocultar4.Hide();
            }

            if (Program.OpEmpleado == 4 && Program.opcConsulta == 1)
            {
                btValidar.Hide();
                
                btAceptar.Show();
                btAceptar.Text = "Buscar";
                btCancelar.Hide();
                btClear.Show();
                ocultar4.Hide();
                ocultar3.Show();
               
            }

            if (Program.OpEmpleado == 4 && Program.opcConsulta == 2)
            {
                btValidar.Hide();

                btAceptar.Show();
                btAceptar.Text = "Buscar";
                btCancelar.Hide();
                btClear.Show();
                ocultar4.Show();
                ocultar3.Hide();

            }



        }





        Conecta conectar = new Conecta();
        private void btAceptar_Click(object sender, EventArgs e)
        {
            switch (Program.OpEmpleado)
            {
                case 1:

                    /*insert*/
                    try
                    {
                        if (MessageBox.Show("¿Son correctos los datos a insertar?", "Advertencia",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            id = int.Parse(numID.Value.ToString());
                            nombre = txtNombre.Text;
                            materno = txtMaterno.Text;
                            paterno = txtPaterno.Text;
                            nacimiento = dateFecha.Value.ToString("yyyy-MM-dd");
                            genero = cmGenero.Text;
                            fcIL = dateIL.Value.ToString("yyyy-MM-dd");
                            fcPS = datePS.Value.ToString("yyyy-MM-dd");
                            salario = double.Parse(txtSal.Text);
                            fcFL = dateFl.MinDate.ToString("yyyy-MM-dd"); ;
                            fcUS = dateUL.MinDate.ToString("yyyy-MM-dd");
                            string idDC = cmDepto.Text;
                            string b = "";
                            string idPC = cmPues.Text;
                            string c = "";


                            MySqlCommand comandoDept = new MySqlCommand("SELECT idDepartamento from departamento where depto = @depto", conectar.establecerConexion());
                            comandoDept.Parameters.AddWithValue("@depto", idDC);
                            MySqlDataReader registroDept = comandoDept.ExecuteReader();
                            registroDept.Read();

                            b = registroDept["idDepartamento"].ToString();
                            idDepto = int.Parse(b);

                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;



                            MySqlCommand comandoPuest = new MySqlCommand("SELECT idPuesto from puesto where nomPuesto = @puest", conectar.establecerConexion());
                            comandoPuest.Parameters.AddWithValue("@puest", idPC);
                            MySqlDataReader registroPuest = comandoPuest.ExecuteReader();
                            registroPuest.Read();

                            c = registroPuest["idPuesto"].ToString();
                            idPuesto = int.Parse(c);

                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;


                            string query = "INSERT INTO empleado (idEmpleado,idDepartamento,idPuesto,nombre,paterno,materno,fechaNac,genero,fecha_inipues,fecha_finpues,salario,fecha_inisal,fecha_finsal) VALUES ('"
                                           + id + "','"
                                           + idDepto + "', '"
                                           + idPuesto + "', '"
                                           + nombre + "','"
                                           + paterno + "','"
                                           + materno + "','"
                                           + nacimiento + "','"
                                           + genero + "','"
                                           + fcIL + "','"
                                           + fcFL + "','"
                                           + salario + "','"
                                           + fcPS + "','"
                                           + fcUS + "')";




                            MySqlCommand insertar = new MySqlCommand(query, conectar.establecerConexion());
                            insertar.ExecuteNonQuery();


                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;

                            string update1 = "update empresa.empleado set fecha_finpues = null where idEmpleado = " + "'" + id + "';";
                            MySqlCommand u1 = new MySqlCommand(update1, conectar.establecerConexion());
                            u1.ExecuteNonQuery();
                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;
                            string update2 = "update empresa.empleado set fecha_finsal = null where idEmpleado = " + "'" + id + "';";
                            MySqlCommand u2 = new MySqlCommand(update2, conectar.establecerConexion());
                            u2.ExecuteNonQuery();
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

                        btAceptar.Hide();
                        btClear.Hide();
                        ocultar1.Show();
                        ocultar2.Show();
                        ocultar3.Show();
                        btValidar.Show();
                        numID.Value = 1;

                        
                        txtNombre.Text = "";
                        txtMaterno.Text = "";
                        txtPaterno.Text = "";
                        dateFecha.Value = DateTime.Today;
                        cmGenero.Text = "";
                        dateIL.Value = DateTime.Today;
                        datePS.Value = DateTime.Today;
                        txtSal.Text = "";
                        dateFl.MinDate = DateTime.Today;
                        dateUL.MinDate = DateTime.Today;
                    }



                    break;
                case 2:


                  
                    break;
                case 3:
                    /* update */
                    try
                    {
                        btValidar.Hide();
                        id = int.Parse(numID.Value.ToString());
                        nombre = txtNombre.Text;
                        materno = txtMaterno.Text;
                        paterno = txtPaterno.Text;
                        nacimiento = dateFecha.Value.ToString("yyyy-MM-dd");
                        genero = cmGenero.Text;
                        fcIL = dateIL.Value.ToString("yyyy-MM-dd");
                        fcPS = datePS.Value.ToString("yyyy-MM-dd");
                        salario = double.Parse(txtSal.Text);
                        fcFL = dateFl.Value.ToString("yyyy-MM-dd"); ;
                        fcUS = dateUL.Value.ToString("yyyy-MM-dd");

                      

                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        string idDC = cmDepto.Text;
                        string b = "";
                        string idPC = cmPues.Text;
                        string c = "";


                        MySqlCommand comandoDept = new MySqlCommand("SELECT idDepartamento from departamento where depto = @depto", conectar.establecerConexion());
                        comandoDept.Parameters.AddWithValue("@depto", idDC);
                        MySqlDataReader registroDept = comandoDept.ExecuteReader();
                        registroDept.Read();

                        b = registroDept["idDepartamento"].ToString();
                        idDepto = int.Parse(b);

                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;



                        MySqlCommand comandoPuest = new MySqlCommand("SELECT idPuesto from puesto where nomPuesto = @puest", conectar.establecerConexion());
                        comandoPuest.Parameters.AddWithValue("@puest", idPC);
                        MySqlDataReader registroPuest = comandoPuest.ExecuteReader();
                        registroPuest.Read();

                        c = registroPuest["idPuesto"].ToString();
                        idPuesto = int.Parse(c);

                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;


                        MySqlCommand upDept = new MySqlCommand("update empleado set idDepartamento = @idDepartamento  where idEmpleado = @id;", conectar.establecerConexion());
                        upDept.Parameters.AddWithValue("@idDepartamento", idDepto);
                        upDept.Parameters.AddWithValue("@id", id);
                        upDept.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        MySqlCommand upPuest = new MySqlCommand("update empleado set idPuesto = @idPues where idEmpleado = @id;", conectar.establecerConexion());
                        upPuest.Parameters.AddWithValue("@idPues", idPuesto);
                        upPuest.Parameters.AddWithValue("@id", id);
                        upPuest.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;



                        MySqlCommand upNombre = new MySqlCommand("update empleado set nombre = @nombre where idEmpleado = @id;", conectar.establecerConexion());
                        upNombre.Parameters.AddWithValue("@nombre", nombre);
                        upNombre.Parameters.AddWithValue("@id", id);
                        upNombre.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;


                       
                        MySqlCommand upPaterno = new MySqlCommand("update empleado set Paterno = @Paterno where idEmpleado = @id;", conectar.establecerConexion());
                        upPaterno.Parameters.AddWithValue("@Paterno", paterno);
                        upPaterno.Parameters.AddWithValue("@id", id);
                        upPaterno.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        
                        MySqlCommand upMaterno = new MySqlCommand("update empleado set materno = @materno where idEmpleado = @id;", conectar.establecerConexion());
                        upMaterno.Parameters.AddWithValue("@materno", materno);
                        upMaterno.Parameters.AddWithValue("@id", id);
                        upMaterno.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        
                        MySqlCommand upNac = new MySqlCommand("update empleado set fechaNac = @fechaNac where idEmpleado = @id;", conectar.establecerConexion());
                        upNac.Parameters.AddWithValue("@fechaNac", nacimiento);
                        upNac.Parameters.AddWithValue("@id", id);
                        upNac.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                       
                        MySqlCommand upGenero = new MySqlCommand("update empleado set genero = @genero where idEmpleado = @id;", conectar.establecerConexion());
                        upGenero.Parameters.AddWithValue("@genero", genero);
                        upGenero.Parameters.AddWithValue("@id", id);
                        upGenero.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        
                        MySqlCommand upfecha_inipues = new MySqlCommand("update empleado set fecha_inipues = @fecha_inipues where idEmpleado = @id;", conectar.establecerConexion());
                        upfecha_inipues.Parameters.AddWithValue("@fecha_inipues", fcIL);
                        upfecha_inipues.Parameters.AddWithValue("@id", id);
                        upfecha_inipues.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        
                        

                       
                        MySqlCommand upsalario = new MySqlCommand("update empleado set salario = @salario where idEmpleado = @id;", conectar.establecerConexion());
                        upsalario.Parameters.AddWithValue("@salario", salario);
                        upsalario.Parameters.AddWithValue("@id", id);
                        upsalario.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        MySqlCommand upfecha_inisal = new MySqlCommand("update empleado set fecha_inisal = @fecha_inisal where idEmpleado = @id;", conectar.establecerConexion());
                        upfecha_inisal.Parameters.AddWithValue("@fecha_inisal", fcPS);
                        upfecha_inisal.Parameters.AddWithValue("@id", id);
                        upfecha_inisal.ExecuteNonQuery();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;

                        

                        if (Program.cambioFin == true)
                        {
                            MySqlCommand upfecha_finpues = new MySqlCommand("update empleado set fecha_finpues = @fecha_finpues where idEmpleado = @id;", conectar.establecerConexion());
                            upfecha_finpues.Parameters.AddWithValue("@fecha_finpues", fcFL);
                            upfecha_finpues.Parameters.AddWithValue("@id", id);
                            upfecha_finpues.ExecuteNonQuery();
                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;

                        }

                        if (Program.cambioSal == true)
                        {
                            MySqlCommand upfecha_finsal = new MySqlCommand("update empleado set fecha_finsal = @fecha_finsal where idEmpleado = @id;", conectar.establecerConexion());
                            upfecha_finsal.Parameters.AddWithValue("@fecha_finsal", fcUS);
                            upfecha_finsal.Parameters.AddWithValue("@id", id);
                            upfecha_finsal.ExecuteNonQuery();
                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;

                        }

                        MessageBox.Show("Usuario actualizado con éxito!","Completado",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);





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
                        btValidar.Show();
                        ocultar3.Show();
                        ocultar1.Show();
                        ocultar2.Show();
                        ocultar5.Show();
                        ocultar6.Show();
                        btAceptar.Hide();
                        btClear.Hide();

                    }
                    break;
                case 4:

                    /*consulta*/
                    string query1 = "";
                    string queryN = "";
                    string queryP = "";
                    string queryM = "";
                    try
                    {


                        if (Program.opcConsulta == 1)
                        {
                            try
                            {
                                Program.mensaje2 = 1;
                                conectar.Desconectar();
                                Program.mensaje2 = 0;

                                id = int.Parse(numID.Value.ToString());
                              
                                MySqlCommand Consulta = new MySqlCommand("select idEmpleado, depto, nomPuesto, nombre, paterno, materno, fechaNac, genero, fecha_inipues, fecha_finpues, salario, fecha_inisal, fecha_finsal from empleado, departamento, puesto " +
                                    "where Empleado.idDepartamento = departamento.idDepartamento and empleado.idPuesto = puesto.idPuesto and idEmpleado = @id;", conectar.establecerConexion());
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
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[2].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[3].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[4].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[5].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[6].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[7].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[8].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[9].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[10].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[11].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[12].ToString(), 70);

                                foreach (DataRow renglon in tabla.Rows)
                                {
                                    string[] arr = new string[13];
                                    ListViewItem itm = new ListViewItem();

                                    for (int i = 0; i < 13; i++)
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
                                ocultar1.Show();
                                ocultar2.Show();
                                ocultar3.Show();
                                
                            }
                            //select idEmpleado, nombre, paterno, materno, depto, nomPuesto, fechaNac, genero, fecha_inipues, fecha_finpues, salario, fecha_inisal, fecha_finsal from empleado, departamento, puesto where Empleado.idDepartamento = departamento.idDepartamento and empleado.idPuesto = puesto.idPuesto and idEmpleado = @id;

                        }
                      
                        if (Program.opcConsulta == 2)
                        {
                            

                            if (txtNombre.Text != "")
                            {
                                queryN += "nombre = " + "'" + txtNombre.Text+ "'";
                            }

                            if (txtPaterno.Text != "")
                            {
                               
                                if (queryN != "" )
                                {
                                    queryP += " and paterno = " + "'" + txtPaterno.Text + "'";
                                }
                                else
                                {
                                    queryP += "paterno = " + "'" + txtPaterno.Text + "'";
                                }
                            }

                            if (txtMaterno.Text != "")
                            {
                                if(queryP != "" || queryN != "")
                                {
                                    queryM += " and materno = " + "'" + txtMaterno.Text + "'";
                                }
                                else
                                {
                                    queryM += "materno = " + "'" + txtMaterno.Text + "'";
                                }
                                
                            }
                            query1 = queryN + queryP + queryM;
                            

                            try
                            {
                                Program.mensaje2 = 1;
                                conectar.Desconectar();
                                Program.mensaje2 = 0;

                                id = int.Parse(numID.Value.ToString());

                                MySqlCommand Consulta = new MySqlCommand("select idEmpleado, depto, nomPuesto, nombre, paterno, materno, fechaNac, genero, fecha_inipues, fecha_finpues, salario, fecha_inisal, fecha_finsal from empleado, departamento, puesto " +
                                    "where Empleado.idDepartamento = departamento.idDepartamento and empleado.idPuesto = puesto.idPuesto and " + query1 + ";", conectar.establecerConexion()); ; ;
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
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[2].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[3].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[4].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[5].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[6].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[7].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[8].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[9].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[10].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[11].ToString(), 70);
                                visualizar.lvEliminar.Columns.Add(tabla.Columns[12].ToString(), 70);

                                foreach (DataRow renglon in tabla.Rows)
                                {
                                    string[] arr = new string[13];
                                    ListViewItem itm = new ListViewItem();

                                    for (int i = 0; i < 13; i++)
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
                                txtNombre.Text = "";
                                txtMaterno.Text = "";
                                txtPaterno.Text = "";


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
                        query1 = "";
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;
                        btValidar.Text = "Validar ID";           
                        
                    }
                    break;
            }
        }



        private void btClear_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtMaterno.Text = "";
            txtPaterno.Text = "";
            dateFecha.Value = DateTime.Today;
            cmGenero.Text = "";
            dateIL.Value = DateTime.Today;
            datePS.Value = DateTime.Today;
            txtSal.Text = "";
            dateFl.MinDate = DateTime.Today;
            dateUL.MinDate = DateTime.Today;

        }

        private void fmEmpleados_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'empresaDataSet.puesto' Puede moverla o quitarla según sea necesario.
            this.puestoTableAdapter.Fill(this.empresaDataSet.puesto);
            // TODO: esta línea de código carga datos en la tabla 'departamentoDataSet.departamento' Puede moverla o quitarla según sea necesario.
            this.departamentoTableAdapter.Fill(this.departamentoDataSet.departamento);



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

        private void btValidar_Click_1(object sender, EventArgs e)
        {

        }

        private void btValidar_Click(object sender, EventArgs e)
        {
            /*buscar ID*/
            id = int.Parse(numID.Value.ToString());
            MySqlCommand comandoID = new MySqlCommand("SELECT * from Empleado where idEmpleado = @id", conectar.establecerConexion());
            comandoID.Parameters.AddWithValue("@id", id);
            MySqlDataReader registroID = comandoID.ExecuteReader();

           

            if (Program.OpEmpleado  == 1)
            {
                if (registroID.Read())
                {
                    MessageBox.Show("El ID ingresado ya existe", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                else
                {
                    btAceptar.Show();
                    btTerminado.Show();
                    btClear.Show();
                    ocultar1.Hide();
                    ocultar2.Hide();
                    ocultar3.Hide();
                    btValidar.Hide();


                }
            }
            else
            {
                if(Program.OpEmpleado == 2)
                {
                    /*delete*/
                    if (registroID.Read())
                    {
                        try
                        {
                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;

                            id = int.Parse(numID.Value.ToString());
                            Program.idBorrar = id;
                            MySqlCommand Borrar = new MySqlCommand("select idEmpleado, nombre, paterno, materno, fechaNac, genero, fecha_inipues, fecha_finpues, salario, fecha_inisal, fecha_finsal, depto, nomPuesto from empleado, departamento, puesto " +
                                "where Empleado.idDepartamento = departamento.idDepartamento and empleado.idPuesto = puesto.idPuesto and idEmpleado = @id;", conectar.establecerConexion());
                            Borrar.Parameters.AddWithValue("@id", id);
                            MySqlDataAdapter data = new MySqlDataAdapter(Borrar);
                            DataTable tabla = new DataTable();
                            data.Fill(tabla);

                            fmEliminar visualizar = new fmEliminar();
                            visualizar.lvEliminar.View = View.Details;
                            visualizar.lvEliminar.GridLines = true;
                            visualizar.lvEliminar.FullRowSelect = true;

                            visualizar.lvEliminar.Columns.Add(tabla.Columns[0].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[1].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[2].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[3].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[4].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[5].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[6].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[7].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[8].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[9].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[10].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[11].ToString(), 70);
                            visualizar.lvEliminar.Columns.Add(tabla.Columns[12].ToString(), 70);

                            foreach (DataRow renglon in tabla.Rows)
                            {
                                string[] arr = new string[13];
                                ListViewItem itm = new ListViewItem();

                                for (int i = 0; i < 13; i++)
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
                            ocultar1.Show();
                            ocultar2.Show();
                            ocultar3.Show();
                            btValidar.Show();
                            numID.Value = 1;
                        }
                        

                    }
                    else
                    {
                        MessageBox.Show("El ID ingresado no existe, intente denuevo", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                if (Program.OpEmpleado == 3)
                {
                    if (registroID.Read())
                    {

                        btAceptar.Show();
                        btTerminado.Show();
                        btClear.Show();
                        ocultar3.Hide();
                        ocultar1.Hide();
                        ocultar2.Hide();
                        btValidar.Hide();
                        Program.mensaje2 = 1;
                        conectar.Desconectar();
                        Program.mensaje2 = 0;
                        try
                        {
                            id = int.Parse(numID.Value.ToString());
                            MySqlCommand Buscar = new MySqlCommand("SELECT * from Empleado where idEmpleado = @id", conectar.establecerConexion());
                            Buscar.Parameters.AddWithValue("@id", id);
                            MySqlDataReader leer = Buscar.ExecuteReader();

                            if (leer.Read())
                            {
                                txtNombre.Text = leer["nombre"].ToString();
                                txtPaterno.Text = leer["paterno"].ToString();
                                txtMaterno.Text = leer["materno"].ToString();
                                cmGenero.Text = leer["genero"].ToString();
                                txtSal.Text = leer["salario"].ToString();
                                dateFecha.Value = DateTime.Parse(leer["fechaNac"].ToString());
                                dateIL.Value = DateTime.Parse(leer["fecha_inipues"].ToString());
                                datePS.Value = DateTime.Parse(leer["fecha_inisal"].ToString());

                                try
                                {
                                    dateFl.Value = DateTime.Parse(leer["fecha_finpues"].ToString());
                                }
                                catch
                                {

                                }

                                try
                                {
                                    dateUL.Value = DateTime.Parse(leer["fecha_finsal"].ToString());
                                }
                                catch
                                {

                                }
                                int idDC = int.Parse(leer["idDepartamento"].ToString());
                                int idPC = int.Parse(leer["idPuesto"].ToString());
                                Program.mensaje2 = 1;
                                conectar.Desconectar();
                                Program.mensaje2 = 0;

                                
                                string b = "";
                               
                                string c = "";

                                MySqlCommand comandoDept = new MySqlCommand("SELECT depto from departamento where idDepartamento = @depto", conectar.establecerConexion());
                                comandoDept.Parameters.AddWithValue("@depto", idDC);
                                MySqlDataReader registroDept = comandoDept.ExecuteReader();
                                registroDept.Read(); 

                                b = registroDept["depto"].ToString();
                                cmDepto.Text = b;

                                Program.mensaje2 = 1;
                                conectar.Desconectar();
                                Program.mensaje2 = 0;



                                MySqlCommand comandoPuest = new MySqlCommand("SELECT nomPuesto from puesto where idPuesto = @puest", conectar.establecerConexion());
                                comandoPuest.Parameters.AddWithValue("@puest", idPC);
                                MySqlDataReader registroPuest = comandoPuest.ExecuteReader();
                                registroPuest.Read();

                                c = registroPuest["nomPuesto"].ToString();
                                cmPues.Text = c;

                                Program.mensaje2 = 1;
                                conectar.Desconectar();
                                Program.mensaje2 = 0;


                            }

                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;
                        }
                        catch(MySqlException ex)
                        {
                            MessageBox.Show("Ocurrio un error inesperado, intente denuevo: " + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;
                            btValidar.Show();
                        }
                        catch (Exception ex)
                        {
                            btValidar.Show();
                            MessageBox.Show("Ocurrio un error inesperado, intente denuevo" + "\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        finally
                        {
                            if (Program.cambioSal == true)
                            {
                                ocultar6.Hide();

                            }

                            if (Program.cambioFin == true)
                            {
                                ocultar5.Hide();

                            }
                            Program.mensaje2 = 1;
                            conectar.Desconectar();
                            Program.mensaje2 = 0;
                            

                        }

                    }
                    else
                    {
                        MessageBox.Show("El ID ingresado no existe, intente denuevo", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
      

            Program.mensaje2 = 1;
            conectar.Desconectar();
            Program.mensaje2 = 0;
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea Cancelar la tarea?", "Aviso",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                numID.Value = 1;
                txtNombre.Text = "";
                txtMaterno.Text = "";
                txtPaterno.Text = "";
                dateFecha.Value = DateTime.Today;
                cmGenero.Text = "";
                dateIL.Value = DateTime.Today;
                datePS.Value = DateTime.Today;
                txtSal.Text = "";
                dateFl.MinDate = DateTime.Today;
                dateUL.MinDate = DateTime.Today;
                ocultar1.Show();
                ocultar2.Show();
                ocultar3.Show();
                ocultar5.Show();
                ocultar6.Show();
                btValidar.Show();
                btClear.Hide();
                btAceptar.Hide();
            }
        }

   
    }
}

