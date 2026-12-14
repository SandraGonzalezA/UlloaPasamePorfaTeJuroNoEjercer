using System;
using Oracle.ManagedDataAccess.Client;

namespace MiniSuper
{
    public static class ConexionOracle
    {
        public static OracleConnection CrearConexion()
        {
            string host = Environment.GetEnvironmentVariable("MS_DB_HOST") ?? "localhost";
            string port = Environment.GetEnvironmentVariable("MS_DB_PORT") ?? "1521";
            string sid = Environment.GetEnvironmentVariable("MS_DB_SID") ?? "ORCL";
            string user = Environment.GetEnvironmentVariable("MS_DB_USER") ?? "SYSTEM";
            string password = Environment.GetEnvironmentVariable("MS_DB_PASS") ?? "StrongPassword1";

            string dataSource = $"(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={host})(PORT={port}))(CONNECT_DATA=(SID={sid})))";
            string connStr = $"User Id={user};Password={password};Data Source={dataSource};";

            return new OracleConnection(connStr);
        }
    }

}
