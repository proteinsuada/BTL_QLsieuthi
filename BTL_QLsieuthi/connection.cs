using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_QLsieuthi
{
    public class connection
    {

        public static string constr = "Data Source = DESKTOP-HCP90OM \\SQLEXPRESS;" +
          "Initial Catalog = QuanLySieuThi;"
          + "integrated security = true"
          ;
        public static SqlConnection getsql(){

            return new SqlConnection(constr);
        }
        public static void execute(string sqlquery,SqlParameter[] parameter = null){
            using (SqlConnection connection = getsql())
            {
                connection.Open();
                SqlCommand comm = new SqlCommand(sqlquery, connection);
                if (parameter != null)
                {
                    comm.Parameters.AddRange(parameter);
                }
                comm.ExecuteNonQuery();
            }

        }
        public static DataTable GetData(string query, SqlParameter[] parameters)
        {
            using (SqlConnection conn = getsql())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddRange(parameters);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        public static void getdatatogridview(DataGridView grid,string query)
        {
            using (SqlConnection connection = getsql())
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                grid.DataSource = dt;
            }

        }
        public static DataTable getdatatable(string query)
        {
            using (SqlConnection connection = getsql())
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

    }
}
