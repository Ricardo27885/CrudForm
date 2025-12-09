using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudForm.DBcontext
{
    public class DbContext
    {
        private static string _connectionString = "Data Source=msi.;Initial Catalog=CursoSQL;Integrated Security=True; TrustServerCertificate=True";
        public SqlConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
