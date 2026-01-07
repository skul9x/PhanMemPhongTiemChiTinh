using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002BB RID: 699
	internal sealed class DbConnectionOpenBusy : DbConnectionBusy
	{
		// Token: 0x06002A3D RID: 10813 RVA: 0x00116B74 File Offset: 0x00115F74
		private DbConnectionOpenBusy() : base(ConnectionState.Open)
		{
		}

		// Token: 0x04001B0F RID: 6927
		internal static readonly DbConnectionInternal SingletonInstance = new DbConnectionOpenBusy();
	}
}
