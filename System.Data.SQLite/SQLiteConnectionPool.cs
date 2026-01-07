using System;
using System.Collections.Generic;

namespace System.Data.SQLite
{
	// Token: 0x02000002 RID: 2
	internal static class SQLiteConnectionPool
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000A60CC File Offset: 0x000A14CC
		internal static SQLiteConnectionHandle Remove(string fileName, int maxPoolSize, out int version)
		{
			SQLiteConnectionHandle result;
			lock (SQLiteConnectionPool._connections)
			{
				version = SQLiteConnectionPool._poolVersion;
				SQLiteConnectionPool.Pool pool;
				if (!SQLiteConnectionPool._connections.TryGetValue(fileName, out pool))
				{
					pool = new SQLiteConnectionPool.Pool(SQLiteConnectionPool._poolVersion, maxPoolSize);
					SQLiteConnectionPool._connections.Add(fileName, pool);
					result = null;
				}
				else
				{
					version = pool.PoolVersion;
					pool.MaxPoolSize = maxPoolSize;
					SQLiteConnectionPool.ResizePool(pool, false);
					while (pool.Queue.Count > 0)
					{
						WeakReference weakReference = pool.Queue.Dequeue();
						SQLiteConnectionHandle sqliteConnectionHandle = weakReference.Target as SQLiteConnectionHandle;
						if (sqliteConnectionHandle != null)
						{
							return sqliteConnectionHandle;
						}
					}
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000A617C File Offset: 0x000A157C
		internal static void ClearAllPools()
		{
			lock (SQLiteConnectionPool._connections)
			{
				foreach (KeyValuePair<string, SQLiteConnectionPool.Pool> keyValuePair in SQLiteConnectionPool._connections)
				{
					while (keyValuePair.Value.Queue.Count > 0)
					{
						WeakReference weakReference = keyValuePair.Value.Queue.Dequeue();
						SQLiteConnectionHandle sqliteConnectionHandle = weakReference.Target as SQLiteConnectionHandle;
						if (sqliteConnectionHandle != null)
						{
							sqliteConnectionHandle.Dispose();
						}
					}
					if (SQLiteConnectionPool._poolVersion <= keyValuePair.Value.PoolVersion)
					{
						SQLiteConnectionPool._poolVersion = keyValuePair.Value.PoolVersion + 1;
					}
				}
				SQLiteConnectionPool._connections.Clear();
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000A6254 File Offset: 0x000A1654
		internal static void ClearPool(string fileName)
		{
			lock (SQLiteConnectionPool._connections)
			{
				SQLiteConnectionPool.Pool pool;
				if (SQLiteConnectionPool._connections.TryGetValue(fileName, out pool))
				{
					pool.PoolVersion++;
					while (pool.Queue.Count > 0)
					{
						WeakReference weakReference = pool.Queue.Dequeue();
						SQLiteConnectionHandle sqliteConnectionHandle = weakReference.Target as SQLiteConnectionHandle;
						if (sqliteConnectionHandle != null)
						{
							sqliteConnectionHandle.Dispose();
						}
					}
				}
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000A62D4 File Offset: 0x000A16D4
		internal static void Add(string fileName, SQLiteConnectionHandle hdl, int version)
		{
			lock (SQLiteConnectionPool._connections)
			{
				SQLiteConnectionPool.Pool pool;
				if (SQLiteConnectionPool._connections.TryGetValue(fileName, out pool) && version == pool.PoolVersion)
				{
					SQLiteConnectionPool.ResizePool(pool, true);
					pool.Queue.Enqueue(new WeakReference(hdl, false));
					GC.KeepAlive(hdl);
				}
				else
				{
					hdl.Close();
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000A6348 File Offset: 0x000A1748
		private static void ResizePool(SQLiteConnectionPool.Pool queue, bool forAdding)
		{
			int num = queue.MaxPoolSize;
			if (forAdding && num > 0)
			{
				num--;
			}
			while (queue.Queue.Count > num)
			{
				WeakReference weakReference = queue.Queue.Dequeue();
				SQLiteConnectionHandle sqliteConnectionHandle = weakReference.Target as SQLiteConnectionHandle;
				if (sqliteConnectionHandle != null)
				{
					sqliteConnectionHandle.Dispose();
				}
			}
		}

		// Token: 0x04000001 RID: 1
		private static SortedList<string, SQLiteConnectionPool.Pool> _connections = new SortedList<string, SQLiteConnectionPool.Pool>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000002 RID: 2
		private static int _poolVersion = 1;

		// Token: 0x02000003 RID: 3
		internal class Pool
		{
			// Token: 0x06000007 RID: 7 RVA: 0x000A63AF File Offset: 0x000A17AF
			internal Pool(int version, int maxSize)
			{
				this.PoolVersion = version;
				this.MaxPoolSize = maxSize;
			}

			// Token: 0x04000003 RID: 3
			internal readonly Queue<WeakReference> Queue = new Queue<WeakReference>();

			// Token: 0x04000004 RID: 4
			internal int PoolVersion;

			// Token: 0x04000005 RID: 5
			internal int MaxPoolSize;
		}
	}
}
