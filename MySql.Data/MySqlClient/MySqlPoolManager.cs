using System;
using System.Collections;
using System.Collections.Generic;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000019 RID: 25
	internal class MySqlPoolManager
	{
		// Token: 0x0600010D RID: 269 RVA: 0x00009DAA File Offset: 0x00008DAA
		static MySqlPoolManager()
		{
			MySqlPoolManager.pools = new Hashtable();
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00009DC0 File Offset: 0x00008DC0
		public static MySqlPool GetPool(MySqlConnectionStringBuilder settings)
		{
			string connectionString = settings.GetConnectionString(true);
			MySqlPool result;
			lock (MySqlPoolManager.pools.SyncRoot)
			{
				MySqlPool mySqlPool = MySqlPoolManager.pools[connectionString] as MySqlPool;
				if (mySqlPool == null)
				{
					mySqlPool = new MySqlPool(settings);
					MySqlPoolManager.pools.Add(connectionString, mySqlPool);
				}
				else
				{
					mySqlPool.Settings = settings;
				}
				result = mySqlPool;
			}
			return result;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00009E34 File Offset: 0x00008E34
		public static void RemoveConnection(Driver driver)
		{
			MySqlPool pool = driver.Pool;
			if (pool == null)
			{
				return;
			}
			pool.RemoveConnection(driver);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00009E54 File Offset: 0x00008E54
		public static void ReleaseConnection(Driver driver)
		{
			MySqlPool pool = driver.Pool;
			if (pool == null)
			{
				return;
			}
			pool.ReleaseConnection(driver);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00009E74 File Offset: 0x00008E74
		public static void ClearPool(MySqlConnectionStringBuilder settings)
		{
			string connectionString = settings.GetConnectionString(true);
			MySqlPoolManager.ClearPoolByText(connectionString);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00009E90 File Offset: 0x00008E90
		private static void ClearPoolByText(string key)
		{
			lock (MySqlPoolManager.pools.SyncRoot)
			{
				MySqlPool mySqlPool = MySqlPoolManager.pools[key] as MySqlPool;
				MySqlPoolManager.clearingPools.Add(mySqlPool);
				mySqlPool.Clear();
				MySqlPoolManager.pools.Remove(key);
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00009EF4 File Offset: 0x00008EF4
		public static void ClearAllPools()
		{
			lock (MySqlPoolManager.pools.SyncRoot)
			{
				List<string> list = new List<string>(MySqlPoolManager.pools.Count);
				foreach (object obj in MySqlPoolManager.pools.Keys)
				{
					string item = (string)obj;
					list.Add(item);
				}
				foreach (string key in list)
				{
					MySqlPoolManager.ClearPoolByText(key);
				}
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00009FCC File Offset: 0x00008FCC
		public static void RemoveClearedPool(MySqlPool pool)
		{
			MySqlPoolManager.clearingPools.Remove(pool);
		}

		// Token: 0x040000F9 RID: 249
		private static Hashtable pools;

		// Token: 0x040000FA RID: 250
		private static List<MySqlPool> clearingPools = new List<MySqlPool>();
	}
}
