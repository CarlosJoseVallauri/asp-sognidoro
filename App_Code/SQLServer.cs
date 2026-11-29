using System.Data.SqlClient;
using System.Data;
using System.Web;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

public static class SQLServer
{
    private static readonly string connectionString = $"Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={HttpContext.Current.Server.MapPath("./App_Data/Verifica.mdf")};Integrated Security=True";

    public static DataTable Query(string SQL) => Query(SQL, new Dictionary<string, object>());
    public static DataTable Query(string SQL, Dictionary<string, object> Params)
    {
        using (var Connection = new SqlConnection(connectionString))
        using (var Command = Connection.CreateCommand())
        {
            Command.CommandText = SQL;

            foreach (var param in Params)
            {
                Command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }

            Connection.Open();

            using (var Reader = Command.ExecuteReader())
            {
                var Table = new DataTable();
                Table.Load(Reader);
                return Table;
            }
        }
    }

    public static int NonQuery(string SQL) => NonQuery(SQL, new Dictionary<string, object>());
    public static int NonQuery(string SQL, Dictionary<string, object> Params)
    {
        using (var Connection = new SqlConnection(connectionString))
        using (var Command = Connection.CreateCommand())
        {
            Command.CommandText = SQL;

            foreach (var param in Params)
            {
                Command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }

            Connection.Open();

            return Command.ExecuteNonQuery();
        }
    }

    public static T Scalar<T>(string SQL) where T : class => Scalar<T>(SQL, new Dictionary<string, object>());
    public static T Scalar<T>(string SQL, Dictionary<string, object> Params) where T : class
    {
        using (var Connection = new SqlConnection(connectionString))
        using (var Command = Connection.CreateCommand())
        {
            Command.CommandText = SQL;

            foreach (var param in Params)
            {
                Command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }

            Connection.Open();

            return (Command.ExecuteScalar()) as T;
        }
    }
}
