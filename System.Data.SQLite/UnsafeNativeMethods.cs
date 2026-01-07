using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Data.SQLite
{
	// Token: 0x02000027 RID: 39
	[SuppressUnmanagedCodeSecurity]
	internal static class UnsafeNativeMethods
	{
		// Token: 0x06000246 RID: 582
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_bind_parameter_name_interop(IntPtr stmt, int index, out int len);

		// Token: 0x06000247 RID: 583
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_database_name_interop(IntPtr stmt, int index, out int len);

		// Token: 0x06000248 RID: 584
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_database_name16_interop(IntPtr stmt, int index, out int len);

		// Token: 0x06000249 RID: 585
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_decltype_interop(IntPtr stmt, int index, out int len);

		// Token: 0x0600024A RID: 586
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_decltype16_interop(IntPtr stmt, int index, out int len);

		// Token: 0x0600024B RID: 587
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_name_interop(IntPtr stmt, int index, out int len);

		// Token: 0x0600024C RID: 588
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_name16_interop(IntPtr stmt, int index, out int len);

		// Token: 0x0600024D RID: 589
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_origin_name_interop(IntPtr stmt, int index, out int len);

		// Token: 0x0600024E RID: 590
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_origin_name16_interop(IntPtr stmt, int index, out int len);

		// Token: 0x0600024F RID: 591
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_table_name_interop(IntPtr stmt, int index, out int len);

		// Token: 0x06000250 RID: 592
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_table_name16_interop(IntPtr stmt, int index, out int len);

		// Token: 0x06000251 RID: 593
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_text_interop(IntPtr stmt, int index, out int len);

		// Token: 0x06000252 RID: 594
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_column_text16_interop(IntPtr stmt, int index, out int len);

		// Token: 0x06000253 RID: 595
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_errmsg_interop(IntPtr db, out int len);

		// Token: 0x06000254 RID: 596
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_prepare_interop(IntPtr db, IntPtr pSql, int nBytes, out IntPtr stmt, out IntPtr ptrRemain, out int nRemain);

		// Token: 0x06000255 RID: 597
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_table_column_metadata_interop(IntPtr db, byte[] dbName, byte[] tblName, byte[] colName, out IntPtr ptrDataType, out IntPtr ptrCollSeq, out int notNull, out int primaryKey, out int autoInc, out int dtLen, out int csLen);

		// Token: 0x06000256 RID: 598
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_value_text_interop(IntPtr p, out int len);

		// Token: 0x06000257 RID: 599
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_value_text16_interop(IntPtr p, out int len);

		// Token: 0x06000258 RID: 600
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_close_interop(IntPtr db);

		// Token: 0x06000259 RID: 601
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_create_function_interop(IntPtr db, byte[] strName, int nArgs, int nType, IntPtr pvUser, SQLiteCallback func, SQLiteCallback fstep, SQLiteFinalCallback ffinal, int needCollSeq);

		// Token: 0x0600025A RID: 602
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_finalize_interop(IntPtr stmt);

		// Token: 0x0600025B RID: 603
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_open_interop(byte[] utf8Filename, int flags, out IntPtr db);

		// Token: 0x0600025C RID: 604
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_open16_interop(byte[] utf8Filename, int flags, out IntPtr db);

		// Token: 0x0600025D RID: 605
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_reset_interop(IntPtr stmt);

		// Token: 0x0600025E RID: 606
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern IntPtr sqlite3_context_collseq(IntPtr context, out int type, out int enc, out int len);

		// Token: 0x0600025F RID: 607
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_context_collcompare(IntPtr context, byte[] p1, int p1len, byte[] p2, int p2len);

		// Token: 0x06000260 RID: 608
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_cursor_rowid(IntPtr stmt, int cursor, out long rowid);

		// Token: 0x06000261 RID: 609
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_index_column_info_interop(IntPtr db, byte[] catalog, byte[] IndexName, byte[] ColumnName, out int sortOrder, out int onError, out IntPtr Collation, out int colllen);

		// Token: 0x06000262 RID: 610
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern void sqlite3_resetall_interop(IntPtr db);

		// Token: 0x06000263 RID: 611
		[DllImport("System.Data.SQLite.DLL")]
		internal static extern int sqlite3_table_cursor(IntPtr stmt, int db, int tableRootPage);

		// Token: 0x06000264 RID: 612
		[DllImport("System.Data.SQLite.DLL", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern int sqlite3_compressfile(string fileName);

		// Token: 0x06000265 RID: 613
		[DllImport("System.Data.SQLite.DLL", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern int sqlite3_decompressfile(string fileName);

		// Token: 0x06000266 RID: 614
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr sqlite3_libversion();

		// Token: 0x06000267 RID: 615
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern void sqlite3_interrupt(IntPtr db);

		// Token: 0x06000268 RID: 616
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_changes(IntPtr db);

		// Token: 0x06000269 RID: 617
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_busy_timeout(IntPtr db, int ms);

		// Token: 0x0600026A RID: 618
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_bind_blob(IntPtr stmt, int index, byte[] value, int nSize, IntPtr nTransient);

		// Token: 0x0600026B RID: 619
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_bind_double(IntPtr stmt, int index, double value);

		// Token: 0x0600026C RID: 620
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_bind_int(IntPtr stmt, int index, int value);

		// Token: 0x0600026D RID: 621
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_bind_int64(IntPtr stmt, int index, long value);

		// Token: 0x0600026E RID: 622
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_bind_null(IntPtr stmt, int index);

		// Token: 0x0600026F RID: 623
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_bind_text(IntPtr stmt, int index, byte[] value, int nlen, IntPtr pvReserved);

		// Token: 0x06000270 RID: 624
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_bind_parameter_count(IntPtr stmt);

		// Token: 0x06000271 RID: 625
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_bind_parameter_index(IntPtr stmt, byte[] strName);

		// Token: 0x06000272 RID: 626
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_column_count(IntPtr stmt);

		// Token: 0x06000273 RID: 627
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_step(IntPtr stmt);

		// Token: 0x06000274 RID: 628
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern double sqlite3_column_double(IntPtr stmt, int index);

		// Token: 0x06000275 RID: 629
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_column_int(IntPtr stmt, int index);

		// Token: 0x06000276 RID: 630
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern long sqlite3_column_int64(IntPtr stmt, int index);

		// Token: 0x06000277 RID: 631
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr sqlite3_column_blob(IntPtr stmt, int index);

		// Token: 0x06000278 RID: 632
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_column_bytes(IntPtr stmt, int index);

		// Token: 0x06000279 RID: 633
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern TypeAffinity sqlite3_column_type(IntPtr stmt, int index);

		// Token: 0x0600027A RID: 634
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_create_collation(IntPtr db, byte[] strName, int nType, IntPtr pvUser, SQLiteCollation func);

		// Token: 0x0600027B RID: 635
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_aggregate_count(IntPtr context);

		// Token: 0x0600027C RID: 636
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr sqlite3_value_blob(IntPtr p);

		// Token: 0x0600027D RID: 637
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_value_bytes(IntPtr p);

		// Token: 0x0600027E RID: 638
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern double sqlite3_value_double(IntPtr p);

		// Token: 0x0600027F RID: 639
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_value_int(IntPtr p);

		// Token: 0x06000280 RID: 640
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern long sqlite3_value_int64(IntPtr p);

		// Token: 0x06000281 RID: 641
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern TypeAffinity sqlite3_value_type(IntPtr p);

		// Token: 0x06000282 RID: 642
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern void sqlite3_result_blob(IntPtr context, byte[] value, int nSize, IntPtr pvReserved);

		// Token: 0x06000283 RID: 643
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern void sqlite3_result_double(IntPtr context, double value);

		// Token: 0x06000284 RID: 644
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern void sqlite3_result_error(IntPtr context, byte[] strErr, int nLen);

		// Token: 0x06000285 RID: 645
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern void sqlite3_result_int(IntPtr context, int value);

		// Token: 0x06000286 RID: 646
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern void sqlite3_result_int64(IntPtr context, long value);

		// Token: 0x06000287 RID: 647
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern void sqlite3_result_null(IntPtr context);

		// Token: 0x06000288 RID: 648
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern void sqlite3_result_text(IntPtr context, byte[] value, int nLen, IntPtr pvReserved);

		// Token: 0x06000289 RID: 649
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr sqlite3_aggregate_context(IntPtr context, int nBytes);

		// Token: 0x0600028A RID: 650
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
		internal static extern int sqlite3_bind_text16(IntPtr stmt, int index, string value, int nlen, IntPtr pvReserved);

		// Token: 0x0600028B RID: 651
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
		internal static extern void sqlite3_result_error16(IntPtr context, string strName, int nLen);

		// Token: 0x0600028C RID: 652
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
		internal static extern void sqlite3_result_text16(IntPtr context, string strName, int nLen, IntPtr pvReserved);

		// Token: 0x0600028D RID: 653
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_key(IntPtr db, byte[] key, int keylen);

		// Token: 0x0600028E RID: 654
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_rekey(IntPtr db, byte[] key, int keylen);

		// Token: 0x0600028F RID: 655
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr sqlite3_update_hook(IntPtr db, SQLiteUpdateCallback func, IntPtr pvUser);

		// Token: 0x06000290 RID: 656
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr sqlite3_commit_hook(IntPtr db, SQLiteCommitCallback func, IntPtr pvUser);

		// Token: 0x06000291 RID: 657
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr sqlite3_rollback_hook(IntPtr db, SQLiteRollbackCallback func, IntPtr pvUser);

		// Token: 0x06000292 RID: 658
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr sqlite3_db_handle(IntPtr stmt);

		// Token: 0x06000293 RID: 659
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr sqlite3_next_stmt(IntPtr db, IntPtr stmt);

		// Token: 0x06000294 RID: 660
		[DllImport("System.Data.SQLite.DLL", CallingConvention = CallingConvention.Cdecl)]
		internal static extern int sqlite3_exec(IntPtr db, byte[] strSql, IntPtr pvCallback, IntPtr pvParam, out IntPtr errMsg);

		// Token: 0x040000A9 RID: 169
		private const string SQLITE_DLL = "System.Data.SQLite.DLL";
	}
}
