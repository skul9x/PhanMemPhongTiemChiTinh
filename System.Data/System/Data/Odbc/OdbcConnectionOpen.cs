using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Transactions;

namespace System.Data.Odbc
{
	// Token: 0x02000293 RID: 659
	internal sealed class OdbcConnectionOpen : DbConnectionInternal
	{
		// Token: 0x0600280C RID: 10252 RVA: 0x0010C7DC File Offset: 0x0010BBDC
		internal OdbcConnectionOpen(OdbcConnection outerConnection, OdbcConnectionString connectionOptions)
		{
			OdbcEnvironmentHandle globalEnvironmentHandle = OdbcEnvironment.GetGlobalEnvironmentHandle();
			outerConnection.ConnectionHandle = new OdbcConnectionHandle(outerConnection, connectionOptions, globalEnvironmentHandle);
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x0010C804 File Offset: 0x0010BC04
		internal OdbcConnection OuterConnection
		{
			get
			{
				OdbcConnection odbcConnection = (OdbcConnection)base.Owner;
				if (odbcConnection == null)
				{
					throw ODBC.OpenConnectionNoOwner();
				}
				return odbcConnection;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x0010C828 File Offset: 0x0010BC28
		public override string ServerVersion
		{
			get
			{
				return this.OuterConnection.Open_GetServerVersion();
			}
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x0010C840 File Offset: 0x0010BC40
		protected override void Activate(Transaction transaction)
		{
			OdbcConnection.ExecutePermission.Demand();
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x0010C858 File Offset: 0x0010BC58
		public override DbTransaction BeginTransaction(IsolationLevel isolevel)
		{
			return this.BeginOdbcTransaction(isolevel);
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x0010C86C File Offset: 0x0010BC6C
		internal OdbcTransaction BeginOdbcTransaction(IsolationLevel isolevel)
		{
			return this.OuterConnection.Open_BeginTransaction(isolevel);
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x0010C888 File Offset: 0x0010BC88
		public override void ChangeDatabase(string value)
		{
			this.OuterConnection.Open_ChangeDatabase(value);
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x0010C8A4 File Offset: 0x0010BCA4
		protected override DbReferenceCollection CreateReferenceCollection()
		{
			return new OdbcReferenceCollection();
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x0010C8B8 File Offset: 0x0010BCB8
		protected override void Deactivate()
		{
			base.NotifyWeakReference(0);
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x0010C8CC File Offset: 0x0010BCCC
		public override void EnlistTransaction(Transaction transaction)
		{
			this.OuterConnection.Open_EnlistTransaction(transaction);
		}
	}
}
