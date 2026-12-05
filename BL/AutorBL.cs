using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BE;
using DB;
using System.Data.SqlClient;

namespace BL
{
    public class AutorBL
    {
        public AutorBL() {}

        public void Insert(AutorBE autorBE)
        {
            using(SqlConnection sqlConn=new SqlConnection(ConnectionDB.SQLServer()))
            {
                sqlConn.Open();

                SqlCommand sqlCmd=sqlConn.CreateCommand();
                sqlCmd.CommandText = "insert into Autores values(@Apellido,@Nombre,@FechaNacimiento,@Nacionalidad)";

                sqlCmd.Parameters.AddWithValue("@Apellido", autorBE.Apellido);
                sqlCmd.Parameters.AddWithValue("@Nombre", autorBE.Nombre);
                sqlCmd.Parameters.AddWithValue("@FechaNacimiento", autorBE.FechaNacimiento);
                sqlCmd.Parameters.AddWithValue("@Nacionalidad", autorBE.Nacionalidad);
                sqlCmd.ExecuteNonQuery();

                sqlConn.Close();
            }
        }

        public void Update(AutorBE autorBE)
        {
            using (SqlConnection sqlConn = new SqlConnection(ConnectionDB.SQLServer()))
            {
                sqlConn.Open();

                SqlCommand sqlCmd = sqlConn.CreateCommand();
                sqlCmd.CommandText = "update Autores set "+
                                     "Apellido=@Apellido,Nombre=@Nombre,FechaNacimiento=@FechaNacimiento,Nacionalidad=@Nacionalidad "+
                                     "where ID=@ID";

                sqlCmd.Parameters.AddWithValue("@Apellido", autorBE.Apellido);
                sqlCmd.Parameters.AddWithValue("@Nombre", autorBE.Nombre);
                sqlCmd.Parameters.AddWithValue("@FechaNacimiento", autorBE.FechaNacimiento);
                sqlCmd.Parameters.AddWithValue("@Nacionalidad", autorBE.Nacionalidad);
                sqlCmd.Parameters.AddWithValue("@ID", autorBE.ID);
                sqlCmd.ExecuteNonQuery();

                sqlConn.Close();
            }
        }

        public void Delete(int ID)
        {
            using (SqlConnection sqlConn = new SqlConnection(ConnectionDB.SQLServer()))
            {
                sqlConn.Open();

                SqlCommand sqlCmd = sqlConn.CreateCommand();
                sqlCmd.CommandText = "delete from Autores where ID=@ID";

                sqlCmd.Parameters.AddWithValue("@ID", ID);
                sqlCmd.ExecuteNonQuery();

                sqlConn.Close();
            }
        }

        public AutorBE FindById(int ID)
        {
            AutorBE autorBE = null;

            using (SqlConnection sqlConn = new SqlConnection(ConnectionDB.SQLServer()))
            {
                sqlConn.Open();

                SqlCommand sqlCmd = sqlConn.CreateCommand();
                sqlCmd.CommandText = "select * from Autores where ID=@ID";

                sqlCmd.Parameters.AddWithValue("@ID", ID);
                
                SqlDataReader sqlDR=sqlCmd.ExecuteReader();
                if (sqlDR.Read())
                {
                    autorBE=new AutorBE();

                    autorBE.ID = sqlDR.GetInt32(0);
                    autorBE.Nombre= sqlDR.GetString(1);
                    autorBE.Apellido= sqlDR.GetString(2);
                    autorBE.FechaNacimiento = sqlDR.GetDateTime(3);
                    autorBE.Nacionalidad = sqlDR.GetInt32(4);
                }

                sqlConn.Close();
            }

            return autorBE;
        }

        public List<AutorBE> FindAll()
        {
            List<AutorBE> list=new List<AutorBE>();

            using (SqlConnection sqlConn = new SqlConnection(ConnectionDB.SQLServer()))
            {
                sqlConn.Open();

                SqlCommand sqlCmd = sqlConn.CreateCommand();
                sqlCmd.CommandText = "select * from Autores";

                SqlDataReader sqlDR = sqlCmd.ExecuteReader();
                while (sqlDR.Read())
                {
                    AutorBE autorBE = new AutorBE();

                    autorBE.ID = sqlDR.GetInt32(0);
                    autorBE.Nombre = sqlDR.GetString(1);
                    autorBE.Apellido = sqlDR.GetString(2);
                    autorBE.FechaNacimiento = sqlDR.GetDateTime(3);
                    autorBE.Nacionalidad = sqlDR.GetInt32(4);

                    list.Add(autorBE);
                }

                sqlConn.Close();
            }

            return list;
        }
    }
}
