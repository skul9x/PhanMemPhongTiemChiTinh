using System;
using System.Data.Common;
using System.Threading.Tasks;
using System.Transactions;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B8 RID: 696
	internal abstract class DbConnectionClosed : DbConnectionInternal
	{
		// Token: 0x06002A2E RID: 10798 RVA: 0x00116A38 File Offset: 0x00115E38
		protected DbConnectionClosed(ConnectionState state, bool hidePassword, bool allowSetConnectionString) : base(state, hidePassword, allowSetConnectionString)
		{
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06002A2F RID: 10799 RVA: 0x00116A50 File Offset: 0x00115E50
		public override string ServerVersion
		{
			get
			{
				throw ADP.ClosedConnectionError();
			}
		}

		// Token: 0x06002A30 RID: 10800 RVA: 0x00116A64 File Offset: 0x00115E64
		protected override void Activate(Transaction transaction)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x00116A78 File Offset: 0x00115E78
		public override DbTransaction BeginTransaction(IsolationLevel il)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x00116A8C File Offset: 0x00115E8C
		public override void ChangeDatabase(string database)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x00116AA0 File Offset: 0x00115EA0
		internal override void CloseConnection(DbConnection owningObject, DbConnectionFactory connectionFactory)
		{
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x00116AB0 File Offset: 0x00115EB0
		protected override void Deactivate()
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x00116AC4 File Offset: 0x00115EC4
		public override void EnlistTransaction(Transaction transaction)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x00116AD8 File Offset: 0x00115ED8
		protected internal override DataTable GetSchema(DbConnectionFactory factory, DbConnectionPoolGroup poolGroup, DbConnection outerConnection, string collectionName, string[] restrictions)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x00116AEC File Offset: 0x00115EEC
		protected override DbReferenceCollection CreateReferenceCollection()
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x00116B00 File Offset: 0x00115F00
		internal override bool TryOpenConnection(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource<DbConnectionInternal> retry, DbConnectionOptions userOptions)
		{
			return base.TryOpenConnectionInternal(outerConnection, connectionFactory, retry, userOptions);
		}
	}
}
