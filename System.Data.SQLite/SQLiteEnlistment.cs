using System;
using System.Transactions;

namespace System.Data.SQLite
{
	// Token: 0x0200001A RID: 26
	internal class SQLiteEnlistment : IEnlistmentNotification
	{
		// Token: 0x060000CB RID: 203 RVA: 0x000ADB45 File Offset: 0x000A8F45
		internal SQLiteEnlistment(SQLiteConnection cnn, Transaction scope)
		{
			this._transaction = cnn.BeginTransaction();
			this._scope = scope;
			this._disposeConnection = false;
			this._scope.EnlistVolatile(this, EnlistmentOptions.None);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000ADB75 File Offset: 0x000A8F75
		private void Cleanup(SQLiteConnection cnn)
		{
			if (this._disposeConnection)
			{
				cnn.Dispose();
			}
			this._transaction = null;
			this._scope = null;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000ADB94 File Offset: 0x000A8F94
		public void Commit(Enlistment enlistment)
		{
			SQLiteConnection connection = this._transaction.Connection;
			connection._enlistment = null;
			try
			{
				this._transaction.IsValid(true);
				this._transaction.Connection._transactionLevel = 1;
				this._transaction.Commit();
				enlistment.Done();
			}
			finally
			{
				this.Cleanup(connection);
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000ADC00 File Offset: 0x000A9000
		public void InDoubt(Enlistment enlistment)
		{
			enlistment.Done();
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000ADC08 File Offset: 0x000A9008
		public void Prepare(PreparingEnlistment preparingEnlistment)
		{
			if (!this._transaction.IsValid(false))
			{
				preparingEnlistment.ForceRollback();
				return;
			}
			preparingEnlistment.Prepared();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000ADC28 File Offset: 0x000A9028
		public void Rollback(Enlistment enlistment)
		{
			SQLiteConnection connection = this._transaction.Connection;
			connection._enlistment = null;
			try
			{
				this._transaction.Rollback();
				enlistment.Done();
			}
			finally
			{
				this.Cleanup(connection);
			}
		}

		// Token: 0x0400006A RID: 106
		internal SQLiteTransaction _transaction;

		// Token: 0x0400006B RID: 107
		internal Transaction _scope;

		// Token: 0x0400006C RID: 108
		internal bool _disposeConnection;
	}
}
