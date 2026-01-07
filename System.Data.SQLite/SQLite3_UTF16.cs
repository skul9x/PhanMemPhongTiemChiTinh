using System;
using System.Runtime.InteropServices;

namespace System.Data.SQLite
{
	// Token: 0x02000025 RID: 37
	internal class SQLite3_UTF16 : SQLite3
	{
		// Token: 0x0600022D RID: 557 RVA: 0x000B1A98 File Offset: 0x000ACE98
		internal SQLite3_UTF16(SQLiteDateFormats fmt) : base(fmt)
		{
		}

		// Token: 0x0600022E RID: 558 RVA: 0x000B1AA1 File Offset: 0x000ACEA1
		public override string ToString(IntPtr b, int nbytelen)
		{
			return SQLite3_UTF16.UTF16ToString(b, nbytelen);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x000B1AAA File Offset: 0x000ACEAA
		public static string UTF16ToString(IntPtr b, int nbytelen)
		{
			if (nbytelen == 0 || b == IntPtr.Zero)
			{
				return "";
			}
			if (nbytelen == -1)
			{
				return Marshal.PtrToStringUni(b);
			}
			return Marshal.PtrToStringUni(b, nbytelen / 2);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x000B1AD8 File Offset: 0x000ACED8
		internal override void Open(string strFilename, SQLiteOpenFlagsEnum flags, int maxPoolSize, bool usePool)
		{
			if (this._sql != null)
			{
				return;
			}
			this._usePool = usePool;
			if (usePool)
			{
				this._fileName = strFilename;
				this._sql = SQLiteConnectionPool.Remove(strFilename, maxPoolSize, out this._poolVersion);
			}
			if (this._sql == null)
			{
				IntPtr db;
				int num = UnsafeNativeMethods.sqlite3_open16_interop(SQLiteConvert.ToUTF8(strFilename), (int)flags, out db);
				if (num > 0)
				{
					throw new SQLiteException(num, null);
				}
				this._sql = db;
			}
			this._functionsArray = SQLiteFunction.BindFunctions(this);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000B1B4F File Offset: 0x000ACF4F
		internal override void Bind_DateTime(SQLiteStatement stmt, int index, DateTime dt)
		{
			this.Bind_Text(stmt, index, base.ToString(dt));
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000B1B60 File Offset: 0x000ACF60
		internal override void Bind_Text(SQLiteStatement stmt, int index, string value)
		{
			int num = UnsafeNativeMethods.sqlite3_bind_text16(stmt._sqlite_stmt, index, value, value.Length * 2, (IntPtr)(-1));
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000B1B9F File Offset: 0x000ACF9F
		internal override DateTime GetDateTime(SQLiteStatement stmt, int index)
		{
			return base.ToDateTime(this.GetText(stmt, index));
		}

		// Token: 0x06000234 RID: 564 RVA: 0x000B1BB0 File Offset: 0x000ACFB0
		internal override string ColumnName(SQLiteStatement stmt, int index)
		{
			int nbytelen;
			return SQLite3_UTF16.UTF16ToString(UnsafeNativeMethods.sqlite3_column_name16_interop(stmt._sqlite_stmt, index, out nbytelen), nbytelen);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000B1BD8 File Offset: 0x000ACFD8
		internal override string GetText(SQLiteStatement stmt, int index)
		{
			int nbytelen;
			return SQLite3_UTF16.UTF16ToString(UnsafeNativeMethods.sqlite3_column_text16_interop(stmt._sqlite_stmt, index, out nbytelen), nbytelen);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000B1C00 File Offset: 0x000AD000
		internal override string ColumnOriginalName(SQLiteStatement stmt, int index)
		{
			int nbytelen;
			return SQLite3_UTF16.UTF16ToString(UnsafeNativeMethods.sqlite3_column_origin_name16_interop(stmt._sqlite_stmt, index, out nbytelen), nbytelen);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000B1C28 File Offset: 0x000AD028
		internal override string ColumnDatabaseName(SQLiteStatement stmt, int index)
		{
			int nbytelen;
			return SQLite3_UTF16.UTF16ToString(UnsafeNativeMethods.sqlite3_column_database_name16_interop(stmt._sqlite_stmt, index, out nbytelen), nbytelen);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000B1C50 File Offset: 0x000AD050
		internal override string ColumnTableName(SQLiteStatement stmt, int index)
		{
			int nbytelen;
			return SQLite3_UTF16.UTF16ToString(UnsafeNativeMethods.sqlite3_column_table_name16_interop(stmt._sqlite_stmt, index, out nbytelen), nbytelen);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000B1C78 File Offset: 0x000AD078
		internal override string GetParamValueText(IntPtr ptr)
		{
			int nbytelen;
			return SQLite3_UTF16.UTF16ToString(UnsafeNativeMethods.sqlite3_value_text16_interop(ptr, out nbytelen), nbytelen);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x000B1C93 File Offset: 0x000AD093
		internal override void ReturnError(IntPtr context, string value)
		{
			UnsafeNativeMethods.sqlite3_result_error16(context, value, value.Length * 2);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000B1CA4 File Offset: 0x000AD0A4
		internal override void ReturnText(IntPtr context, string value)
		{
			UnsafeNativeMethods.sqlite3_result_text16(context, value, value.Length * 2, (IntPtr)(-1));
		}
	}
}
