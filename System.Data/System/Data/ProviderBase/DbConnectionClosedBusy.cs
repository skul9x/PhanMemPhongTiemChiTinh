using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002BA RID: 698
	internal sealed class DbConnectionClosedBusy : DbConnectionBusy
	{
		// Token: 0x06002A3B RID: 10811 RVA: 0x00116B48 File Offset: 0x00115F48
		private DbConnectionClosedBusy() : base(ConnectionState.Closed)
		{
		}

		// Token: 0x04001B0E RID: 6926
		internal static readonly DbConnectionInternal SingletonInstance = new DbConnectionClosedBusy();
	}
}
