using System;

namespace System.Data.Common
{
	/// <summary>The base class for a transaction. </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020002FE RID: 766
	public abstract class DbTransaction : MarshalByRefObject, IDbTransaction, IDisposable
	{
		/// <summary>Specifies the <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</summary>
		/// <returns>The <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x060030B6 RID: 12470 RVA: 0x0012F55C File Offset: 0x0012E95C
		public DbConnection Connection
		{
			get
			{
				return this.DbConnection;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction, or a null reference if the transaction is no longer valid.</summary>
		/// <returns>The <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</returns>
		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x060030B7 RID: 12471 RVA: 0x0012F570 File Offset: 0x0012E970
		IDbConnection IDbTransaction.Connection
		{
			get
			{
				return this.DbConnection;
			}
		}

		/// <summary>Specifies the <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</summary>
		/// <returns>The <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</returns>
		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x060030B8 RID: 12472
		protected abstract DbConnection DbConnection { get; }

		/// <summary>Specifies the <see cref="T:System.Data.IsolationLevel" /> for this transaction.</summary>
		/// <returns>The <see cref="T:System.Data.IsolationLevel" /> for this transaction.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x060030B9 RID: 12473
		public abstract IsolationLevel IsolationLevel { get; }

		/// <summary>Commits the database transaction.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060030BA RID: 12474
		public abstract void Commit();

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Data.Common.DbTransaction" />.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060030BB RID: 12475 RVA: 0x0012F584 File Offset: 0x0012E984
		public void Dispose()
		{
			this.Dispose(true);
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Data.Common.DbTransaction" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">If true, this method releases all resources held by any managed objects that this <see cref="T:System.Data.Common.DbTransaction" /> references.</param>
		// Token: 0x060030BC RID: 12476 RVA: 0x0012F598 File Offset: 0x0012E998
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Rolls back a transaction from a pending state.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060030BD RID: 12477
		public abstract void Rollback();
	}
}
