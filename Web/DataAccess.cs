using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Specialized;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Collections;
using System.Xml;
using System.Text;

namespace NW4
{
    public class DataAccess
    {
        //--------------------------------------------------------------------------------------
        // Easy way to access the connection string
        //--------------------------------------------------------------------------------------
        public static string ConnectionString
        {
            get
            {
                return Common.GetConfigSetting("ConnectStr");
            }
        }

        //--------------------------------------------------------------------------------------
        // Get the connection string from web.config file.
        //--------------------------------------------------------------------------------------
        public static string GetConnectionString(string ConnStrName)
        {
            return Common.GetConfigSetting("ConnectStr");
        }

        //--------------------------------------------------------------------------------------
        // Create a new DB connection
        //--------------------------------------------------------------------------------------
        public static SqlConnection GetConnection()
        {
            SqlConnection sqlConn = new SqlConnection(ConnectionString);
            sqlConn.Open();
            return sqlConn;
        }

        public static SqlConnection GetConnection(string cStr)
        {
            SqlConnection sqlConn = new SqlConnection(cStr);
            sqlConn.Open();
            return sqlConn;
        }

        //--------------------------------------------------------------------------------------
        // Execute the passed SQL and return a sqlDataReader
        //--------------------------------------------------------------------------------------
        public static SqlDataReader GetSQLReader(string SQL)
        {
            SqlConnection sqlConn;
            SqlCommand sqlCmd = null;

            try
            {
                sqlConn = GetConnection();
                sqlCmd = new SqlCommand(SQL, sqlConn);
                sqlCmd.CommandTimeout = 100;
                return sqlCmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw new Exception("Error executing SQL: " + SQL, ex);
            }
            finally
            {
                if (sqlCmd != null)
                {
                    if (sqlCmd.Connection != null)
                    {
                        if (sqlCmd.Connection.State == ConnectionState.Open)
                            sqlCmd.Connection.Close();
                    }

                    sqlCmd = null;
                }
            }
        }

        public static int ExecSQL(String SQL)
        {
            return ExecSQL(SQL, "");
        }

        //--------------------------------------------------------------------------------------
        // Execute a SQL command.
        //--------------------------------------------------------------------------------------
        public static int ExecSQL(String SQL, string cStr)
        {
            SqlConnection sqlConn;
            SqlCommand sqlCmd = null;
            int ReturnCode;

            try
            {
                if (cStr.Length == 0)
                    sqlConn = GetConnection();
                else
                {
                    cStr = ConnectionString;
                    sqlConn = GetConnection(cStr);
                }
                sqlCmd = new SqlCommand(SQL, sqlConn);
                ReturnCode = sqlCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error executing SQL: " + SQL, ex);
            }
            finally
            {
                if (sqlCmd != null)
                {
                    if (sqlCmd.Connection != null)
                    {
                        if (sqlCmd.Connection.State == ConnectionState.Open)
                            sqlCmd.Connection.Close();
                    }

                    sqlCmd = null;
                }
            }

            return ReturnCode;
        }

        //--------------------------------------------------------------------------------------
        // Execute a SQL command - substitue and passed parameters
        //--------------------------------------------------------------------------------------
        public static int ExecSQL(string SQL, SqlParameterCollection sqlParms)
        {
            SqlConnection sqlConn;
            SqlCommand sqlCmd = null;
            int ReturnCode;

            try
            {
                sqlConn = GetConnection();
                sqlCmd = new SqlCommand(SQL, sqlConn);
                foreach (SqlParameter sqlp in sqlParms)
                {
                    sqlCmd.Parameters.Add(sqlp);
                }
                ReturnCode = sqlCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error executing SQL: " + SQL, ex);
            }
            finally
            {
                if (sqlCmd != null)
                {
                    if (sqlCmd.Connection != null)
                    {
                        if (sqlCmd.Connection.State == ConnectionState.Open)
                            sqlCmd.Connection.Close();
                    }

                    sqlCmd = null;
                }
            }

            return ReturnCode;
        }

        //--------------------------------------------------------------------------------------
        // Execute a sql command on a passed in command object.
        //--------------------------------------------------------------------------------------
        public static int ExecSQL(SqlCommand sqlCmd)
        {
            int ReturnCode;

            try
            {
                ReturnCode = sqlCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error executing SQL: " + sqlCmd.CommandText, ex);
            }
            finally
            {
                if (sqlCmd != null)
                {
                    if (sqlCmd.Connection != null)
                    {
                        if (sqlCmd.Connection.State == ConnectionState.Open)
                            sqlCmd.Connection.Close();
                    }

                    sqlCmd = null;
                }
            }

            return ReturnCode;
        }

