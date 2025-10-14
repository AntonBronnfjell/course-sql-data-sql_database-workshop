using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL_Server___Basic_Operations_in_CSharp
{
    class classDatabaseEditor : classConnection
    {
        #region Server Info
        public List<string> GetDatabaseList()
        {
            Open();
            SqlCommand sqlCommand = new SqlCommand("get_database_list", Connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            return GetList_DataReader(sqlCommand, "DATABASE_NAME");
        }
        public List<string> GetTableList(string DatabaseName)
        {
            Open();
            SqlCommand sqlCommand = new SqlCommand("get_tables_list", Connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@DatabaseName", DatabaseName);
            return GetList_DataReader(sqlCommand, "TABLE_NAME");
        }

        public List<string> GetColumnList(string DatabaseName, string TableName)
        {
            List<string> generatedList = new List<string>();
            SqlCommand sqlCommand = new SqlCommand(string.Format("use {0}; select COLUMN_NAME, DATA_TYPE from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = '{1}';", DatabaseName, TableName), Connection);
            Open();
            SqlDataReader dataReader = sqlCommand.ExecuteReader();
            while (dataReader.Read())
            {
                generatedList.Add(string.Format("{0} [{1}]", dataReader["COLUMN_NAME"].ToString(), dataReader["DATA_TYPE"].ToString()));
            }
            Close();
            return generatedList;
        }

        public List<string> GetComboColumnList(string DatabaseName, string TableName)
        {
            List<string> generatedList = new List<string>();
            SqlCommand sqlCommand = new SqlCommand(string.Format("use {0}; select COLUMN_NAME, DATA_TYPE from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = '{1}';", DatabaseName, TableName), Connection);
            Open();
            SqlDataReader dataReader = sqlCommand.ExecuteReader();
            while (dataReader.Read())
            {
                generatedList.Add(dataReader["COLUMN_NAME"].ToString());
            }
            Close();
            return generatedList;
        }

        #endregion

        #region Database Basic Functions

        public void CreateDatabase(string DatabaseName)
        {
            Open();
            SqlCommand sqlCommand = new SqlCommand("create_database", Connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@DatabaseName", DatabaseName);
            #pragma warning disable CS0642 // Possible mistaken empty statement
            using (SqlDataReader dataReader = sqlCommand.ExecuteReader()) ;
            #pragma warning restore CS0642 // Possible mistaken empty statement
            Close();
        }
        public void DropDatabase(string DatabaseName)
        {
            Open();
            SqlCommand sqlCommand = new SqlCommand("truncate_table", Connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@DatabaseName", DatabaseName);
            #pragma warning disable CS0642 // Possible mistaken empty statement
            using (SqlDataReader dataReader = sqlCommand.ExecuteReader()) ;
            #pragma warning restore CS0642 // Possible mistaken empty statement
            Close();
        }

        public void DropTable(string DatabaseName, string TableName)
        {
            Open();
            SqlCommand sqlCommand = new SqlCommand("drop_table", Connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@DatabaseName", DatabaseName);
            sqlCommand.Parameters.AddWithValue("@TableName", TableName);
            #pragma warning disable CS0642 // Possible mistaken empty statement
            using (SqlDataReader dataReader = sqlCommand.ExecuteReader()) ;
            #pragma warning restore CS0642 // Possible mistaken empty statement
            Close();
        }

        #endregion

        #region Table Basic Functions

        public void TruncateTable(string DatabaseName, string TableName)
        {
            Open();
            SqlCommand sqlCommand = new SqlCommand("truncate_table", Connection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@DatabaseName", DatabaseName);
            sqlCommand.Parameters.AddWithValue("@TableName", TableName);
            #pragma warning disable CS0642 // Possible mistaken empty statement
            using (SqlDataReader dataReader = sqlCommand.ExecuteReader()) ;
            #pragma warning restore CS0642 // Possible mistaken empty statement
            Close();
        }

        public void RunQuery(string query)
        {
            string[] multpleQueries = query.Split('_');
            SqlCommand sqlCommand = new SqlCommand(string.Empty, Connection);
            Open();
            for (int i = 0; i < multpleQueries.Length; i++)
            {
                sqlCommand.CommandText = multpleQueries[i];
                sqlCommand.ExecuteNonQuery();
            }
            Close();
        }
        #endregion

        #region Table Query Dinamically Generation
        
        public void CreateTable(List<List<string>> listValues, string DatabaseName, string tableName)
        {
            string fieldQuery = @"", mainQuery;
            for (int row = 0; row < listValues.Count; row++)
            {
                for (int column = 0; column < listValues[row].Count; column++)
                {
                    if ((listValues[row][2] != "" && column == 2) || 
                        (listValues[row][0] != "" && column == 0) || 
                        (listValues[row][1] != "" && column == 1) || 
                        (listValues[row][6] != "" && column == 6))
                    {
                        fieldQuery = fieldQuery + listValues[row][column] + " ";
                    }
                    else if (listValues[row][3] == "true" && column == 3)
                    {
                        fieldQuery = fieldQuery + "not null ";
                    }
                    else if (listValues[row][4] == "true" && column == 4)
                    {

                    }
                    else if (listValues[row][5] == "true" && column == 5)
                    {
                        fieldQuery = fieldQuery + "identity(1,1) ";
                    }
                }
                if (!(row == listValues.Count - 1))
                {
                    fieldQuery = fieldQuery + ", ";
                }
            }
            mainQuery = string.Format("use {2}_ create table {0}({1});_ use master", tableName, fieldQuery, DatabaseName);
            RunQuery(mainQuery);
        }

        #endregion

        #region Column Basic Functions

        public void AlterColumn(string Database, string TableName, string ColumnName, string Type)
        {
            SqlCommand sqlCommand = new SqlCommand(string.Format("use {0}; alter table {1} alter column {2} {3};", Database, TableName, ColumnName, Type), Connection);
            Open();
            using (SqlDataReader dataReader = sqlCommand.ExecuteReader()) ;
            Close();
        }

        #endregion

        #region Class Utility
        private List<string> GetList_DataReader(SqlCommand sqlCommand, string ColumnName)
        {
            List<string> generatedList = new List<string>();
            SqlDataReader dataReader = sqlCommand.ExecuteReader();
            while (dataReader.Read())
            {
                generatedList.Add((string)dataReader[ColumnName]);
            }
            Close();
            return generatedList;
        }

        #endregion

        //Made by Pedro Antonio Escalante Martinez
    }
}
