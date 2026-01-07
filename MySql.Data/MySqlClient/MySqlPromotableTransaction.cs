using System;
using System.Data;
using System.Transactions;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200004E RID: 78
	internal sealed class MySqlPromotableTransaction : IPromotableSinglePhaseNotification, ITransactionPromoter
	{
		// Token: 0x060003CA RID: 970 RVA: 0x0001716F File Offset: 0x0001616F
		public MySqlPromotableTransaction(MySqlConnection connection, Transaction baseTransaction)
		{
			this.connection = connection;
			this.baseTransaction = baseTransaction;
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00017185 File Offset: 0x00016185
		public Transaction BaseTransaction
		{
			get
			{
				return this.baseTransaction;
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00017190 File Offset: 0x00016190
		void IPromotableSinglePhaseNotification.Initialize()
		{
			string name = Enum.GetName(typeof(System.Transactions.IsolationLevel), this.baseTransaction.IsolationLevel);
			System.Data.IsolationLevel iso = (System.Data.IsolationLevel)Enum.Parse(typeof(System.Data.IsolationLevel), name);
			this.simpleTransaction = this.connection.BeginTransaction(iso);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000171E8 File Offset: 0x000161E8
		void IPromotableSinglePhaseNotification.Rollback(SinglePhaseEnlistment singlePhaseEnlistment)
		{
			this.simpleTransaction.Rollback();
			singlePhaseEnlistment.Aborted();
			DriverTransactionManager.RemoveDriverInTransaction(this.baseTransaction);
			this.connection.driver.CurrentTransaction = null;
			if (this.connection.State == ConnectionState.Closed)
			{
				this.connection.CloseFully();
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0001723C File Offset: 0x0001623C
		void IPromotableSinglePhaseNotification.SinglePhaseCommit(SinglePhaseEnlistment singlePhaseEnlistment)
		{
			this.simpleTransaction.Commit();
			singlePhaseEnlistment.Committed();
			DriverTransactionManager.RemoveDriverInTransaction(this.baseTransaction);
			this.connection.driver.CurrentTransaction = null;
			if (this.connection.State == ConnectionState.Closed)
			{
				this.connection.CloseFully();
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0001728E File Offset: 0x0001628E
		byte[] ITransactionPromoter.Promote()
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000285 RID: 645
		private MySqlConnection connection;

		// Token: 0x04000286 RID: 646
		private Transaction baseTransaction;

		// Token: 0x04000287 RID: 647
		private MySqlTransaction simpleTransaction;
	}
}
