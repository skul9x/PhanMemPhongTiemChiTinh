using System;
using System.Data;
using System.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200003A RID: 58
	public sealed class MySqlTransaction : DbTransaction
	{
		// Token: 0x06000300 RID: 768 RVA: 0x00013B19 File Offset: 0x00012B19
		internal MySqlTransaction(MySqlConnection c, IsolationLevel il)
		{
			this.conn = c;
			this.level = il;
			this.open = true;
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00013B36 File Offset: 0x00012B36
		public new MySqlConnection Connection
		{
			get
			{
				return this.conn;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00013B3E File Offset: 0x00012B3E
		public override IsolationLevel IsolationLevel
		{
			get
			{
				return this.level;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00013B46 File Offset: 0x00012B46
		protected override DbConnection DbConnection
		{
			get
			{
				return this.conn;
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00013B50 File Offset: 0x00012B50
		public override void Commit()
		{
			if (this.conn == null || (this.conn.State != ConnectionState.Open && !this.conn.SoftClosed))
			{
				throw new InvalidOperationException("Connection must be valid and open to commit transaction");
			}
			if (!this.open)
			{
				throw new InvalidOperationException("Transaction has already been committed or is not pending");
			}
			MySqlCommand mySqlCommand = new MySqlCommand("COMMIT", this.conn);
			mySqlCommand.ExecuteNonQuery();
			this.open = false;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00013BC0 File Offset: 0x00012BC0
		public override void Rollback()
		{
			if (this.conn == null || (this.conn.State != ConnectionState.Open && !this.conn.SoftClosed))
			{
				throw new InvalidOperationException("Connection must be valid and open to rollback transaction");
			}
			if (!this.open)
			{
				throw new InvalidOperationException("Transaction has already been rolled back or is not pending");
			}
			MySqlCommand mySqlCommand = new MySqlCommand("ROLLBACK", this.conn);
			mySqlCommand.ExecuteNonQuery();
			this.open = false;
		}

		// Token: 0x04000234 RID: 564
		private IsolationLevel level;

		// Token: 0x04000235 RID: 565
		private MySqlConnection conn;

		// Token: 0x04000236 RID: 566
		private bool open;
	}
}
