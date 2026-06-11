using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySqlConnector;
using System.CodeDom;

namespace pryLogin_c__poo_forms
{
    internal class clsConexion
    {
        private string host = "189.249.192.148";
        private string bd = "bdescuela3b";
        private string usuario = "terceroB";
        private string password = "tercero@B";
        private string puerto = "3306";

        //variable de conexion
        private string cadenaConexion => $"server = {host};database ={bd}; user = {usuario}; password = {password}; port = {puerto}";

        //metodo para establecer la conexion
        public MySqlConnection AbrirConexion()
        {
            var conexion = new MySqlConnection(cadenaConexion);
            try
            {
                conexion.Open();
                return conexion;
            }
            catch(Exception ex)
            {
                throw new Exception("Error al intentar conectarse a la base de datos."+ ex.Message,ex); 
            }
           
        }

        //Metodo para cerrar conexion
        public void CerrarConexion(MySqlConnection conexion)
        {
            try
            {
                if (conexion != null && conexion.State != ConnectionState.Closed);
                {
                    conexion.Close();
                    conexion.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cerrar la conexion con la base de datos: " + ex.Message, ex);
            }
            conexion.Close();
            conexion.Dispose();
        }

    }
}
 