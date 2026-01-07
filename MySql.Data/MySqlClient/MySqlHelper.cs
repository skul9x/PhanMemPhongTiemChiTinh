using System;
using System.Data;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000020 RID: 32
	public sealed class MySqlHelper
	{
		// Token: 0x06000168 RID: 360 RVA: 0x0000B105 File Offset: 0x0000A105
		private MySqlHelper()
		{
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000B110 File Offset: 0x0000A110
		public static int ExecuteNonQuery(MySqlConnection connection, string commandText, params MySqlParameter[] commandParameters)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.Connection = connection;
			mySqlCommand.CommandText = commandText;
			mySqlCommand.CommandType = CommandType.Text;
			if (commandParameters != null)
			{
				foreach (MySqlParameter value in commandParameters)
				{
					mySqlCommand.Parameters.Add(value);
				}
			}
			int result = mySqlCommand.ExecuteNonQuery();
			mySqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000B174 File Offset: 0x0000A174
		public static int ExecuteNonQuery(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			int result;
			using (MySqlConnection mySqlConnection = new MySqlConnection(connectionString))
			{
				mySqlConnection.Open();
				result = MySqlHelper.ExecuteNonQuery(mySqlConnection, commandText, parms);
			}
			return result;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000B1B4 File Offset: 0x0000A1B4
		public static DataRow ExecuteDataRow(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			DataSet dataSet = MySqlHelper.ExecuteDataset(connectionString, commandText, parms);
			if (dataSet == null)
			{
				return null;
			}
			if (dataSet.Tables.Count == 0)
			{
				return null;
			}
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				return null;
			}
			return dataSet.Tables[0].Rows[0];
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000B20F File Offset: 0x0000A20F
		public static DataSet ExecuteDataset(string connectionString, string commandText)
		{
			return MySqlHelper.ExecuteDataset(connectionString, commandText, null);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000B21C File Offset: 0x0000A21C
		public static DataSet ExecuteDataset(string connectionString, string commandText, params MySqlParameter[] commandParameters)
		{
			DataSet result;
			using (MySqlConnection mySqlConnection = new MySqlConnection(connectionString))
			{
				mySqlConnection.Open();
				result = MySqlHelper.ExecuteDataset(mySqlConnection, commandText, commandParameters);
			}
			return result;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000B25C File Offset: 0x0000A25C
		public static DataSet ExecuteDataset(MySqlConnection connection, string commandText)
		{
			return MySqlHelper.ExecuteDataset(connection, commandText, null);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000B268 File Offset: 0x0000A268
		public static DataSet ExecuteDataset(MySqlConnection connection, string commandText, params MySqlParameter[] commandParameters)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.Connection = connection;
			mySqlCommand.CommandText = commandText;
			mySqlCommand.CommandType = CommandType.Text;
			if (commandParameters != null)
			{
				foreach (MySqlParameter value in commandParameters)
				{
					mySqlCommand.Parameters.Add(value);
				}
			}
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
			DataSet dataSet = new DataSet();
			mySqlDataAdapter.Fill(dataSet);
			mySqlCommand.Parameters.Clear();
			return dataSet;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000B2E0 File Offset: 0x0000A2E0
		public static void UpdateDataSet(string connectionString, string commandText, DataSet ds, string tablename)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
			mySqlConnection.Open();
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(commandText, mySqlConnection);
			MySqlCommandBuilder mySqlCommandBuilder = new MySqlCommandBuilder(mySqlDataAdapter);
			mySqlCommandBuilder.ToString();
			mySqlDataAdapter.Update(ds, tablename);
			mySqlConnection.Close();
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000B320 File Offset: 0x0000A320
		private static MySqlDataReader ExecuteReader(MySqlConnection connection, MySqlTransaction transaction, string commandText, MySqlParameter[] commandParameters, bool ExternalConn)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.Connection = connection;
			mySqlCommand.Transaction = transaction;
			mySqlCommand.CommandText = commandText;
			mySqlCommand.CommandType = CommandType.Text;
			if (commandParameters != null)
			{
				foreach (MySqlParameter value in commandParameters)
				{
					mySqlCommand.Parameters.Add(value);
				}
			}
			MySqlDataReader result;
			if (ExternalConn)
			{
				result = mySqlCommand.ExecuteReader();
			}
			else
			{
				result = mySqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
			}
			mySqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000B39A File Offset: 0x0000A39A
		public static MySqlDataReader ExecuteReader(string connectionString, string commandText)
		{
			return MySqlHelper.ExecuteReader(connectionString, commandText, null);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000B3A4 File Offset: 0x0000A3A4
		public static MySqlDataReader ExecuteReader(string connectionString, string commandText, params MySqlParameter[] commandParameters)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
			mySqlConnection.Open();
			MySqlDataReader result;
			try
			{
				result = MySqlHelper.ExecuteReader(mySqlConnection, null, commandText, commandParameters, false);
			}
			catch
			{
				mySqlConnection.Close();
				throw;
			}
			return result;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000B3E8 File Offset: 0x0000A3E8
		public static object ExecuteScalar(string connectionString, string commandText)
		{
			return MySqlHelper.ExecuteScalar(connectionString, commandText, null);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000B3F4 File Offset: 0x0000A3F4
		public static object ExecuteScalar(string connectionString, string commandText, params MySqlParameter[] commandParameters)
		{
			object result;
			using (MySqlConnection mySqlConnection = new MySqlConnection(connectionString))
			{
				mySqlConnection.Open();
				result = MySqlHelper.ExecuteScalar(mySqlConnection, commandText, commandParameters);
			}
			return result;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000B434 File Offset: 0x0000A434
		public static object ExecuteScalar(MySqlConnection connection, string commandText)
		{
			return MySqlHelper.ExecuteScalar(connection, commandText, null);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000B440 File Offset: 0x0000A440
		public static object ExecuteScalar(MySqlConnection connection, string commandText, params MySqlParameter[] commandParameters)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.Connection = connection;
			mySqlCommand.CommandText = commandText;
			mySqlCommand.CommandType = CommandType.Text;
			if (commandParameters != null)
			{
				foreach (MySqlParameter value in commandParameters)
				{
					mySqlCommand.Parameters.Add(value);
				}
			}
			object result = mySqlCommand.ExecuteScalar();
			mySqlCommand.Parameters.Clear();
			return result;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000B4A4 File Offset: 0x0000A4A4
		public static string EscapeString(string value)
		{
			value = value.Replace("\\", "\\\\");
			value = value.Replace("'", "\\'");
			value = value.Replace("\"", "\\\"");
			value = value.Replace("`", "\\`");
			value = value.Replace("´", "\\´");
			value = value.Replace("’", "\\’");
			value = value.Replace("‘", "\\‘");
			return value;
		}
	}
}
