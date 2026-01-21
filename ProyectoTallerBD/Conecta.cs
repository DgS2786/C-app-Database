using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoTallerBD
{
    class Conecta
    {

        MySqlConnection conex = new MySqlConnection();

       
        static string servidor = "localhost";
        static string bd = "empresa";
        static string puerto = "3306";

        static string usuario="";
        static string password="";

        string cadenaConexion;


        public MySqlConnection establecerConexion()
        {
            usuario = Program.user;
            password = Program.password;
            Program.mensaje2 = 1;
            Desconectar();
            Program.mensaje2 = 0;


            try
            {
                cadenaConexion = "Data Source=" + servidor + "," + puerto + ";" + "user id=" 
                + usuario + ";" + "password=" + password + ";" + "Initial Catalog=" + bd + ";" 
                + "Persist Security Info=false";
                conex.ConnectionString = cadenaConexion;
                try
                {
                    conex.Open();
                }catch(NullReferenceException ex)
                {
                    MessageBox.Show("No se logró Iniciar sesión" + ex.Message);
                }
             

                Program.valido = 0;
                if (Program.mensaje == 0)
                {
                    
                    MessageBox.Show("Sesión iniciada correctamente");
                    Program.mensaje = 1;
                    
                }
               
              
            }
            catch (MySqlException e)
            {

                MessageBox.Show("No se logró iniciar sesión" + e.Message);
                Program.valido = 1;
                Program.user = "";
                Program.password = "";
                usuario = "";
                password = "";
            
            }
            catch(Exception ex)
            {
                MessageBox.Show("Ocurrio un error inesperado, intente denuevo" + ex.Message);

            }

            
            return conex;
            


        }

        public MySqlConnection Desconectar()
        {

            try
            {
               
                conex.Close();
                if (Program.mensaje2 == 0)
                {
                    MessageBox.Show("Sesión cerrada correctamente");
                    Program.mensaje2 = 1;
                }
                

            }
            catch (MySqlException e)
            {

                MessageBox.Show("No se logró cerrar la conexión" + e.ToString());
            }

            return conex;

        }
    }
}
