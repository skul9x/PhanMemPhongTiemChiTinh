using System;
using System.Data;
using System.Data.Common;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000035 RID: 53
	public class ParameterCache
	{
		// Token: 0x06000172 RID: 370 RVA: 0x00006204 File Offset: 0x00005204
		public void SetParameters(DbCommand command, Database database)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			if (this.AlreadyCached(command, database))
			{
				this.AddParametersFromCache(command, database);
				return;
			}
			database.DiscoverParameters(command);
			IDataParameter[] parameters = ParameterCache.CreateParameterCopy(command);
			this.cache.AddParameterSetToCache(database.ConnectionString, command, parameters);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00006261 File Offset: 0x00005261
		protected internal void Clear()
		{
			this.cache.Clear();
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00006270 File Offset: 0x00005270
		protected virtual void AddParametersFromCache(DbCommand command, Database database)
		{
			IDataParameter[] cachedParameterSet = this.cache.GetCachedParameterSet(database.ConnectionString, command);
			foreach (IDataParameter value in cachedParameterSet)
			{
				command.Parameters.Add(value);
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000062B1 File Offset: 0x000052B1
		private bool AlreadyCached(IDbCommand command, Database database)
		{
			return this.cache.IsParameterSetCached(database.ConnectionString, command);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000062C8 File Offset: 0x000052C8
		private static IDataParameter[] CreateParameterCopy(DbCommand command)
		{
			IDataParameterCollection parameters = command.Parameters;
			IDataParameter[] array = new IDataParameter[parameters.Count];
			parameters.CopyTo(array, 0);
			return CachingMechanism.CloneParameters(array);
		}

		// Token: 0x0400005A RID: 90
		private CachingMechanism cache = new CachingMechanism();
	}
}
