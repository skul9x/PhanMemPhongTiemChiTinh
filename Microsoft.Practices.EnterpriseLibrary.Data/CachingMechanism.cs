using System;
using System.Collections;
using System.Data;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000002 RID: 2
	internal class CachingMechanism
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		public static IDataParameter[] CloneParameters(IDataParameter[] originalParameters)
		{
			IDataParameter[] array = new IDataParameter[originalParameters.Length];
			int i = 0;
			int num = originalParameters.Length;
			while (i < num)
			{
				array[i] = (IDataParameter)((ICloneable)originalParameters[i]).Clone();
				i++;
			}
			return array;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000210C File Offset: 0x0000110C
		public void Clear()
		{
			this.paramCache.Clear();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000211C File Offset: 0x0000111C
		public void AddParameterSetToCache(string connectionString, IDbCommand command, IDataParameter[] parameters)
		{
			string commandText = command.CommandText;
			string key = CachingMechanism.CreateHashKey(connectionString, commandText);
			this.paramCache[key] = parameters;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002148 File Offset: 0x00001148
		public IDataParameter[] GetCachedParameterSet(string connectionString, IDbCommand command)
		{
			string commandText = command.CommandText;
			string key = CachingMechanism.CreateHashKey(connectionString, commandText);
			IDataParameter[] originalParameters = (IDataParameter[])this.paramCache[key];
			return CachingMechanism.CloneParameters(originalParameters);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000217C File Offset: 0x0000117C
		public bool IsParameterSetCached(string connectionString, IDbCommand command)
		{
			string key = CachingMechanism.CreateHashKey(connectionString, command.CommandText);
			return this.paramCache[key] != null;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021A8 File Offset: 0x000011A8
		private static string CreateHashKey(string connectionString, string storedProcedure)
		{
			return connectionString + ":" + storedProcedure;
		}

		// Token: 0x04000001 RID: 1
		private Hashtable paramCache = Hashtable.Synchronized(new Hashtable());
	}
}
