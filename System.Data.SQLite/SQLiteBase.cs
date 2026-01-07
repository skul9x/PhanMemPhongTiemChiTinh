using System;

namespace System.Data.SQLite
{
	// Token: 0x0200001F RID: 31
	internal abstract class SQLiteBase : SQLiteConvert, IDisposable
	{
		// Token: 0x0600014D RID: 333 RVA: 0x000AFE56 File Offset: 0x000AB256
		internal SQLiteBase(SQLiteDateFormats fmt) : base(fmt)
		{
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600014E RID: 334
		internal abstract string Version { get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600014F RID: 335
		internal abstract int Changes { get; }

		// Token: 0x06000150 RID: 336
		internal abstract void Open(string strFilename, SQLiteOpenFlagsEnum flags, int maxPoolSize, bool usePool);

		// Token: 0x06000151 RID: 337
		internal abstract void Close();

		// Token: 0x06000152 RID: 338
		internal abstract void SetTimeout(int nTimeoutMS);

		// Token: 0x06000153 RID: 339
		internal abstract string SQLiteLastError();

		// Token: 0x06000154 RID: 340
		internal abstract void ClearPool();

		// Token: 0x06000155 RID: 341
		internal abstract SQLiteStatement Prepare(SQLiteConnection cnn, string strSql, SQLiteStatement previous, uint timeoutMS, out string strRemain);

		// Token: 0x06000156 RID: 342
		internal abstract bool Step(SQLiteStatement stmt);

		// Token: 0x06000157 RID: 343
		internal abstract int Reset(SQLiteStatement stmt);

		// Token: 0x06000158 RID: 344
		internal abstract void Cancel();

		// Token: 0x06000159 RID: 345
		internal abstract void Bind_Double(SQLiteStatement stmt, int index, double value);

		// Token: 0x0600015A RID: 346
		internal abstract void Bind_Int32(SQLiteStatement stmt, int index, int value);

		// Token: 0x0600015B RID: 347
		internal abstract void Bind_Int64(SQLiteStatement stmt, int index, long value);

		// Token: 0x0600015C RID: 348
		internal abstract void Bind_Text(SQLiteStatement stmt, int index, string value);

		// Token: 0x0600015D RID: 349
		internal abstract void Bind_Blob(SQLiteStatement stmt, int index, byte[] blobData);

		// Token: 0x0600015E RID: 350
		internal abstract void Bind_DateTime(SQLiteStatement stmt, int index, DateTime dt);

		// Token: 0x0600015F RID: 351
		internal abstract void Bind_Null(SQLiteStatement stmt, int index);

		// Token: 0x06000160 RID: 352
		internal abstract int Bind_ParamCount(SQLiteStatement stmt);

		// Token: 0x06000161 RID: 353
		internal abstract string Bind_ParamName(SQLiteStatement stmt, int index);

		// Token: 0x06000162 RID: 354
		internal abstract int Bind_ParamIndex(SQLiteStatement stmt, string paramName);

		// Token: 0x06000163 RID: 355
		internal abstract int ColumnCount(SQLiteStatement stmt);

		// Token: 0x06000164 RID: 356
		internal abstract string ColumnName(SQLiteStatement stmt, int index);

		// Token: 0x06000165 RID: 357
		internal abstract TypeAffinity ColumnAffinity(SQLiteStatement stmt, int index);

		// Token: 0x06000166 RID: 358
		internal abstract string ColumnType(SQLiteStatement stmt, int index, out TypeAffinity nAffinity);

		// Token: 0x06000167 RID: 359
		internal abstract int ColumnIndex(SQLiteStatement stmt, string columnName);

		// Token: 0x06000168 RID: 360
		internal abstract string ColumnOriginalName(SQLiteStatement stmt, int index);

		// Token: 0x06000169 RID: 361
		internal abstract string ColumnDatabaseName(SQLiteStatement stmt, int index);

		// Token: 0x0600016A RID: 362
		internal abstract string ColumnTableName(SQLiteStatement stmt, int index);

		// Token: 0x0600016B RID: 363
		internal abstract void ColumnMetaData(string dataBase, string table, string column, out string dataType, out string collateSequence, out bool notNull, out bool primaryKey, out bool autoIncrement);

		// Token: 0x0600016C RID: 364
		internal abstract void GetIndexColumnExtendedInfo(string database, string index, string column, out int sortMode, out int onError, out string collationSequence);

		// Token: 0x0600016D RID: 365
		internal abstract double GetDouble(SQLiteStatement stmt, int index);

		// Token: 0x0600016E RID: 366
		internal abstract int GetInt32(SQLiteStatement stmt, int index);

		// Token: 0x0600016F RID: 367
		internal abstract long GetInt64(SQLiteStatement stmt, int index);

		// Token: 0x06000170 RID: 368
		internal abstract string GetText(SQLiteStatement stmt, int index);

		// Token: 0x06000171 RID: 369
		internal abstract long GetBytes(SQLiteStatement stmt, int index, int nDataoffset, byte[] bDest, int nStart, int nLength);

		// Token: 0x06000172 RID: 370
		internal abstract long GetChars(SQLiteStatement stmt, int index, int nDataoffset, char[] bDest, int nStart, int nLength);

		// Token: 0x06000173 RID: 371
		internal abstract DateTime GetDateTime(SQLiteStatement stmt, int index);

		// Token: 0x06000174 RID: 372
		internal abstract bool IsNull(SQLiteStatement stmt, int index);

		// Token: 0x06000175 RID: 373
		internal abstract void CreateCollation(string strCollation, SQLiteCollation func, SQLiteCollation func16);

		// Token: 0x06000176 RID: 374
		internal abstract void CreateFunction(string strFunction, int nArgs, bool needCollSeq, SQLiteCallback func, SQLiteCallback funcstep, SQLiteFinalCallback funcfinal);

		// Token: 0x06000177 RID: 375
		internal abstract CollationSequence GetCollationSequence(SQLiteFunction func, IntPtr context);

		// Token: 0x06000178 RID: 376
		internal abstract int ContextCollateCompare(CollationEncodingEnum enc, IntPtr context, string s1, string s2);

		// Token: 0x06000179 RID: 377
		internal abstract int ContextCollateCompare(CollationEncodingEnum enc, IntPtr context, char[] c1, char[] c2);

		// Token: 0x0600017A RID: 378
		internal abstract int AggregateCount(IntPtr context);

		// Token: 0x0600017B RID: 379
		internal abstract IntPtr AggregateContext(IntPtr context);

		// Token: 0x0600017C RID: 380
		internal abstract long GetParamValueBytes(IntPtr ptr, int nDataOffset, byte[] bDest, int nStart, int nLength);

		// Token: 0x0600017D RID: 381
		internal abstract double GetParamValueDouble(IntPtr ptr);

		// Token: 0x0600017E RID: 382
		internal abstract int GetParamValueInt32(IntPtr ptr);

		// Token: 0x0600017F RID: 383
		internal abstract long GetParamValueInt64(IntPtr ptr);

		// Token: 0x06000180 RID: 384
		internal abstract string GetParamValueText(IntPtr ptr);

		// Token: 0x06000181 RID: 385
		internal abstract TypeAffinity GetParamValueType(IntPtr ptr);

		// Token: 0x06000182 RID: 386
		internal abstract void ReturnBlob(IntPtr context, byte[] value);

		// Token: 0x06000183 RID: 387
		internal abstract void ReturnDouble(IntPtr context, double value);

		// Token: 0x06000184 RID: 388
		internal abstract void ReturnError(IntPtr context, string value);

		// Token: 0x06000185 RID: 389
		internal abstract void ReturnInt32(IntPtr context, int value);

		// Token: 0x06000186 RID: 390
		internal abstract void ReturnInt64(IntPtr context, long value);

		// Token: 0x06000187 RID: 391
		internal abstract void ReturnNull(IntPtr context);

		// Token: 0x06000188 RID: 392
		internal abstract void ReturnText(IntPtr context, string value);

		// Token: 0x06000189 RID: 393
		internal abstract void SetPassword(byte[] passwordBytes);

		// Token: 0x0600018A RID: 394
		internal abstract void ChangePassword(byte[] newPasswordBytes);

		// Token: 0x0600018B RID: 395
		internal abstract void SetUpdateHook(SQLiteUpdateCallback func);

		// Token: 0x0600018C RID: 396
		internal abstract void SetCommitHook(SQLiteCommitCallback func);

		// Token: 0x0600018D RID: 397
		internal abstract void SetRollbackHook(SQLiteRollbackCallback func);

		// Token: 0x0600018E RID: 398
		internal abstract int GetCursorForTable(SQLiteStatement stmt, int database, int rootPage);

		// Token: 0x0600018F RID: 399
		internal abstract long GetRowIdForCursor(SQLiteStatement stmt, int cursor);

		// Token: 0x06000190 RID: 400
		internal abstract object GetValue(SQLiteStatement stmt, int index, SQLiteType typ);

		// Token: 0x06000191 RID: 401 RVA: 0x000AFE5F File Offset: 0x000AB25F
		protected virtual void Dispose(bool bDisposing)
		{
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000AFE61 File Offset: 0x000AB261
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000AFE6C File Offset: 0x000AB26C
		internal static string SQLiteLastError(SQLiteConnectionHandle db)
		{
			int nativestringlen;
			return SQLiteConvert.UTF8ToString(UnsafeNativeMethods.sqlite3_errmsg_interop(db, out nativestringlen), nativestringlen);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x000AFE8C File Offset: 0x000AB28C
		internal static void FinalizeStatement(SQLiteStatementHandle stmt)
		{
			lock (SQLiteBase._lock)
			{
				int num = UnsafeNativeMethods.sqlite3_finalize_interop(stmt);
				if (num > 0)
				{
					throw new SQLiteException(num, null);
				}
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000AFED8 File Offset: 0x000AB2D8
		internal static void CloseConnection(SQLiteConnectionHandle db)
		{
			lock (SQLiteBase._lock)
			{
				int num = UnsafeNativeMethods.sqlite3_close_interop(db);
				if (num > 0)
				{
					throw new SQLiteException(num, SQLiteBase.SQLiteLastError(db));
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000AFF28 File Offset: 0x000AB328
		internal static void ResetConnection(SQLiteConnectionHandle db)
		{
			lock (SQLiteBase._lock)
			{
				IntPtr intPtr = IntPtr.Zero;
				do
				{
					intPtr = UnsafeNativeMethods.sqlite3_next_stmt(db, intPtr);
					if (intPtr != IntPtr.Zero)
					{
						UnsafeNativeMethods.sqlite3_reset_interop(intPtr);
					}
				}
				while (intPtr != IntPtr.Zero);
				UnsafeNativeMethods.sqlite3_exec(db, SQLiteConvert.ToUTF8("ROLLBACK"), IntPtr.Zero, IntPtr.Zero, out intPtr);
			}
		}

		// Token: 0x04000094 RID: 148
		internal static object _lock = new object();
	}
}
