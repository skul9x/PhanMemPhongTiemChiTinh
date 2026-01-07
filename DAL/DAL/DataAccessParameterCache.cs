using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace DataAccessLayer.DAL
{
	// Token: 0x0200000A RID: 10
	public sealed class DataAccessParameterCache
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00004990 File Offset: 0x00002D90
		private DataAccessParameterCache()
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000499C File Offset: 0x00002D9C
		private static SqlParameter[] DiscoverSpParameterSet(SqlConnection connection, string spName, bool includeReturnValueParameter)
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
			connection.Open();
			SqlCommandBuilder.DeriveParameters(sqlCommand);
			connection.Close();
			flag = !includeReturnValueParameter;
			if (flag)
			{
				sqlCommand.Parameters.RemoveAt(0);
			}
			SqlParameter[] array = new SqlParameter[checked(sqlCommand.Parameters.Count - 1 + 1)];
			sqlCommand.Parameters.CopyTo(array, 0);
			foreach (SqlParameter sqlParameter in array)
			{
				sqlParameter.Value = DBNull.Value;
			}
			return array;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004A78 File Offset: 0x00002E78
		private static SqlParameter[] CloneParameters(SqlParameter[] originalParameters)
		{
			checked
			{
				SqlParameter[] array = new SqlParameter[originalParameters.Length - 1 + 1];
				int i = 0;
				int num = originalParameters.Length;
				while (i < num)
				{
					array[i] = (SqlParameter)((ICloneable)originalParameters[i]).Clone();
					i++;
				}
				return array;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004AC0 File Offset: 0x00002EC0
		public static void CacheParameterSet(string connectionString, string commandText, params SqlParameter[] commandParameters)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (commandText == null || commandText.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("commandText");
			}
			string key = connectionString + ":" + commandText;
			DataAccessParameterCache.paramCache[key] = commandParameters;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004B2C File Offset: 0x00002F2C
		public static SqlParameter[] GetCachedParameterSet(string connectionString, string commandText)
		{
			bool flag = connectionString == null || connectionString.Length == 0;
			if (flag)
			{
				throw new ArgumentNullException("connectionString");
			}
			flag = (commandText == null || commandText.Length == 0);
			if (flag)
			{
				throw new ArgumentNullException("commandText");
			}
			string key = connectionString + ":" + commandText;
			SqlParameter[] array = DataAccessParameterCache.paramCache[key] as SqlParameter[];
			flag = (array == null);
			SqlParameter[] result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = DataAccessParameterCache.CloneParameters(array);
			}
			return result;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004BB4 File Offset: 0x00002FB4
		public static SqlParameter[] GetSpParameterSet(string connectionString, string spName)
		{
			return DataAccessParameterCache.GetSpParameterSet(connectionString, spName, false);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004BD0 File Offset: 0x00002FD0
		public static SqlParameter[] GetSpParameterSet(string connectionString, string spName, bool includeReturnValueParameter)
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
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			SqlParameter[] spParameterSetInternal;
			try
			{
				spParameterSetInternal = DataAccessParameterCache.GetSpParameterSetInternal(sqlConnection, spName, includeReturnValueParameter);
			}
			finally
			{
				flag = (sqlConnection != null);
				if (flag)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
			return spParameterSetInternal;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004C5C File Offset: 0x0000305C
		internal static SqlParameter[] GetSpParameterSet(SqlConnection connection, string spName)
		{
			return DataAccessParameterCache.GetSpParameterSet(connection, spName, false);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004C78 File Offset: 0x00003078
		internal static SqlParameter[] GetSpParameterSet(SqlConnection connection, string spName, bool includeReturnValueParameter)
		{
			bool flag = connection == null;
			if (flag)
			{
				throw new ArgumentNullException("connection");
			}
			SqlConnection sqlConnection = (SqlConnection)((ICloneable)connection).Clone();
			SqlParameter[] spParameterSetInternal;
			try
			{
				spParameterSetInternal = DataAccessParameterCache.GetSpParameterSetInternal(sqlConnection, spName, includeReturnValueParameter);
			}
			finally
			{
				flag = (sqlConnection != null);
				if (flag)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
			return spParameterSetInternal;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004CDC File Offset: 0x000030DC
		private static SqlParameter[] GetSpParameterSetInternal(SqlConnection connection, string spName, bool includeReturnValueParameter)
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
			string key = Conversions.ToString(Operators.ConcatenateObject(connection.ConnectionString + ":" + spName, Interaction.IIf(includeReturnValueParameter, ":include ReturnValue Parameter", "")));
			SqlParameter[] array = DataAccessParameterCache.paramCache[key] as SqlParameter[];
			flag = (array == null);
			if (flag)
			{
				SqlParameter[] array2 = DataAccessParameterCache.DiscoverSpParameterSet(connection, spName, includeReturnValueParameter);
				DataAccessParameterCache.paramCache[key] = array2;
				array = array2;
			}
			return DataAccessParameterCache.CloneParameters(array);
		}

		// Token: 0x04000007 RID: 7
		private static Hashtable paramCache = Hashtable.Synchronized(new Hashtable());
	}
}
