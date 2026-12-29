using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace esdnevnikAndrejPivalica
{
    internal class Konekcija
    {
        static public SqlConnection Connect()

        {
            string CS = "Data Source=.\\SQLEXPRESS;Initial Catalog=ednevnik;Integrated Security=True;TrustServerCertificate=True;";
            SqlConnection veza = new SqlConnection(CS);
            return veza;
        }
        

    }
}