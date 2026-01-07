using System;
using System.Data.Common;
using System.Threading.Tasks;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B9 RID: 697
	internal abstract class DbConnectionBusy : DbConnectionClosed
	{
		// Token: 0x06002A39 RID: 10809 RVA: 0x00116B18 File Offset: 0x00115F18
		protected DbConnectionBusy(ConnectionState state) : base(state, true, false)
		{
		}

		// Token: 0x06002A3A RID: 10810 RVA: 0x00116B30 File Offset: 0x00115F30
		internal override bool TryOpenConnection(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource<DbConnectionInternal> retry, DbConnectionOptions userOptions)
		{
			throw ADP.ConnectionAlreadyOpen(base.State);
		}
	}
}
