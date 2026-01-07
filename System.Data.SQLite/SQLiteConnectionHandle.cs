using System;
using System.Runtime.InteropServices;

namespace System.Data.SQLite
{
	// Token: 0x02000028 RID: 40
	internal class SQLiteConnectionHandle : CriticalHandle
	{
		// Token: 0x06000295 RID: 661 RVA: 0x000B1D74 File Offset: 0x000AD174
		public static implicit operator IntPtr(SQLiteConnectionHandle db)
		{
			return db.handle;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x000B1D7C File Offset: 0x000AD17C
		public static implicit operator SQLiteConnectionHandle(IntPtr db)
		{
			return new SQLiteConnectionHandle(db);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x000B1D84 File Offset: 0x000AD184
		private SQLiteConnectionHandle(IntPtr db) : this()
		{
			base.SetHandle(db);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x000B1D93 File Offset: 0x000AD193
		internal SQLiteConnectionHandle() : base(IntPtr.Zero)
		{
		}

		// Token: 0x06000299 RID: 665 RVA: 0x000B1DA0 File Offset: 0x000AD1A0
		protected override bool ReleaseHandle()
		{
			try
			{
				SQLiteBase.CloseConnection(this);
			}
			catch (SQLiteException)
			{
			}
			return true;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600029A RID: 666 RVA: 0x000B1DCC File Offset: 0x000AD1CC
		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}
	}
}
