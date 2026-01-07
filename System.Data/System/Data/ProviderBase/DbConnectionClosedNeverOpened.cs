using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002BD RID: 701
	internal sealed class DbConnectionClosedNeverOpened : DbConnectionClosed
	{
		// Token: 0x06002A44 RID: 10820 RVA: 0x00116C50 File Offset: 0x00116050
		private DbConnectionClosedNeverOpened() : base(ConnectionState.Closed, false, true)
		{
		}

		// Token: 0x04001B11 RID: 6929
		internal static readonly DbConnectionInternal SingletonInstance = new DbConnectionClosedNeverOpened();
	}
}