        //--------------------------------------------------------------------------------------
        // Execute a sql command using the passing in SQL, connection and transaction.
        //--------------------------------------------------------------------------------------
        public static int ExecSQL(string SQL, SqlConnection sqlConn, SqlTransaction sqlTrans)
        {
            SqlCommand sqlCmd = new SqlCommand(SQL, sqlConn, sqlTrans);
            int ReturnCode;

            try
            {
                ReturnCode = sqlCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error executing SQL: " + SQL, ex);
            }
            finally
            {
                if (sqlCmd != null)
                {
                    if (sqlCmd.Connection != null)
                    {
                        if (sqlCmd.Connection.State == ConnectionState.Open)
                            sqlCmd.Connection.Close();
                    }

                    sqlCmd = null;
                }
            }

            return ReturnCode;
        }

        //--------------------------------------------------------------------------------------
        // Take an array (collection) of strings (SQL statements) and execute them within a transaction.
        //--------------------------------------------------------------------------------------
        public static Boolean ExecSQL(System.Collections.ArrayList SQLList)
        {
            SqlConnection sqlConn;
            SqlCommand sqlCmd = null;
            SqlTransaction sqlTrans;
            String CurSQL = "";
            Boolean Success = true;

            try
            {
                sqlConn = GetConnection();
                sqlCmd = new SqlCommand();
                sqlTrans = sqlConn.BeginTransaction();
                foreach (String SQL in SQLList)
                {
                    CurSQL = SQL;
                    sqlCmd = new SqlCommand(SQL, sqlConn, sqlTrans);
                    sqlCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Success = false;
                sqlCmd.Transaction.Rollback();
                throw new Exception("Error executing SQL: " + CurSQL, ex);
            }
            finally
            {
                if (Success)
                {
                    sqlCmd.Transaction.Commit();
                }
                if (sqlCmd != null)
                {
                    if (sqlCmd.Connection != null)
                    {
                        if (sqlCmd.Connection.State == ConnectionState.Open)
                            sqlCmd.Connection.Close();
                    }

                    sqlCmd = null;
                }
            }

            return Success;
        }

        public static DataSet GetSQLDataSet(string SQL)
        {
            SqlConnection sqlConn = null;
            SqlCommand sqlCmd = null;
            DataSet ds = new DataSet();
            SqlDataAdapter myAdapter = new SqlDataAdapter();

            try
            {
                sqlConn = GetConnection();
                sqlCmd = new SqlCommand(SQL, sqlConn);
                sqlCmd.CommandTimeout = 100;
                myAdapter.SelectCommand = sqlCmd;
                myAdapter.Fill(ds);
            }
            catch(Exception ex)
            {
                throw new Exception("Error executing SQL: " + SQL, ex);
            }
            finally
            {
                if (sqlCmd != null)
                {
                    if (sqlCmd.Connection != null)
                    {
                        if (sqlCmd.Connection.State == ConnectionState.Open)
                            sqlCmd.Connection.Close();
                    }

                    sqlCmd = null;
                }
            }

            return ds;
        }

        //--------------------------------------------------------------------------------------
        // Examine the passed object - if it is null, return the passed null result otherwise
        // return the object.
        //--------------------------------------------------------------------------------------
        public static Object IfDBNull(Object Obj, Object ResultIfNull)
        {
            if (Obj is DBNull || Obj == null)
            {
                return ResultIfNull;
            }
            else
            {
                return Obj;
            }
        }

        //--------------------------------------------------------------------------------------
        // If object is null, return passed long otherwise return object casted to a long
        //--------------------------------------------------------------------------------------
        public static long IfDBNullLong(Object obj, long ResultIfNull)
        {
            if (obj is DBNull)
            {
                return (long)ResultIfNull;
            }
            else
            {
                return (long)obj;
            }
        }

        //--------------------------------------------------------------------------------------
        // If object is null, return passed int otherwise return object casted to a int
        //--------------------------------------------------------------------------------------
        public static int IfDBNullInt(Object obj, int ResultIfNull)
        {
            if (obj is DBNull)
            {
                return ResultIfNull;
            }
            else
            {
                return Convert.ToInt32(obj);
            }
        }

        //--------------------------------------------------------------------------------------
        // If object is null, return passed double otherwise return object casted to a double
        //--------------------------------------------------------------------------------------
        public static double IfDBNullDouble(Object obj, double ResultIfNull)
        {
            if (obj is DBNull)
            {
                return ResultIfNull;
            }
            else
            {
                return Convert.ToDouble(obj);
            }
        }

        public static decimal IfDBNullDecimal(Object obj, decimal ResultIfNull)
        {
            if (obj is DBNull)
            {
                return ResultIfNull;
            }
            else
            {
                return Convert.ToDecimal(obj);
            }
        }

        //--------------------------------------------------------------------------------------
        // If object is null, return value
        //--------------------------------------------------------------------------------------
        public static bool? IfDBNullableBool(object Obj, object ResultIfNull)
        {
            if (Obj is DBNull || Obj == null)
            {
                return (bool?)ResultIfNull;
            }
            else
            {
                return (bool?)Obj;
            }
        }

        public static string BoolToBit(bool b)
        {
            if (b)
                return "1";
            else
                return "0";
        }

        //--------------------------------------------------------------------------------------
        // If object is null, return passed string otherwise return object casted to a string
        //--------------------------------------------------------------------------------------
        public static String IfDBNullString(Object Obj)
        {
            if (Obj is DBNull || Obj == null)
            {
                return "";
            }
            else
            {
                return (String)Obj;
            }
        }

        //--------------------------------------------------------------------------------------
        // If object is null, return null date
        //--------------------------------------------------------------------------------------
        public static DateTime? IfDBNullDate(Object Obj)
        {
            DateTime? dtReturn = null;
            if (Obj is DBNull || Obj == null)
            {
                dtReturn = null;
            }
            else
            {
                dtReturn = DateTime.Parse(Obj.ToString());
            }
            return dtReturn;
        }

        //--------------------------------------------------------------------------------------
        // Format a string for a SQL statement. 
        //--------------------------------------------------------------------------------------
        public static string FormatDBString(string s)
        {
            if (s != null && s.Length > 0)
            {
                return "'" + s.Replace("'", "''") + "'";
            }
            else
            {
                return "NULL";
            }
        }

        //--------------------------------------------------------------------------------------
        // Format a string for use in a SQL command object. If null, we need the DB null value.
        //--------------------------------------------------------------------------------------
        public static object DBCommandString(string s)
        {
            if (s != null && s.Length > 0)
            {
                return s.Replace("'", "''");
            }
            else
            {
                return DBNull.Value;
            }
        }

        //--------------------------------------------------------------------------------------
        // Format a bool for use in a SQL command object. If null, we need the DB null value.
        //--------------------------------------------------------------------------------------
        public static object DBCommandParm(bool? b)
        {
            if (b != null)
            {
                return b;
            }
            else
            {
                return DBNull.Value;
            }
        }

        //--------------------------------------------------------------------------------------
        // A 0 value represents a null value for primary key columns - convert 0 back to null.
        //--------------------------------------------------------------------------------------
        public static string FormatDBID(int ID)
        {
            if (ID == 0)
            {
                return "NULL";
            }
            return ID.ToString();
        }

        //--------------------------------------------------------------------------------------
        // A 0 value represents a null value for primary key columns - convert 0 back to null.
        //--------------------------------------------------------------------------------------
        public static string FormatDBID(long ID)
        {
            if (ID == 0)
            {
                return "NULL";
            }
            return ID.ToString();
        }

        //--------------------------------------------------------------------------------------
        // Convert an integer to a string
        //--------------------------------------------------------------------------------------
        public static string FormatDBInt(int i)
        {
            return i.ToString();
        }

        //--------------------------------------------------------------------------------------
        // Convert an long to a string
        //--------------------------------------------------------------------------------------
        public static string FormatDBLong(long l)
        {
            return l.ToString();
        }

        //--------------------------------------------------------------------------------------
        // Convert an double to a string
        //--------------------------------------------------------------------------------------
        public static string FormatDBNumber(double num)
        {
            return num.ToString();
        }

        //--------------------------------------------------------------------------------------
        // Convert a date to a string
        //--------------------------------------------------------------------------------------
        public static string FormatDBDate(DateTime dt)
        {
            return "'" + dt.ToString() + "'";
        }

        //--------------------------------------------------------------------------------------
        // Convert a boolean to a string
        //--------------------------------------------------------------------------------------
        public static string FormatDBBool(bool b)
        {
            if (b)
            {
                return "-1";
            }
            else
            {
                return "0";
            }
        }

    }
}
