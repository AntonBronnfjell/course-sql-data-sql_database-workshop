using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL_Server___Basic_Operations_in_CSharp
{

    class classConnection
    {
        #region SQL Connection Properties
        
        private string connectionString = ConfigurationManager.ConnectionStrings["LocalServer"].ConnectionString;
        private SqlConnection connection;
        #endregion

        #region Constructor
        public classConnection()
        {
            connection = new SqlConnection(connectionString);
        }
        #endregion

        #region Open & Close Method
        public void Open()
        {
            connection.Open();
        }

        public void Close()
        {
            connection.Close();
        }
        #endregion

        #region Connection properties
        public SqlConnection  Connection { 
            get { return connection; }
            private set { connection = value; } 
        }
        #endregion
    }
}
