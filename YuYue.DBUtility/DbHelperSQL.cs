using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Text;
using log4net;

namespace YuYue.DBUtility
{
	// Token: 0x02000004 RID: 4
	public abstract class DbHelperSQL
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002144 File Offset: 0x00000344
		private static string ConnectionString
		{
			get
			{
				string _ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
				if (_ConnectionString == null)
				{
					_ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
				}
				return _ConnectionString;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000217F File Offset: 0x0000037F
		public static string[] Connection
		{
			get
			{
				return new string[]
				{
					DbHelperSQL.ConnectionString
				};
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002190 File Offset: 0x00000390
		public static void ConnectDB()
		{
			using (SqlConnection connection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				new DataSet();
				connection.Open();
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000021D4 File Offset: 0x000003D4
		public static int GetMaxID(string FieldName, string TableName)
		{
			int result;
			try
			{
				object obj = DbHelperSQL.GetSingle("select max(" + FieldName + ")+1 from " + TableName, null);
				if (obj == null)
				{
					result = 1;
				}
				else
				{
					result = int.Parse(obj.ToString());
				}
			}
			catch (Exception ex)
			{
				DbHelperSQL.log.Error(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002234 File Offset: 0x00000434
		public static bool Exists(string strSql, string[] ConnStr = null)
		{
			bool result;
			try
			{
				object obj = DbHelperSQL.GetSingle(strSql, ConnStr);
				int cmdresult;
				if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
				{
					cmdresult = 0;
				}
				else
				{
					cmdresult = int.Parse(obj.ToString());
				}
				if (cmdresult == 0)
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSql, ex.Message));
				result = false;
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022B0 File Offset: 0x000004B0
		public static bool Exists(string strSql, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			bool result;
			try
			{
				object obj = DbHelperSQL.GetSingle(strSql, cmdParms, ConnStr);
				int cmdresult;
				if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
				{
					cmdresult = 0;
				}
				else
				{
					cmdresult = int.Parse(obj.ToString());
				}
				if (cmdresult == 0)
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSql, ex.Message));
				result = false;
			}
			return result;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000232C File Offset: 0x0000052C
		public static int ExecuteSql(string SQLString, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand cmd = new SqlCommand(SQLString, connection))
				{
					cmd.CommandTimeout = 180;
					try
					{
						connection.Open();
						int num = cmd.ExecuteNonQuery();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						result = num;
					}
					catch (SqlException E)
					{
						connection.Close();
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, E.Message));
						throw new Exception(E.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000023F8 File Offset: 0x000005F8
		public static int ExecuteSqlByTime(string SQLString, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand cmd = new SqlCommand(SQLString, connection))
				{
					try
					{
						connection.Open();
						cmd.CommandTimeout = Times;
						int num = cmd.ExecuteNonQuery();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						result = num;
					}
					catch (SqlException E)
					{
						connection.Close();
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, E.Message));
						throw new Exception(E.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000024C0 File Offset: 0x000006C0
		public static int ExecuteSqlTran(ArrayList SQLStringList, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int rows = 0;
			using (SqlConnection conn = new SqlConnection(ConnStr[0]))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand();
				cmd.Connection = conn;
				SqlTransaction tx = conn.BeginTransaction();
				cmd.Transaction = tx;
				int index = 0;
				try
				{
					for (int i = 0; i < SQLStringList.Count; i++)
					{
						index = i;
						string strsql = SQLStringList[i].ToString();
						if (strsql.Trim().Length > 1)
						{
							cmd.CommandText = strsql;
							rows += cmd.ExecuteNonQuery();
							DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], strsql));
						}
					}
					tx.Commit();
				}
				catch (SqlException E)
				{
					tx.Rollback();
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLStringList[index], E.Message));
					throw new Exception(E.Message);
				}
			}
			return rows;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025D8 File Offset: 0x000007D8
		public static int ExecuteSql(string SQLString, string content, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand cmd = new SqlCommand(SQLString, connection);
				SqlParameter parameter = new SqlParameter("@content", SqlDbType.NText);
				parameter.Value = content;
				cmd.Parameters.Add(parameter);
				StringBuilder obj = DbHelperSQL.strInfos;
				lock (obj)
				{
					DbHelperSQL.strInfos.Clear();
					if (parameter.SqlDbType == SqlDbType.NVarChar || parameter.SqlDbType == SqlDbType.NChar || parameter.SqlDbType == SqlDbType.VarChar || parameter.SqlDbType == SqlDbType.Char || parameter.SqlDbType == SqlDbType.NText || parameter.SqlDbType == SqlDbType.Text)
					{
						DbHelperSQL.strInfos.AppendFormat("declare {0} {1}(max)  set {0}='{2}'\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
					}
					else if (parameter.SqlDbType == SqlDbType.DateTime || parameter.SqlDbType == SqlDbType.Date || parameter.SqlDbType == SqlDbType.Time)
					{
						DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}='{2}'\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
					}
					else if (parameter.SqlDbType == SqlDbType.UniqueIdentifier)
					{
						DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}='{2}'\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
					}
					else if (parameter.SqlDbType == SqlDbType.Bit)
					{
						DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}={2}\r\n", parameter.ParameterName, parameter.SqlDbType, ((bool)parameter.Value) ? 1 : 0);
					}
					else
					{
						DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}={2}\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
					}
				}
				try
				{
					connection.Open();
					int num = cmd.ExecuteNonQuery();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
					result = num;
				}
				catch (SqlException E)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, E.Message));
					throw new Exception(E.Message);
				}
				finally
				{
					cmd.Dispose();
					connection.Close();
				}
			}
			return result;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002870 File Offset: 0x00000A70
		public static object ExecuteSqlGet(string SQLString, string content, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			object result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand cmd = new SqlCommand(SQLString, connection);
				SqlParameter myParameter = new SqlParameter("@content", SqlDbType.NText);
				myParameter.Value = content;
				cmd.Parameters.Add(myParameter);
				try
				{
					connection.Open();
					object obj = cmd.ExecuteScalar();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
					if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
					{
						result = null;
					}
					else
					{
						result = obj;
					}
				}
				catch (SqlException E)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, E.Message));
					throw new Exception(E.Message);
				}
				finally
				{
					cmd.Dispose();
					connection.Close();
				}
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002974 File Offset: 0x00000B74
		public static int ExecuteSqlInsertImg(string strSQL, byte[] fs, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand cmd = new SqlCommand(strSQL, connection);
				SqlParameter myParameter = new SqlParameter("@fs", SqlDbType.Image);
				myParameter.Value = fs;
				cmd.Parameters.Add(myParameter);
				try
				{
					connection.Open();
					int num = cmd.ExecuteNonQuery();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], strSQL));
					result = num;
				}
				catch (SqlException E)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSQL, E.Message));
					throw new Exception(E.Message);
				}
				finally
				{
					cmd.Dispose();
					connection.Close();
				}
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002A58 File Offset: 0x00000C58
		public static object GetSingle(string SQLString, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			object result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand cmd = new SqlCommand(SQLString, connection))
				{
					try
					{
						connection.Open();
						object obj = cmd.ExecuteScalar();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
						{
							result = null;
						}
						else
						{
							result = obj;
						}
					}
					catch (SqlException e)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, e.Message));
						connection.Close();
						throw new Exception(e.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002B38 File Offset: 0x00000D38
		public static object GetSingle(string SQLString, string _connstr)
		{
			object result;
			using (SqlConnection connection = new SqlConnection(_connstr))
			{
				using (SqlCommand cmd = new SqlCommand(SQLString, connection))
				{
					try
					{
						connection.Open();
						object obj = cmd.ExecuteScalar();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", _connstr, SQLString));
						if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
						{
							result = null;
						}
						else
						{
							result = obj;
						}
					}
					catch (SqlException e)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", _connstr, SQLString, e.Message));
						connection.Close();
						throw new Exception(e.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002C04 File Offset: 0x00000E04
		public static object GetSingle(string SQLString, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			object result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand cmd = new SqlCommand(SQLString, connection))
				{
					try
					{
						connection.Open();
						cmd.CommandTimeout = Times;
						object obj = cmd.ExecuteScalar();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
						if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
						{
							result = null;
						}
						else
						{
							result = obj;
						}
					}
					catch (SqlException e)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, e.Message));
						connection.Close();
						throw new Exception(e.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002CEC File Offset: 0x00000EEC
		public static SqlDataReader ExecuteReader(string strSQL, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			SqlConnection connection = new SqlConnection(ConnStr[0]);
			SqlCommand cmd = new SqlCommand(strSQL, connection);
			SqlDataReader result;
			try
			{
				connection.Open();
				SqlDataReader sqlDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], strSQL));
				result = sqlDataReader;
			}
			catch (SqlException e)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], strSQL, e.Message));
				throw new Exception(e.Message);
			}
			return result;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002D80 File Offset: 0x00000F80
		public static DataSet Query(string SQLString, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				DataSet ds = new DataSet();
				try
				{
					connection.Open();
					new SqlDataAdapter(SQLString, connection).Fill(ds, "ds");
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
					throw new Exception(ex.Message);
				}
				result = ds;
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002E34 File Offset: 0x00001034
		public static DataSet Query(string SQLString, string _connstr)
		{
			DataSet result;
			using (SqlConnection connection = new SqlConnection(_connstr))
			{
				DataSet ds = new DataSet();
				try
				{
					connection.Open();
					new SqlDataAdapter(SQLString, connection).Fill(ds, "ds");
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", _connstr, SQLString));
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", _connstr, SQLString, ex.Message));
					throw new Exception(ex.Message);
				}
				result = ds;
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002ED4 File Offset: 0x000010D4
		public static DataSet Query(string SQLString, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				DataSet ds = new DataSet();
				try
				{
					connection.Open();
					new SqlDataAdapter(SQLString, connection)
					{
						SelectCommand = 
						{
							CommandTimeout = Times
						}
					}.Fill(ds, "ds");
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStr[0], SQLString));
				}
				catch (SqlException ex)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStr[0], SQLString, ex.Message));
					throw new Exception(ex.Message);
				}
				result = ds;
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002F94 File Offset: 0x00001194
		public static int ExecuteSql(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand cmd = new SqlCommand())
				{
					try
					{
						DbHelperSQL.PrepareCommand(cmd, connection, null, SQLString, cmdParms);
						int num = cmd.ExecuteNonQuery();
						cmd.Parameters.Clear();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", ConnStr[0], SQLString, DbHelperSQL.strInfos.ToString()));
						result = num;
					}
					catch (SqlException E)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
						{
							ConnStr[0],
							SQLString,
							DbHelperSQL.strInfos.ToString(),
							E.Message
						}));
						throw new Exception(E.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003084 File Offset: 0x00001284
		public static void ExecuteSqlTran(Hashtable SQLStringList, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			using (SqlConnection conn = new SqlConnection(ConnStr[0]))
			{
				conn.Open();
				using (SqlTransaction trans = conn.BeginTransaction())
				{
					SqlCommand cmd = new SqlCommand();
					try
					{
						foreach (object obj in SQLStringList)
						{
							DictionaryEntry myDE = (DictionaryEntry)obj;
							string cmdText = myDE.Key.ToString();
							SqlParameter[] cmdParms = (SqlParameter[])myDE.Value;
							DbHelperSQL.PrepareCommand(cmd, conn, trans, cmdText, cmdParms);
							cmd.ExecuteNonQuery();
							cmd.Parameters.Clear();
							trans.Commit();
							DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", ConnStr[0], cmdText, DbHelperSQL.strInfos.ToString()));
						}
					}
					catch (Exception E)
					{
						DbHelperSQL.log.Error(E.Message);
						trans.Rollback();
						throw;
					}
				}
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000031B8 File Offset: 0x000013B8
		public static object GetSingle(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			object result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				using (SqlCommand cmd = new SqlCommand())
				{
					try
					{
						DbHelperSQL.PrepareCommand(cmd, connection, null, SQLString, cmdParms);
						object obj = cmd.ExecuteScalar();
						cmd.Parameters.Clear();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", ConnStr[0], SQLString, DbHelperSQL.strInfos.ToString()));
						if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
						{
							result = null;
						}
						else
						{
							result = obj;
						}
					}
					catch (SqlException e)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
						{
							ConnStr[0],
							SQLString,
							DbHelperSQL.strInfos.ToString(),
							e.Message
						}));
						throw new Exception(e.Message);
					}
				}
			}
			return result;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000032C8 File Offset: 0x000014C8
		public static SqlDataReader ExecuteReader(string SQLString, string[] ConnStr = null, params SqlParameter[] cmdParms)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			SqlConnection connection = new SqlConnection(ConnStr[0]);
			SqlCommand cmd = new SqlCommand();
			SqlDataReader result;
			try
			{
				DbHelperSQL.PrepareCommand(cmd, connection, null, SQLString, cmdParms);
				SqlDataReader myReader = cmd.ExecuteReader();
				cmd.Parameters.Clear();
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", ConnStr[0], SQLString, DbHelperSQL.strInfos.ToString()));
				result = myReader;
			}
			catch (SqlException e)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
				{
					ConnStr[0],
					SQLString,
					DbHelperSQL.strInfos.ToString(),
					e.Message
				}));
				throw new Exception(e.Message);
			}
			return result;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003390 File Offset: 0x00001590
		public static DataSet Query(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand cmd = new SqlCommand();
				DbHelperSQL.PrepareCommand(cmd, connection, null, SQLString, cmdParms);
				using (SqlDataAdapter da = new SqlDataAdapter(cmd))
				{
					DataSet ds = new DataSet();
					try
					{
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", ConnStr[0], SQLString, DbHelperSQL.strInfos.ToString()));
						da.Fill(ds, "ds");
						cmd.Parameters.Clear();
					}
					catch (SqlException ex)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
						{
							ConnStr[0],
							SQLString,
							DbHelperSQL.strInfos.ToString(),
							ex.Message
						}));
						throw new Exception(ex.Message);
					}
					result = ds;
				}
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000349C File Offset: 0x0000169C
		public static DataSet QueryNolog(string SQLString, SqlParameter[] cmdParms, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				SqlCommand cmd = new SqlCommand();
				DbHelperSQL.PrepareCommand(cmd, connection, null, SQLString, cmdParms);
				using (SqlDataAdapter da = new SqlDataAdapter(cmd))
				{
					DataSet ds = new DataSet();
					try
					{
						da.Fill(ds, "ds");
						cmd.Parameters.Clear();
					}
					catch (SqlException ex)
					{
						throw new Exception(ex.Message);
					}
					result = ds;
				}
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003548 File Offset: 0x00001748
		private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
		{
			StringBuilder obj = DbHelperSQL.strInfos;
			lock (obj)
			{
				DbHelperSQL.strInfos.Clear();
				if (conn.State != ConnectionState.Open)
				{
					conn.Open();
				}
				cmd.Connection = conn;
				cmd.CommandText = cmdText;
				if (trans != null)
				{
					cmd.Transaction = trans;
				}
				cmd.CommandType = CommandType.Text;
				if (cmdParms != null)
				{
					foreach (SqlParameter parameter in cmdParms)
					{
						if (parameter.SqlDbType == SqlDbType.NVarChar || parameter.SqlDbType == SqlDbType.NChar || parameter.SqlDbType == SqlDbType.VarChar || parameter.SqlDbType == SqlDbType.Char || parameter.SqlDbType == SqlDbType.NText || parameter.SqlDbType == SqlDbType.Text)
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}(max)  set {0}='{2}'\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
						}
						else if (parameter.SqlDbType == SqlDbType.DateTime || parameter.SqlDbType == SqlDbType.Date || parameter.SqlDbType == SqlDbType.Time)
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}='{2}'\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
						}
						else if (parameter.SqlDbType == SqlDbType.UniqueIdentifier)
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}='{2}'\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
						}
						else if (parameter.SqlDbType == SqlDbType.Bit)
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}={2}\r\n", parameter.ParameterName, parameter.SqlDbType, ((bool)parameter.Value) ? 1 : 0);
						}
						else
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}={2}\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
						}
						if ((parameter.Direction == ParameterDirection.InputOutput || parameter.Direction == ParameterDirection.Input) && parameter.Value == null)
						{
							parameter.Value = DBNull.Value;
						}
						cmd.Parameters.Add(parameter);
					}
				}
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003788 File Offset: 0x00001988
		public static SqlDataReader RunProcedureReader(string storedProcName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			SqlDataReader result;
			try
			{
				SqlConnection sqlConnection = new SqlConnection(ConnStr[0]);
				sqlConnection.Open();
				SqlCommand sqlCommand = DbHelperSQL.BuildQueryCommand(sqlConnection, storedProcName, parameters);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
				result = sqlDataReader;
			}
			catch (SqlException e)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}\r\n\r\n错误：\r\n{3}", new object[]
				{
					ConnStr[0],
					storedProcName,
					DbHelperSQL.strInfos.ToString(),
					e.Message
				}));
				throw new Exception(e.Message);
			}
			return result;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003844 File Offset: 0x00001A44
		public static DataSet RunProcedure(string storedProcName, IDataParameter[] parameters, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					DataSet dataSet = new DataSet();
					connection.Open();
					new SqlDataAdapter(storedProcName, connection)
					{
						SelectCommand = DbHelperSQL.BuildQueryCommand(connection, storedProcName, parameters)
					}.Fill(dataSet);
					connection.Close();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					result = dataSet;
				}
				catch (SqlException e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						e.Message
					}));
					throw new Exception(e.Message);
				}
			}
			return result;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000392C File Offset: 0x00001B2C
		public static DataSet RunProcedure(string storedProcName, IDataParameter[] parameters, string tableName, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					DataSet dataSet = new DataSet();
					connection.Open();
					SqlDataAdapter sqlDA = new SqlDataAdapter();
					sqlDA.SelectCommand = DbHelperSQL.BuildQueryCommand(connection, storedProcName, parameters);
					if (tableName == "")
					{
						sqlDA.Fill(dataSet);
					}
					else
					{
						sqlDA.Fill(dataSet, tableName);
					}
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					connection.Close();
					result = dataSet;
				}
				catch (SqlException e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						e.Message
					}));
					throw new Exception(e.Message);
				}
			}
			return result;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003A30 File Offset: 0x00001C30
		public static DataSet RunProcedure(string storedProcName, IDataParameter[] parameters, string tableName, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			DataSet result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					DataSet dataSet = new DataSet();
					connection.Open();
					SqlDataAdapter sqlDA = new SqlDataAdapter();
					sqlDA.SelectCommand = DbHelperSQL.BuildQueryCommand(connection, storedProcName, parameters);
					sqlDA.SelectCommand.CommandTimeout = Times;
					if (tableName == "")
					{
						sqlDA.Fill(dataSet);
					}
					else
					{
						sqlDA.Fill(dataSet, tableName);
					}
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					connection.Close();
					result = dataSet;
				}
				catch (SqlException e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						e.Message
					}));
					throw new Exception(e.Message);
				}
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003B44 File Offset: 0x00001D44
		private static SqlCommand BuildQueryCommand(SqlConnection connection, string storedProcName, IDataParameter[] parameters)
		{
			SqlCommand command = new SqlCommand(storedProcName, connection);
			command.CommandType = CommandType.StoredProcedure;
			StringBuilder obj = DbHelperSQL.strInfos;
			lock (obj)
			{
				DbHelperSQL.strInfos.Clear();
				foreach (SqlParameter parameter in parameters)
				{
					if (parameter != null)
					{
						if (parameter.SqlDbType == SqlDbType.NVarChar || parameter.SqlDbType == SqlDbType.NChar || parameter.SqlDbType == SqlDbType.VarChar || parameter.SqlDbType == SqlDbType.Char || parameter.SqlDbType == SqlDbType.NText || parameter.SqlDbType == SqlDbType.Text)
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}(max)  set {0}='{2}'\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
						}
						else if (parameter.SqlDbType == SqlDbType.DateTime || parameter.SqlDbType == SqlDbType.Date || parameter.SqlDbType == SqlDbType.Time)
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}='{2}'\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
						}
						else if (parameter.SqlDbType == SqlDbType.UniqueIdentifier)
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}='{2}'\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
						}
						else if (parameter.SqlDbType == SqlDbType.Bit)
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}={2}\r\n", parameter.ParameterName, parameter.SqlDbType, ((bool)parameter.Value) ? 1 : 0);
						}
						else
						{
							DbHelperSQL.strInfos.AppendFormat("declare {0} {1}  set {0}={2}\r\n", parameter.ParameterName, parameter.SqlDbType, parameter.Value);
						}
						if ((parameter.Direction == ParameterDirection.InputOutput || parameter.Direction == ParameterDirection.Input) && parameter.Value == null)
						{
							parameter.Value = DBNull.Value;
						}
						command.Parameters.Add(parameter);
					}
				}
			}
			return command;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003D70 File Offset: 0x00001F70
		public static int RunProcedure(string storedProcName, IDataParameter[] parameters, out int rowsAffected, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					connection.Open();
					SqlCommand command = DbHelperSQL.BuildIntCommand(connection, storedProcName, parameters);
					rowsAffected = command.ExecuteNonQuery();
					int num = (int)command.Parameters["ReturnValue"].Value;
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					result = num;
				}
				catch (SqlException e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						e.Message
					}));
					throw new Exception(e.Message);
				}
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003E58 File Offset: 0x00002058
		public static int RunProcedure(string storedProcName, IDataParameter[] parameters, out int rowsAffected, int Times, string[] ConnStr = null)
		{
			if (ConnStr == null || ConnStr.Length == 0)
			{
				ConnStr = DbHelperSQL.Connection;
			}
			int result;
			using (SqlConnection connection = new SqlConnection(ConnStr[0]))
			{
				try
				{
					connection.Open();
					SqlCommand command = DbHelperSQL.BuildIntCommand(connection, storedProcName, parameters);
					command.CommandTimeout = Times;
					rowsAffected = command.ExecuteNonQuery();
					int num = (int)command.Parameters["ReturnValue"].Value;
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}", ConnStr[0], storedProcName, DbHelperSQL.strInfos.ToString()));
					result = num;
				}
				catch (SqlException e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\nexec {1}\r\n\r\n错误：\r\n{3}", new object[]
					{
						ConnStr[0],
						storedProcName,
						DbHelperSQL.strInfos.ToString(),
						e.Message
					}));
					throw new Exception(e.Message);
				}
			}
			return result;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003F4C File Offset: 0x0000214C
		private static SqlCommand BuildIntCommand(SqlConnection connection, string storedProcName, IDataParameter[] parameters)
		{
			DbHelperSQL.log.Info(storedProcName);
			SqlCommand sqlCommand = DbHelperSQL.BuildQueryCommand(connection, storedProcName, parameters);
			sqlCommand.Parameters.Add(new SqlParameter("ReturnValue", SqlDbType.Int, 4, ParameterDirection.ReturnValue, false, 0, 0, string.Empty, DataRowVersion.Default, null));
			return sqlCommand;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003F94 File Offset: 0x00002194
		public static int ExecuteSql(SqlConnection connection, SqlTransaction trans, string SQLString)
		{
			int result;
			using (SqlCommand cmd = new SqlCommand(SQLString, connection))
			{
				try
				{
					cmd.Connection = connection;
					cmd.Transaction = trans;
					int num = cmd.ExecuteNonQuery();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", DbHelperSQL.connectionString, SQLString));
					result = num;
				}
				catch (SqlException e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", DbHelperSQL.connectionString, SQLString, e.Message));
					throw e;
				}
			}
			return result;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004024 File Offset: 0x00002224
		public static int ExecuteSqlTran(List<CommandInfo> list, List<CommandInfo> oracleCmdSqlList)
		{
			StringBuilder _sqlTextAll = new StringBuilder();
			int result;
			using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand();
				cmd.Connection = conn;
				SqlTransaction tx = conn.BeginTransaction();
				cmd.Transaction = tx;
				try
				{
					foreach (CommandInfo myDE in list)
					{
						string cmdText = myDE.CommandText;
						_sqlTextAll.AppendLine(cmdText);
						SqlParameter[] cmdParms = (SqlParameter[])myDE.Parameters;
						DbHelperSQL.PrepareCommand(cmd, conn, tx, cmdText, cmdParms);
						if (myDE.EffentNextType == EffentNextType.SolicitationEvent)
						{
							if (myDE.CommandText.ToLower().IndexOf("count(") == -1)
							{
								tx.Rollback();
								throw new Exception("违背要求" + myDE.CommandText + "必须符合select count(..的格式");
							}
							object obj = cmd.ExecuteScalar();
							if (obj == null)
							{
								DBNull value = DBNull.Value;
							}
							if (Convert.ToInt32(obj) > 0)
							{
								myDE.OnSolicitationEvent();
							}
						}
						if (myDE.EffentNextType == EffentNextType.WhenHaveContine || myDE.EffentNextType == EffentNextType.WhenNoHaveContine)
						{
							if (myDE.CommandText.ToLower().IndexOf("count(") == -1)
							{
								tx.Rollback();
								throw new Exception("SQL:违背要求" + myDE.CommandText + "必须符合select count(..的格式");
							}
							object obj2 = cmd.ExecuteScalar();
							if (obj2 != null || obj2 == DBNull.Value)
							{
							}
							bool isHave = Convert.ToInt32(obj2) > 0;
							if (myDE.EffentNextType == EffentNextType.WhenHaveContine && !isHave)
							{
								tx.Rollback();
								throw new Exception("SQL:违背要求" + myDE.CommandText + "返回值必须大于0");
							}
							if (myDE.EffentNextType == EffentNextType.WhenNoHaveContine && isHave)
							{
								tx.Rollback();
								throw new Exception("SQL:违背要求" + myDE.CommandText + "返回值必须等于0");
							}
						}
						else
						{
							int val = cmd.ExecuteNonQuery();
							if (myDE.EffentNextType == EffentNextType.ExcuteEffectRows && val == 0)
							{
								tx.Rollback();
								throw new Exception("SQL:违背要求" + myDE.CommandText + "必须有影响行");
							}
							cmd.Parameters.Clear();
						}
					}
					tx.Commit();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", DbHelperSQL.connectionString, _sqlTextAll, DbHelperSQL.strInfos.ToString()));
					result = 1;
				}
				catch (SqlException e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
					{
						DbHelperSQL.connectionString,
						_sqlTextAll,
						DbHelperSQL.strInfos.ToString(),
						e.Message
					}));
					tx.Rollback();
					throw e;
				}
				catch (Exception e2)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
					{
						DbHelperSQL.connectionString,
						_sqlTextAll,
						DbHelperSQL.strInfos.ToString(),
						e2.Message
					}));
					tx.Rollback();
					throw e2;
				}
			}
			return result;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004380 File Offset: 0x00002580
		public static int ExecuteSqlTran(List<string> SQLStringList)
		{
			int result;
			using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand();
				cmd.Connection = conn;
				SqlTransaction tx = conn.BeginTransaction();
				cmd.Transaction = tx;
				try
				{
					int count = 0;
					for (int i = 0; i < SQLStringList.Count; i++)
					{
						string strsql = SQLStringList[i];
						if (strsql.Trim().Length > 1)
						{
							cmd.CommandText = strsql;
							count += cmd.ExecuteNonQuery();
						}
					}
					tx.Commit();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", DbHelperSQL.connectionString, string.Join("\r\n", SQLStringList.ToArray())));
					result = count;
				}
				catch (Exception e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", DbHelperSQL.connectionString, string.Join("\r\n", SQLStringList.ToArray()), e.Message));
					tx.Rollback();
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004494 File Offset: 0x00002694
		public static DataSet Query(SqlConnection connection, SqlTransaction trans, string SQLString)
		{
			DataSet ds = new DataSet();
			try
			{
				new SqlDataAdapter(SQLString, connection)
				{
					SelectCommand = 
					{
						Transaction = trans
					}
				}.Fill(ds, "ds");
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", DbHelperSQL.connectionString, SQLString));
			}
			catch (SqlException e)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", DbHelperSQL.connectionString, SQLString, e.Message));
				throw new Exception(e.Message);
			}
			return ds;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004520 File Offset: 0x00002720
		public static int ExecuteSql(SqlConnection connection, SqlTransaction trans, string SQLString, params SqlParameter[] cmdParms)
		{
			int result;
			using (SqlCommand cmd = new SqlCommand())
			{
				try
				{
					DbHelperSQL.PrepareCommand(cmd, connection, trans, SQLString, cmdParms);
					int num = cmd.ExecuteNonQuery();
					cmd.Parameters.Clear();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", DbHelperSQL.connectionString, SQLString, DbHelperSQL.strInfos.ToString()));
					result = num;
				}
				catch (SqlException e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
					{
						DbHelperSQL.connectionString,
						SQLString,
						DbHelperSQL.strInfos.ToString(),
						e.Message
					}));
					throw e;
				}
			}
			return result;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000045DC File Offset: 0x000027DC
		public static void ExecuteSqlTran(Hashtable SQLStringList)
		{
			StringBuilder _sqlTextAll = new StringBuilder();
			using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
			{
				conn.Open();
				using (SqlTransaction trans = conn.BeginTransaction())
				{
					SqlCommand cmd = new SqlCommand();
					try
					{
						foreach (object obj in SQLStringList)
						{
							DictionaryEntry myDE = (DictionaryEntry)obj;
							string cmdText = myDE.Key.ToString();
							_sqlTextAll.AppendLine(cmdText);
							SqlParameter[] cmdParms = (SqlParameter[])myDE.Value;
							DbHelperSQL.PrepareCommand(cmd, conn, trans, cmdText, cmdParms);
							cmd.ExecuteNonQuery();
							cmd.Parameters.Clear();
						}
						trans.Commit();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", DbHelperSQL.connectionString, _sqlTextAll, DbHelperSQL.strInfos.ToString()));
					}
					catch (Exception e)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
						{
							DbHelperSQL.connectionString,
							_sqlTextAll,
							DbHelperSQL.strInfos.ToString(),
							e.Message
						}));
						trans.Rollback();
						throw;
					}
				}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004774 File Offset: 0x00002974
		public static int ExecuteSqlTran(List<CommandInfo> cmdList)
		{
			StringBuilder _sqlTextAll = new StringBuilder();
			int result;
			using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
			{
				conn.Open();
				using (SqlTransaction trans = conn.BeginTransaction())
				{
					SqlCommand cmd = new SqlCommand();
					try
					{
						int count = 0;
						foreach (CommandInfo myDE in cmdList)
						{
							string cmdText = myDE.CommandText;
							_sqlTextAll.AppendLine(cmdText);
							SqlParameter[] cmdParms = (SqlParameter[])myDE.Parameters;
							DbHelperSQL.PrepareCommand(cmd, conn, trans, cmdText, cmdParms);
							if (myDE.EffentNextType == EffentNextType.WhenHaveContine || myDE.EffentNextType == EffentNextType.WhenNoHaveContine)
							{
								if (myDE.CommandText.ToLower().IndexOf("count(") == -1)
								{
									trans.Rollback();
									return 0;
								}
								object obj = cmd.ExecuteScalar();
								if (obj != null || obj == DBNull.Value)
								{
								}
								bool isHave = Convert.ToInt32(obj) > 0;
								if (myDE.EffentNextType == EffentNextType.WhenHaveContine && !isHave)
								{
									trans.Rollback();
									return 0;
								}
								if (myDE.EffentNextType == EffentNextType.WhenNoHaveContine && isHave)
								{
									trans.Rollback();
									return 0;
								}
							}
							else
							{
								int val = cmd.ExecuteNonQuery();
								count += val;
								if (myDE.EffentNextType == EffentNextType.ExcuteEffectRows && val == 0)
								{
									trans.Rollback();
									return 0;
								}
								cmd.Parameters.Clear();
							}
						}
						trans.Commit();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", DbHelperSQL.connectionString, _sqlTextAll, DbHelperSQL.strInfos.ToString()));
						result = count;
					}
					catch (Exception e)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
						{
							DbHelperSQL.connectionString,
							_sqlTextAll,
							DbHelperSQL.strInfos.ToString(),
							e.Message
						}));
						trans.Rollback();
						throw;
					}
				}
			}
			return result;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000049CC File Offset: 0x00002BCC
		public static void ExecuteSqlTranWithIndentity(List<CommandInfo> SQLStringList)
		{
			StringBuilder _sqlTextAll = new StringBuilder();
			using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
			{
				conn.Open();
				using (SqlTransaction trans = conn.BeginTransaction())
				{
					SqlCommand cmd = new SqlCommand();
					try
					{
						int indentity = 0;
						foreach (CommandInfo commandInfo in SQLStringList)
						{
							string cmdText = commandInfo.CommandText;
							_sqlTextAll.AppendLine(cmdText);
							SqlParameter[] cmdParms = (SqlParameter[])commandInfo.Parameters;
							foreach (SqlParameter q in cmdParms)
							{
								if (q.Direction == ParameterDirection.InputOutput)
								{
									q.Value = indentity;
								}
							}
							DbHelperSQL.PrepareCommand(cmd, conn, trans, cmdText, cmdParms);
							cmd.ExecuteNonQuery();
							foreach (SqlParameter q2 in cmdParms)
							{
								if (q2.Direction == ParameterDirection.Output)
								{
									indentity = Convert.ToInt32(q2.Value);
								}
							}
							cmd.Parameters.Clear();
						}
						trans.Commit();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", DbHelperSQL.connectionString, _sqlTextAll, DbHelperSQL.strInfos.ToString()));
					}
					catch (Exception e)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
						{
							DbHelperSQL.connectionString,
							_sqlTextAll,
							DbHelperSQL.strInfos.ToString(),
							e.Message
						}));
						trans.Rollback();
						throw;
					}
				}
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004BC4 File Offset: 0x00002DC4
		public static void ExecuteSqlTranWithIndentity(Hashtable SQLStringList)
		{
			StringBuilder _sqlTextAll = new StringBuilder();
			using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
			{
				conn.Open();
				using (SqlTransaction trans = conn.BeginTransaction())
				{
					SqlCommand cmd = new SqlCommand();
					try
					{
						int indentity = 0;
						foreach (object obj in SQLStringList)
						{
							DictionaryEntry myDE = (DictionaryEntry)obj;
							string cmdText = myDE.Key.ToString();
							_sqlTextAll.AppendLine(cmdText);
							SqlParameter[] cmdParms = (SqlParameter[])myDE.Value;
							foreach (SqlParameter q in cmdParms)
							{
								if (q.Direction == ParameterDirection.InputOutput)
								{
									q.Value = indentity;
								}
							}
							DbHelperSQL.PrepareCommand(cmd, conn, trans, cmdText, cmdParms);
							cmd.ExecuteNonQuery();
							foreach (SqlParameter q2 in cmdParms)
							{
								if (q2.Direction == ParameterDirection.Output)
								{
									indentity = Convert.ToInt32(q2.Value);
								}
							}
							cmd.Parameters.Clear();
						}
						trans.Commit();
						DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", DbHelperSQL.connectionString, _sqlTextAll, DbHelperSQL.strInfos.ToString()));
					}
					catch (Exception e)
					{
						DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
						{
							DbHelperSQL.connectionString,
							_sqlTextAll,
							DbHelperSQL.strInfos.ToString(),
							e.Message
						}));
						trans.Rollback();
						throw;
					}
				}
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004DD0 File Offset: 0x00002FD0
		public static object GetSingle(SqlConnection connection, SqlTransaction trans, string SQLString, params SqlParameter[] cmdParms)
		{
			object result;
			using (SqlCommand cmd = new SqlCommand())
			{
				try
				{
					DbHelperSQL.PrepareCommand(cmd, connection, trans, SQLString, cmdParms);
					object obj = cmd.ExecuteScalar();
					cmd.Parameters.Clear();
					DbHelperSQL.log.Info(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}", DbHelperSQL.connectionString, SQLString, DbHelperSQL.strInfos.ToString()));
					if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
					{
						result = null;
					}
					else
					{
						result = obj;
					}
				}
				catch (SqlException e)
				{
					DbHelperSQL.log.Error(string.Format("数据库：{0}\r\n--参数：\r\n{2}\r\n--SQL语句：\r\n{1}\r\n\r\n错误：\r\n{3}", new object[]
					{
						DbHelperSQL.connectionString,
						SQLString,
						DbHelperSQL.strInfos.ToString(),
						e.Message
					}));
					throw e;
				}
			}
			return result;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004EA8 File Offset: 0x000030A8
		public static bool ExecuteSqlTran(string[] SqlStr, string[] ConnStrs)
		{
			bool _result = false;
			SqlConnection con = new SqlConnection(ConnStrs[0]);
			SqlConnection con2 = new SqlConnection(ConnStrs[1]);
			con.Open();
			con2.Open();
			SqlTransaction trans = con.BeginTransaction();
			SqlTransaction trans2 = con2.BeginTransaction();
			SqlCommand Command = new SqlCommand(SqlStr[0], con, trans);
			SqlCommand Command2 = new SqlCommand(SqlStr[1], con2, trans2);
			try
			{
				Command.ExecuteNonQuery();
				Command2.ExecuteNonQuery();
				trans.Commit();
				trans2.Commit();
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStrs[0], SqlStr[0]));
				DbHelperSQL.log.Info(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}", ConnStrs[1], SqlStr[1]));
				_result = true;
			}
			catch (Exception E)
			{
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStrs[0], SqlStr[0], E.Message));
				DbHelperSQL.log.Error(string.Format("数据库：{0}\r\nSQL语句：\r\n{1}\r\n\r\n{2}", ConnStrs[1], SqlStr[1], E.Message));
				trans.Rollback();
				trans2.Rollback();
			}
			finally
			{
				con.Close();
				con2.Close();
				trans.Dispose();
				trans2.Dispose();
				Command.Dispose();
				Command2.Dispose();
			}
			return _result;
		}

		// Token: 0x0400000D RID: 13
		private static StringBuilder strInfos = new StringBuilder();

		// Token: 0x0400000E RID: 14
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x0400000F RID: 15
		public static string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
	}
}
