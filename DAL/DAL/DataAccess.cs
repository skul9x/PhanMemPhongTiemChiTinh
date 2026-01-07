using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Xml;
using Microsoft.VisualBasic.CompilerServices;

namespace DataAccessLayer.DAL
{
	// Token: 0x02000009 RID: 9
	public class DataAccess
	{
		// Token: 0x06000021 RID: 33 RVA: 0x000026FC File Offset: 0x00000AFC
		private DataAccess()
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002708 File Offset: 0x00000B08
		private static void AttachParameters(SqlCommand command, SqlParameter[] commandParameters)
		{
			bool flag = command == null;
			if (flag)
			{
				throw new ArgumentNullException("command");
			}
			flag = (commandParameters != null);
			if (flag)
			{
				foreach (SqlParameter sqlParameter in commandParameters)
				{
					bool flag2 = sqlParameter != null;
					if (flag2)
					{
						bool flag3 = (sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null;
						if (flag3)
						{
							sqlParameter.Value = DBNull.Value;
						}
						command.Parameters.Add(sqlParameter);
					}
				}
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000027A0 File Offset: 0x00000BA0
		private static void AssignParameterValues(SqlParameter[] commandParameters, DataRow dataRow)
		{
			bool flag = commandParameters == null || dataRow == null;
			checked
			{
				if (!flag)
				{
					int num = 0;
					foreach (SqlParameter sqlParameter in commandParameters)
					{
						flag = (sqlParameter.ParameterName == null || sqlParameter.ParameterName.Length <= 1);
						if (flag)
						{
							throw new Exception(string.Format("Please provide a valid parameter name on the parameter #{0}, the ParameterName property has the following value: '{1}'.", num, sqlParameter.ParameterName));
						}
						flag = (dataRow.Table.Columns.IndexOf(sqlParameter.ParameterName.Substring(1)) != -1);
						if (flag)
						{
							sqlParameter.Value = RuntimeHelpers.GetObjectValue(dataRow[sqlParameter.ParameterName.Substring(1)]);
						}
						num++;
					}
				}
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002874 File Offset: 0x00000C74
		private static void AssignParameterValues(SqlParameter[] commandParameters, object[] parameterValues)
		{
			bool flag = commandParameters == null || parameterValues == null;
			checked
			{
				if (!flag)
				{
					flag = (commandParameters.Length != parameterValues.Length);
					if (flag)
					{
						throw new ArgumentException("Parameter count does not match Parameter Value count.");
					}
					int i = 0;
					int num = commandParameters.Length;
					while (i < num)
					{
						flag = (parameterValues[i] is IDbDataParameter);
						if (flag)
						{
							IDbDataParameter dbDataParameter = (IDbDataParameter)parameterValues[i];
							flag = (dbDataParameter.Value == null);
							if (flag)
							{
								commandParameters[i].Value = DBNull.Value;
							}
							else
							{
								commandParameters[i].Value = RuntimeHelpers.GetObjectValue(dbDataParameter.Value);
							}
						}
						else
						{
							flag = (parameterValues[i] == null);
							if (flag)
							{
								commandParameters[i].Value = DBNull.Value;
							}
							else
							{
								commandParameters[i].Value = RuntimeHelpers.GetObjectValue(parameterValues[i]);
							}
						}
						i++;
					}
				}
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002948 File Offset: 0x00000D48
		private static void PrepareCommand(SqlCommand command, SqlConnection connection, SqlTransaction transaction, CommandType commandType, string commandText, SqlParameter[] commandParameters, ref bool mustCloseConnection)
		{
			bool flag = command == null;
			if (flag)
			{
				throw new ArgumentNullException("command");
			}
			flag = (commandText == null || commandText.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("commandText");
			}
			flag = (connection.State != ConnectionState.Open);
			if (flag)
			{
				mustCloseConnection = true;
				connection.Open();
			}
			else
			{
				mustCloseConnection = false;
			}
			command.Connection = connection;
			command.CommandText = commandText;
			flag = (transaction != null);
			bool flag2;
			if (flag)
			{
				flag2 = (transaction.Connection == null);
				if (flag2)
				{
					throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
				}
				command.Transaction = transaction;
			}
			command.CommandType = commandType;
			flag2 = (commandParameters != null);
			if (flag2)
			{
				DataAccess.AttachParameters(command, commandParameters);
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002A14 File Offset: 0x00000E14
		public static int ExecuteNonQuery(string connectionString, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteNonQuery(connectionString, commandType, commandText, null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002A30 File Offset: 0x00000E30
		public static int ExecuteNonQuery(string connectionString, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			int result;
			try
			{
				sqlConnection.Open();
				result = DataAccess.ExecuteNonQuery(sqlConnection, commandType, commandText, commandParameters);
			}
			finally
			{
				flag = (sqlConnection != null);
				if (flag)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002AA4 File Offset: 0x00000EA4
		public static int ExecuteNonQuery(string connectionString, string spName, params object[] parameterValues)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			int result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connectionString, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteNonQuery(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteNonQuery(connectionString, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002B30 File Offset: 0x00000F30
		public static int ExecuteNonQuery(SqlConnection connection, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteNonQuery(connection, commandType, commandText, null);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002B4C File Offset: 0x00000F4C
		public static int ExecuteNonQuery(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			SqlCommand sqlCommand = new SqlCommand();
			bool flag2 = false;
			DataAccess.PrepareCommand(sqlCommand, connection, null, commandType, commandText, commandParameters, ref flag2);
			int result = sqlCommand.ExecuteNonQuery();
			sqlCommand.Parameters.Clear();
			flag = flag2;
			if (flag)
			{
				connection.Close();
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002BB0 File Offset: 0x00000FB0
		public static int ExecuteNonQuery(SqlConnection connection, string spName, params object[] parameterValues)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			int result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002C30 File Offset: 0x00001030
		public static int ExecuteNonQuery(SqlTransaction transaction, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteNonQuery(transaction, commandType, commandText, null);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002C4C File Offset: 0x0000104C
		public static int ExecuteNonQuery(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			SqlCommand sqlCommand = new SqlCommand();
			bool flag2 = false;
			DataAccess.PrepareCommand(sqlCommand, transaction.Connection, transaction, commandType, commandText, commandParameters, ref flag2);
			int result = sqlCommand.ExecuteNonQuery();
			sqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002CCC File Offset: 0x000010CC
		public static int ExecuteNonQuery(SqlTransaction transaction, string spName, params object[] parameterValues)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			int result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002D74 File Offset: 0x00001174
		public static DataSet ExecuteDataset(string connectionString, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteDataset(connectionString, commandType, commandText, null);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002D90 File Offset: 0x00001190
		public static DataSet ExecuteDataset(string connectionString, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			DataSet result;
			try
			{
				sqlConnection.Open();
				result = DataAccess.ExecuteDataset(sqlConnection, commandType, commandText, commandParameters);
			}
			finally
			{
				flag = (sqlConnection != null);
				if (flag)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002E04 File Offset: 0x00001204
		public static DataSet ExecuteDataset(string connectionString, string spName, params object[] parameterValues)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			DataSet result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connectionString, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteDataset(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteDataset(connectionString, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002E90 File Offset: 0x00001290
		public static DataSet ExecuteDataset(SqlConnection connection, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteDataset(connection, commandType, commandText, null);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002EAC File Offset: 0x000012AC
		public static DataSet ExecuteDataset(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			SqlCommand sqlCommand = new SqlCommand();
			bool flag2 = false;
			DataAccess.PrepareCommand(sqlCommand, connection, null, commandType, commandText, commandParameters, ref flag2);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			DataSet result;
			try
			{
				DataSet dataSet = new DataSet();
				sqlDataAdapter.Fill(dataSet);
				sqlCommand.Parameters.Clear();
				flag = flag2;
				if (flag)
				{
					connection.Close();
				}
				result = dataSet;
			}
			finally
			{
				flag = (sqlDataAdapter != null);
				if (flag)
				{
					((IDisposable)sqlDataAdapter).Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002F4C File Offset: 0x0000134C
		public static DataSet ExecuteDataset(SqlConnection connection, string spName, params object[] parameterValues)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			DataSet result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteDataset(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteDataset(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002FCC File Offset: 0x000013CC
		public static DataSet ExecuteDataset(SqlTransaction transaction, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteDataset(transaction, commandType, commandText, null);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002FE8 File Offset: 0x000013E8
		public static DataSet ExecuteDataset(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			SqlCommand sqlCommand = new SqlCommand();
			bool flag2 = false;
			DataAccess.PrepareCommand(sqlCommand, transaction.Connection, transaction, commandType, commandText, commandParameters, ref flag2);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			DataSet result;
			try
			{
				DataSet dataSet = new DataSet();
				sqlDataAdapter.Fill(dataSet);
				sqlCommand.Parameters.Clear();
				result = dataSet;
			}
			finally
			{
				flag = (sqlDataAdapter != null);
				if (flag)
				{
					((IDisposable)sqlDataAdapter).Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000030A4 File Offset: 0x000014A4
		public static DataSet ExecuteDataset(SqlTransaction transaction, string spName, params object[] parameterValues)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			DataSet result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteDataset(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteDataset(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000314C File Offset: 0x0000154C
		private static SqlDataReader ExecuteReader(SqlConnection connection, SqlTransaction transaction, CommandType commandType, string commandText, SqlParameter[] commandParameters, DataAccess.SqlConnectionOwnership connectionOwnership)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			bool flag2 = false;
			SqlCommand sqlCommand = new SqlCommand();
			SqlDataReader result;
			try
			{
				DataAccess.PrepareCommand(sqlCommand, connection, transaction, commandType, commandText, commandParameters, ref flag2);
				flag = (connectionOwnership == DataAccess.SqlConnectionOwnership.External);
				SqlDataReader sqlDataReader;
				if (flag)
				{
					sqlDataReader = sqlCommand.ExecuteReader();
				}
				else
				{
					sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
				}
				bool flag3 = true;
				try
				{
					foreach (object obj in sqlCommand.Parameters)
					{
						SqlParameter sqlParameter = (SqlParameter)obj;
						flag = (sqlParameter.Direction != ParameterDirection.Input);
						if (flag)
						{
							flag3 = false;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					flag = (enumerator is IDisposable);
					if (flag)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				flag = flag3;
				if (flag)
				{
					sqlCommand.Parameters.Clear();
				}
				result = sqlDataReader;
			}
			catch (Exception ex)
			{
				flag = flag2;
				if (flag)
				{
					connection.Close();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000326C File Offset: 0x0000166C
		public static SqlDataReader ExecuteReader(string connectionString, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteReader(connectionString, commandType, commandText, null);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003288 File Offset: 0x00001688
		public static SqlDataReader ExecuteReader(string connectionString, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			SqlConnection sqlConnection = null;
			SqlDataReader result;
			try
			{
				sqlConnection = new SqlConnection(connectionString);
				sqlConnection.Open();
				result = DataAccess.ExecuteReader(sqlConnection, null, commandType, commandText, commandParameters, DataAccess.SqlConnectionOwnership.Internal);
			}
			catch (Exception ex)
			{
				flag = (sqlConnection != null);
				if (flag)
				{
					sqlConnection.Close();
				}
				throw;
			}
			return result;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000330C File Offset: 0x0000170C
		public static SqlDataReader ExecuteReader(string connectionString, string spName, params object[] parameterValues)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			SqlDataReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connectionString, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteReader(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteReader(connectionString, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003398 File Offset: 0x00001798
		public static SqlDataReader ExecuteReader(SqlConnection connection, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteReader(connection, commandType, commandText, null);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000033B4 File Offset: 0x000017B4
		public static SqlDataReader ExecuteReader(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			return DataAccess.ExecuteReader(connection, null, commandType, commandText, commandParameters, DataAccess.SqlConnectionOwnership.External);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000033D4 File Offset: 0x000017D4
		public static SqlDataReader ExecuteReader(SqlConnection connection, string spName, params object[] parameterValues)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			SqlDataReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteReader(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003454 File Offset: 0x00001854
		public static SqlDataReader ExecuteReader(SqlTransaction transaction, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteReader(transaction, commandType, commandText, null);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003470 File Offset: 0x00001870
		public static SqlDataReader ExecuteReader(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			return DataAccess.ExecuteReader(transaction.Connection, transaction, commandType, commandText, commandParameters, DataAccess.SqlConnectionOwnership.External);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000034CC File Offset: 0x000018CC
		public static SqlDataReader ExecuteReader(SqlTransaction transaction, string spName, params object[] parameterValues)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			SqlDataReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteReader(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003574 File Offset: 0x00001974
		public static object ExecuteScalar(string connectionString, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteScalar(connectionString, commandType, commandText, null);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003590 File Offset: 0x00001990
		public static object ExecuteScalar(string connectionString, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			object result;
			try
			{
				sqlConnection.Open();
				result = DataAccess.ExecuteScalar(sqlConnection, commandType, commandText, commandParameters);
			}
			finally
			{
				flag = (sqlConnection != null);
				if (flag)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003604 File Offset: 0x00001A04
		public static object ExecuteScalar(string connectionString, string spName, params object[] parameterValues)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			object result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connectionString, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteScalar(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteScalar(connectionString, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003690 File Offset: 0x00001A90
		public static object ExecuteScalar(SqlConnection connection, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteScalar(connection, commandType, commandText, null);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000036AC File Offset: 0x00001AAC
		public static object ExecuteScalar(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			SqlCommand sqlCommand = new SqlCommand();
			bool flag2 = false;
			DataAccess.PrepareCommand(sqlCommand, connection, null, commandType, commandText, commandParameters, ref flag2);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			sqlCommand.Parameters.Clear();
			flag = flag2;
			if (flag)
			{
				connection.Close();
			}
			return objectValue;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003714 File Offset: 0x00001B14
		public static object ExecuteScalar(SqlConnection connection, string spName, params object[] parameterValues)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			object result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteScalar(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteScalar(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003794 File Offset: 0x00001B94
		public static object ExecuteScalar(SqlTransaction transaction, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteScalar(transaction, commandType, commandText, null);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000037B0 File Offset: 0x00001BB0
		public static object ExecuteScalar(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			SqlCommand sqlCommand = new SqlCommand();
			bool flag2 = false;
			DataAccess.PrepareCommand(sqlCommand, transaction.Connection, transaction, commandType, commandText, commandParameters, ref flag2);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			sqlCommand.Parameters.Clear();
			return objectValue;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003834 File Offset: 0x00001C34
		public static object ExecuteScalar(SqlTransaction transaction, string spName, params object[] parameterValues)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			object result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteScalar(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteScalar(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000038DC File Offset: 0x00001CDC
		public static XmlReader ExecuteXmlReader(SqlConnection connection, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteXmlReader(connection, commandType, commandText, null);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000038F8 File Offset: 0x00001CF8
		public static XmlReader ExecuteXmlReader(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			bool flag2 = false;
			SqlCommand sqlCommand = new SqlCommand();
			XmlReader result;
			try
			{
				DataAccess.PrepareCommand(sqlCommand, connection, null, commandType, commandText, commandParameters, ref flag2);
				XmlReader xmlReader = sqlCommand.ExecuteXmlReader();
				sqlCommand.Parameters.Clear();
				result = xmlReader;
			}
			catch (Exception ex)
			{
				flag = flag2;
				if (flag)
				{
					connection.Close();
				}
				throw;
			}
			return result;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000397C File Offset: 0x00001D7C
		public static XmlReader ExecuteXmlReader(SqlConnection connection, string spName, params object[] parameterValues)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			XmlReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000039FC File Offset: 0x00001DFC
		public static XmlReader ExecuteXmlReader(SqlTransaction transaction, CommandType commandType, string commandText)
		{
			return DataAccess.ExecuteXmlReader(transaction, commandType, commandText, null);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003A18 File Offset: 0x00001E18
		public static XmlReader ExecuteXmlReader(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			SqlCommand sqlCommand = new SqlCommand();
			bool flag2 = false;
			DataAccess.PrepareCommand(sqlCommand, transaction.Connection, transaction, commandType, commandText, commandParameters, ref flag2);
			XmlReader result = sqlCommand.ExecuteXmlReader();
			sqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003A98 File Offset: 0x00001E98
		public static XmlReader ExecuteXmlReader(SqlTransaction transaction, string spName, params object[] parameterValues)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			XmlReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				result = DataAccess.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003B40 File Offset: 0x00001F40
		public static void FillDataset(string connectionString, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (dataSet == null);
			if (flag)
			{
				throw new ArgumentNullException("dataSet");
			}
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			try
			{
				sqlConnection.Open();
				DataAccess.FillDataset(sqlConnection, commandType, commandText, dataSet, tableNames);
			}
			finally
			{
				flag = (sqlConnection != null);
				if (flag)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003BC8 File Offset: 0x00001FC8
		public static void FillDataset(string connectionString, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames, params SqlParameter[] commandParameters)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (dataSet == null);
			if (flag)
			{
				throw new ArgumentNullException("dataSet");
			}
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			try
			{
				sqlConnection.Open();
				DataAccess.FillDataset(sqlConnection, commandType, commandText, dataSet, tableNames, commandParameters);
			}
			finally
			{
				flag = (sqlConnection != null);
				if (flag)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003C50 File Offset: 0x00002050
		public static void FillDataset(string connectionString, string spName, DataSet dataSet, string[] tableNames, params object[] parameterValues)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (dataSet == null);
			if (flag)
			{
				throw new ArgumentNullException("dataSet");
			}
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			try
			{
				sqlConnection.Open();
				DataAccess.FillDataset(sqlConnection, spName, dataSet, tableNames, parameterValues);
			}
			finally
			{
				flag = (sqlConnection != null);
				if (flag)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003CD8 File Offset: 0x000020D8
		public static void FillDataset(SqlConnection connection, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames)
		{
			DataAccess.FillDataset(connection, commandType, commandText, dataSet, tableNames, null);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003CEC File Offset: 0x000020EC
		public static void FillDataset(SqlConnection connection, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames, params SqlParameter[] commandParameters)
		{
			DataAccess.FillDataset(connection, null, commandType, commandText, dataSet, tableNames, commandParameters);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003D00 File Offset: 0x00002100
		public static void FillDataset(SqlConnection connection, string spName, DataSet dataSet, string[] tableNames, params object[] parameterValues)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (dataSet == null);
			if (flag)
			{
				throw new ArgumentNullException("dataSet");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				DataAccess.FillDataset(connection, CommandType.StoredProcedure, spName, dataSet, tableNames, spParameterSet);
			}
			else
			{
				DataAccess.FillDataset(connection, CommandType.StoredProcedure, spName, dataSet, tableNames);
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003D98 File Offset: 0x00002198
		public static void FillDataset(SqlTransaction transaction, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames)
		{
			DataAccess.FillDataset(transaction, commandType, commandText, dataSet, tableNames, null);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003DAC File Offset: 0x000021AC
		public static void FillDataset(SqlTransaction transaction, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames, params SqlParameter[] commandParameters)
		{
			DataAccess.FillDataset(transaction.Connection, transaction, commandType, commandText, dataSet, tableNames, commandParameters);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003DC4 File Offset: 0x000021C4
		public static void FillDataset(SqlTransaction transaction, string spName, DataSet dataSet, string[] tableNames, params object[] parameterValues)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (dataSet == null);
			if (flag)
			{
				throw new ArgumentNullException("dataSet");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (parameterValues != null && parameterValues.Length > 0);
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, parameterValues);
				DataAccess.FillDataset(transaction, CommandType.StoredProcedure, spName, dataSet, tableNames, spParameterSet);
			}
			else
			{
				DataAccess.FillDataset(transaction, CommandType.StoredProcedure, spName, dataSet, tableNames);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003E84 File Offset: 0x00002284
		private static void FillDataset(SqlConnection connection, SqlTransaction transaction, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames, params SqlParameter[] commandParameters)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (dataSet == null);
			if (flag)
			{
				throw new ArgumentNullException("dataSet");
			}
			SqlCommand sqlCommand = new SqlCommand();
			bool flag2 = false;
			DataAccess.PrepareCommand(sqlCommand, connection, transaction, commandType, commandText, commandParameters, ref flag2);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			checked
			{
				try
				{
					flag = (tableNames != null && tableNames.Length > 0);
					if (flag)
					{
						string text = "Table";
						int num = 0;
						int num2 = tableNames.Length - 1;
						int num3 = num;
						for (;;)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								goto IL_E9;
							}
							flag = (tableNames[num3] == null || tableNames[num3].Length == 0);
							if (flag)
							{
								break;
							}
							sqlDataAdapter.TableMappings.Add(text, tableNames[num3]);
							text += (Conversions.ToString(num3) + Conversions.ToString(1)).ToString();
							num3++;
						}
						throw new ArgumentException("The tableNames parameter must contain a list of tables, a value was provided as null or empty string.", "tableNames");
					}
					IL_E9:
					sqlDataAdapter.Fill(dataSet);
					sqlCommand.Parameters.Clear();
				}
				finally
				{
					flag = (sqlDataAdapter != null);
					if (flag)
					{
						((IDisposable)sqlDataAdapter).Dispose();
					}
				}
				flag = flag2;
				if (flag)
				{
					connection.Close();
				}
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003FCC File Offset: 0x000023CC
		public static void UpdateDataset(SqlCommand insertCommand, SqlCommand deleteCommand, SqlCommand updateCommand, DataSet dataSet, string tableName)
		{
			bool flag = insertCommand == null;
			if (flag)
			{
				throw new ArgumentNullException("insertCommand");
			}
			flag = (deleteCommand == null);
			if (flag)
			{
				throw new ArgumentNullException("deleteCommand");
			}
			flag = (updateCommand == null);
			if (flag)
			{
				throw new ArgumentNullException("updateCommand");
			}
			flag = (tableName == null || tableName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("tableName");
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			try
			{
				sqlDataAdapter.UpdateCommand = updateCommand;
				sqlDataAdapter.InsertCommand = insertCommand;
				sqlDataAdapter.DeleteCommand = deleteCommand;
				sqlDataAdapter.Update(dataSet, tableName);
				dataSet.AcceptChanges();
			}
			finally
			{
				flag = (sqlDataAdapter != null);
				if (flag)
				{
					((IDisposable)sqlDataAdapter).Dispose();
				}
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004094 File Offset: 0x00002494
		public static SqlCommand CreateCommand(SqlConnection connection, string spName, params string[] sourceColumns)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			SqlCommand sqlCommand = new SqlCommand(spName, connection);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			flag = (sourceColumns != null && sourceColumns.Length > 0);
			checked
			{
				if (flag)
				{
					SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
					int num = 0;
					int num2 = sourceColumns.Length - 1;
					int num3 = num;
					for (;;)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						spParameterSet[num3].SourceColumn = sourceColumns[num3];
						num3++;
					}
					DataAccess.AttachParameters(sqlCommand, spParameterSet);
				}
				return sqlCommand;
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004138 File Offset: 0x00002538
		public static int ExecuteNonQueryTypedParams(string connectionString, string spName, DataRow dataRow)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			int result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connectionString, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteNonQuery(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteNonQuery(connectionString, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000041C8 File Offset: 0x000025C8
		public static int ExecuteNonQueryTypedParams(SqlConnection connection, string spName, DataRow dataRow)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			int result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000424C File Offset: 0x0000264C
		public static int ExecuteNonQueryTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			int result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000042FC File Offset: 0x000026FC
		public static DataSet ExecuteDatasetTypedParams(string connectionString, string spName, DataRow dataRow)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			DataSet result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connectionString, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteDataset(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteDataset(connectionString, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000438C File Offset: 0x0000278C
		public static DataSet ExecuteDatasetTypedParams(SqlConnection connection, string spName, DataRow dataRow)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			DataSet result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteDataset(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteDataset(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004410 File Offset: 0x00002810
		public static DataSet ExecuteDatasetTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			DataSet result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteDataset(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteDataset(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000044C0 File Offset: 0x000028C0
		public static SqlDataReader ExecuteReaderTypedParams(string connectionString, string spName, DataRow dataRow)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			SqlDataReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connectionString, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteReader(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteReader(connectionString, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004550 File Offset: 0x00002950
		public static SqlDataReader ExecuteReaderTypedParams(SqlConnection connection, string spName, DataRow dataRow)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			SqlDataReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteReader(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000045D4 File Offset: 0x000029D4
		public static SqlDataReader ExecuteReaderTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			SqlDataReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteReader(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004684 File Offset: 0x00002A84
		public static object ExecuteScalarTypedParams(string connectionString, string spName, DataRow dataRow)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			object result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connectionString, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteScalar(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteScalar(connectionString, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004714 File Offset: 0x00002B14
		public static object ExecuteScalarTypedParams(SqlConnection connection, string spName, DataRow dataRow)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			object result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteScalar(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteScalar(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004798 File Offset: 0x00002B98
		public static object ExecuteScalarTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			object result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteScalar(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteScalar(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004848 File Offset: 0x00002C48
		public static XmlReader ExecuteXmlReaderTypedParams(SqlConnection connection, string spName, DataRow dataRow)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			XmlReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000048CC File Offset: 0x00002CCC
		public static XmlReader ExecuteXmlReaderTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
		{
			bool flag = transaction == null;
			if (flag)
			{
				throw new ArgumentNullException("transaction");
			}
			flag = (transaction != null && transaction.Connection == null);
			if (flag)
			{
				throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
			}
			flag = (spName == null || spName.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("spName");
			}
			flag = (dataRow != null && dataRow.ItemArray.Length > 0);
			XmlReader result;
			if (flag)
			{
				SqlParameter[] spParameterSet = DataAccessParameterCache.GetSpParameterSet(transaction.Connection, spName);
				DataAccess.AssignParameterValues(spParameterSet, dataRow);
				result = DataAccess.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
			}
			else
			{
				result = DataAccess.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName);
			}
			return result;
		}

		// Token: 0x0200000B RID: 11
		private enum SqlConnectionOwnership
		{
			// Token: 0x04000009 RID: 9
			Internal,
			// Token: 0x0400000A RID: 10
			External
		}
	}
}
