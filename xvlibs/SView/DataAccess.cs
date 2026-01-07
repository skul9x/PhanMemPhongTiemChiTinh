using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using AppType;
using CmLibs;

namespace SView
{
	// Token: 0x0200003A RID: 58
	public class DataAccess
	{
		// Token: 0x0600013F RID: 319 RVA: 0x0000A958 File Offset: 0x00008B58
		public static int ExecuteNonQuery(AppEnum.DataBaseType dbType, CommandType cmdType, string sql)
		{
			int result;
			if (dbType == AppEnum.DataBaseType.SQLSERVER)
			{
				result = DataAccess.ExecuteNonQuery(globalVariables.SqlConn, cmdType, sql);
			}
			else if (dbType == AppEnum.DataBaseType.OLEDB)
			{
				result = DataAccess.ExecuteNonQuery(globalVariables.OleDbConnection, cmdType, sql);
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000A9A0 File Offset: 0x00008BA0
		public static DataSet ExecuteDataset(AppEnum.DataBaseType dbType, CommandType cmdType, string sql, string _tableName)
		{
			DataSet result;
			if (dbType == AppEnum.DataBaseType.SQLSERVER)
			{
				result = DataAccess.ExecuteDataset(globalVariables.SqlConn, cmdType, sql, _tableName);
			}
			else if (dbType == AppEnum.DataBaseType.OLEDB)
			{
				result = DataAccess.ExecuteDataset(globalVariables.OleDbConnection, cmdType, sql, _tableName);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000A9EC File Offset: 0x00008BEC
		public static DataSet ExecuteDataset(AppEnum.DataBaseType dbType, CommandType cmdType, string sql)
		{
			DataSet result;
			if (dbType == AppEnum.DataBaseType.SQLSERVER)
			{
				result = DataAccess.ExecuteDataset(globalVariables.SqlConn, cmdType, sql);
			}
			else if (dbType == AppEnum.DataBaseType.OLEDB)
			{
				result = DataAccess.ExecuteDataset(globalVariables.OleDbConnection, cmdType, sql);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000AA34 File Offset: 0x00008C34
		public static int ExecuteNonQuery(OleDbConnection oleconn, CommandType cmdType, string sql)
		{
			int result;
			try
			{
				using (OleDbCommand oleDbCommand = new OleDbCommand(sql, oleconn))
				{
					oleDbCommand.CommandType = cmdType;
					result = oleDbCommand.ExecuteNonQuery();
				}
			}
			catch
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000AA94 File Offset: 0x00008C94
		public static DataSet ExecuteDataset(OleDbConnection oleconn, CommandType cmdType, string sql, string _tableName)
		{
			DataSet result;
			try
			{
				DataSet dataSet = new DataSet();
				using (OleDbCommand oleDbCommand = new OleDbCommand(sql, oleconn))
				{
					oleDbCommand.CommandType = cmdType;
					using (OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oleDbCommand))
					{
						oleDbDataAdapter.Fill(dataSet, _tableName);
					}
				}
				result = dataSet;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000AB2C File Offset: 0x00008D2C
		public static DataSet ExecuteDataset(OleDbConnection oleconn, CommandType cmdType, string sql)
		{
			DataSet result;
			try
			{
				DataSet dataSet = new DataSet();
				using (OleDbCommand oleDbCommand = new OleDbCommand(sql, oleconn))
				{
					oleDbCommand.CommandType = cmdType;
					using (OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oleDbCommand))
					{
						oleDbDataAdapter.Fill(dataSet);
					}
				}
				result = dataSet;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000ABC4 File Offset: 0x00008DC4
		public static int ExecuteNonQuery(SqlConnection sqlcnn, CommandType cmdType, string sql)
		{
			int result;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(sql, sqlcnn))
				{
					sqlCommand.CommandType = cmdType;
					result = sqlCommand.ExecuteNonQuery();
				}
			}
			catch
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000AC24 File Offset: 0x00008E24
		public static DataSet ExecuteDataset(SqlConnection sqlcnn, CommandType cmdType, string sql, string _tableName)
		{
			DataSet result;
			try
			{
				DataSet dataSet = new DataSet();
				using (SqlCommand sqlCommand = new SqlCommand(sql, sqlcnn))
				{
					sqlCommand.CommandType = cmdType;
					using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
					{
						sqlDataAdapter.Fill(dataSet, _tableName);
					}
				}
				result = dataSet;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000ACBC File Offset: 0x00008EBC
		public static DataSet ExecuteDataset(SqlConnection sqlcnn, CommandType cmdType, string sql)
		{
			DataSet result;
			try
			{
				DataSet dataSet = new DataSet();
				using (SqlCommand sqlCommand = new SqlCommand(sql, sqlcnn))
				{
					sqlCommand.CommandType = cmdType;
					using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
					{
						sqlDataAdapter.Fill(dataSet);
					}
				}
				result = dataSet;
			}
			catch
			{
				result = null;
			}
			return result;
		}
	}
}
