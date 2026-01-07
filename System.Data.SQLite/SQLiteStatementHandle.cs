using System;
using System.Runtime.InteropServices;

namespace System.Data.SQLite
{
	// Token: 0x02000029 RID: 41
	internal class SQLiteStatementHandle : CriticalHandle
	{
		// Token: 0x0600029B RID: 667 RVA: 0x000B1DDE File Offset: 0x000AD1DE
		public static implicit operator IntPtr(SQLiteStatementHandle stmt)
		{
			return stmt.handle;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x000B1DE6 File Offset: 0x000AD1E6
		public static implicit operator SQLiteStatementHandle(IntPtr stmt)
		{
			return new SQLiteStatementHandle(stmt);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x000B1DEE File Offset: 0x000AD1EE
		private SQLiteStatementHandle(IntPtr stmt) : this()
		{
			base.SetHandle(stmt);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x000B1DFD File Offset: 0x000AD1FD
		internal SQLiteStatementHandle() : base(IntPtr.Zero)
		{
		}

		// Token: 0x0600029F RID: 671 RVA: 0x000B1E0C File Offset: 0x000AD20C
		protected override bool ReleaseHandle()
		{
			try
			{
				SQLiteBase.FinalizeStatement(this);
			}
			catch (SQLiteException)
			{
			}
			return true;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x000B1E38 File Offset: 0x000AD238
		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}
	}
}
