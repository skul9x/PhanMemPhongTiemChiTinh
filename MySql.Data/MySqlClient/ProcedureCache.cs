using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200003B RID: 59
	internal class ProcedureCache
	{
		// Token: 0x06000306 RID: 774 RVA: 0x00013C2D File Offset: 0x00012C2D
		public ProcedureCache(int size)
		{
			this.maxSize = size;
			this.hashQueue = new Queue<int>(this.maxSize);
			this.procHash = new Hashtable(this.maxSize);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00013C60 File Offset: 0x00012C60
		public DataSet GetProcedure(MySqlConnection conn, string spName)
		{
			int hashCode = spName.GetHashCode();
			DataSet dataSet = null;
			lock (this.procHash.SyncRoot)
			{
				dataSet = (DataSet)this.procHash[hashCode];
			}
			if (dataSet == null)
			{
				dataSet = this.AddNew(conn, spName);
				conn.PerfMonitor.AddHardProcedureQuery();
				if (conn.Settings.Logging)
				{
					Logger.LogInformation(string.Format(Resources.HardProcQuery, spName));
				}
			}
			else
			{
				conn.PerfMonitor.AddSoftProcedureQuery();
				if (conn.Settings.Logging)
				{
					Logger.LogInformation(string.Format(Resources.SoftProcQuery, spName));
				}
			}
			return dataSet;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00013D18 File Offset: 0x00012D18
		private DataSet AddNew(MySqlConnection connection, string spName)
		{
			DataSet procData = ProcedureCache.GetProcData(connection, spName);
			if (this.maxSize > 0)
			{
				int hashCode = spName.GetHashCode();
				lock (this.procHash.SyncRoot)
				{
					if (this.procHash.Keys.Count >= this.maxSize)
					{
						this.TrimHash();
					}
					if (!this.procHash.ContainsKey(hashCode))
					{
						this.procHash[hashCode] = procData;
						this.hashQueue.Enqueue(hashCode);
					}
				}
			}
			return procData;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00013DB8 File Offset: 0x00012DB8
		private void TrimHash()
		{
			int num = this.hashQueue.Dequeue();
			this.procHash.Remove(num);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00013DE4 File Offset: 0x00012DE4
		private static DataSet GetProcData(MySqlConnection connection, string spName)
		{
			int num = spName.IndexOf(".");
			string text = spName.Substring(0, num);
			string text2 = spName.Substring(num + 1, spName.Length - num - 1);
			string[] array = new string[4];
			array[1] = ((text.Length > 0) ? text : connection.CurrentDatabase());
			array[2] = text2;
			DataTable schema = connection.GetSchema("procedures", array);
			if (schema.Rows.Count > 1)
			{
				throw new MySqlException(Resources.ProcAndFuncSameName);
			}
			if (schema.Rows.Count == 0)
			{
				throw new MySqlException(string.Format(Resources.InvalidProcName, text2, text));
			}
			ISSchemaProvider isschemaProvider = new ISSchemaProvider(connection);
			DataTable procedureParameters = isschemaProvider.GetProcedureParameters(array, schema);
			return new DataSet
			{
				Tables = 
				{
					schema,
					procedureParameters
				}
			};
		}

		// Token: 0x04000237 RID: 567
		private Hashtable procHash;

		// Token: 0x04000238 RID: 568
		private Queue<int> hashQueue;

		// Token: 0x04000239 RID: 569
		private int maxSize;
	}
}
