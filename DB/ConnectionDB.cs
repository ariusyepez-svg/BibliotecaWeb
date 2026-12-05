using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//librería exclusiva para conexión a SQLServer
using System.Data.SqlClient;

namespace DB
{
    public class ConnectionDB
    {
        public static string SQLServer()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();

            builder.DataSource = "08SJMK1P2201I01";
            builder.InitialCatalog = "Biblioteca";
            builder.UserID = "sa";
            builder.Password = "1234";
            builder.IntegratedSecurity = false;

            return builder.ToString();
        }
    }
}
