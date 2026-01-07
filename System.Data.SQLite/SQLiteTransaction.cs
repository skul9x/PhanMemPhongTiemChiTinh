using System;
using System.Data.Common;

namespace System.Data.SQLite
{
	// Token: 0x0200000C RID: 12
	public sealed class SQLiteTransaction : DbTransaction
	{
		// Token: 0x0600007F RID: 127 RVA: 0x000ABC64 File Offset: 0x000A7064
		internal SQLiteTransaction(SQLiteConnection connection, bool deferredLock)
		{
			this._cnn = connection;
			this._version = this._cnn._version;
			this._level = (deferredLock ? IsolationLevel.ReadCommitted : IsolationLevel.Serializable);
			if (this._cnn._transactionLevel++ == 0)
			{
				try
				{
					using (SQLiteCommand sqliteCommand = this._cnn.CreateCommand())
					{
						if (!deferredLock)
						{
							sqliteCommand.CommandText = "BEGIN IMMEDIATE";
						}
						else
						{
							sqliteCommand.CommandText = "BEGIN";
						}
						sqliteCommand.ExecuteNonQuery();
					}
				}
				catch (SQLiteException)
				{
					this._cnn._transactionLevel--;
					this._cnn = null;
					throw;
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000ABD34 File Offset: 0x000A7134
		public override void Commit()
		{
			this.IsValid(true);
			if (this._cnn._transactionLevel - 1 == 0)
			{
				using (SQLiteCommand sqliteCommand = this._cnn.CreateCommand())
				{
					sqliteCommand.CommandText = "COMMIT";
					sqliteCommand.ExecuteNonQuery();
				}
			}
			this._cnn._transactionLevel--;
			this._cnn = null;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000ABDAC File Offset: 0x000A71AC
		public new SQLiteConnection Connection
		{
			get
			{
				return this._cnn;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000ABDB4 File Offset: 0x000A71B4
		protected override DbConnection DbConnection
		{
			get
			{
				return this.Connection;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000ABDBC File Offset: 0x000A71BC
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.IsValid(false))
				{
					this.Rollback();
				}
				this._cnn = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000ABDDE File Offset: 0x000A71DE
		public override IsolationLevel IsolationLevel
		{
			get
			{
				return this._level;
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000ABDE6 File Offset: 0x000A71E6
		public override void Rollback()
		{
			this.IsValid(true);
			SQLiteTransaction.IssueRollback(this._cnn);
			this._cnn._transactionLevel = 0;
			this._cnn = null;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000ABE10 File Offset: 0x000A7210
		internal static void IssueRollback(SQLiteConnection cnn)
		{
			using (SQLiteCommand sqliteCommand = cnn.CreateCommand())
			{
				sqliteCommand.CommandText = "ROLLBACK";
				sqliteCommand.ExecuteNonQuery();
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000ABE54 File Offset: 0x000A7254
		internal bool IsValid(bool throwError)
		{
			if (this._cnn == null)
			{
				if (throwError)
				{
					throw new ArgumentNullException("No connection associated with this transaction");
				}
				return false;
			}
			else if (this._cnn._transactionLevel == 0)
			{
				if (throwError)
				{
					throw new SQLiteException(21, "No transaction is active on this connection");
				}
				return false;
			}
			else if (this._cnn._version != this._version)
			{
				if (throwError)
				{
					throw new SQLiteException(21, "The connection was closed and re-opened, changes were rolled back");
				}
				return false;
			}
			else
			{
				if (this._cnn.State == ConnectionState.Open)
				{
					return true;
				}
				if (throwError)
				{
					throw new SQLiteException(21, "Connection was closed");
				}
				return false;
			}
		}

		// Token: 0x0400003E RID: 62
		internal SQLiteConnection _cnn;

		// Token: 0x0400003F RID: 63
		internal long _version;

		// Token: 0x04000040 RID: 64
		private IsolationLevel _level;
	}
}
