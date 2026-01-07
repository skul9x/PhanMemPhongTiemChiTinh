using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C5 RID: 709
	internal sealed class DbConnectionPoolCountersNoCounters : DbConnectionPoolCounters
	{
		// Token: 0x06002AF1 RID: 10993 RVA: 0x0011A468 File Offset: 0x00119868
		private DbConnectionPoolCountersNoCounters()
		{
		}

		// Token: 0x04001B6D RID: 7021
		public static readonly DbConnectionPoolCountersNoCounters SingletonInstance = new DbConnectionPoolCountersNoCounters();
	}
}
