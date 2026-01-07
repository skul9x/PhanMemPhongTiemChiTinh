using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace System.Data.SQLite
{
	// Token: 0x02000023 RID: 35
	internal class SQLite3 : SQLiteBase
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x000B05E4 File Offset: 0x000AB9E4
		internal SQLite3(SQLiteDateFormats fmt) : base(fmt)
		{
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000B05ED File Offset: 0x000AB9ED
		protected override void Dispose(bool bDisposing)
		{
			if (bDisposing)
			{
				this.Close();
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000B05F8 File Offset: 0x000AB9F8
		internal override void Close()
		{
			if (this._sql != null)
			{
				if (this._usePool)
				{
					SQLiteBase.ResetConnection(this._sql);
					SQLiteConnectionPool.Add(this._fileName, this._sql, this._poolVersion);
				}
				else
				{
					this._sql.Dispose();
				}
			}
			this._sql = null;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000B064B File Offset: 0x000ABA4B
		internal override void Cancel()
		{
			UnsafeNativeMethods.sqlite3_interrupt(this._sql);
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x000B065D File Offset: 0x000ABA5D
		internal override string Version
		{
			get
			{
				return SQLite3.SQLiteVersion;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x000B0664 File Offset: 0x000ABA64
		internal static string SQLiteVersion
		{
			get
			{
				return SQLiteConvert.UTF8ToString(UnsafeNativeMethods.sqlite3_libversion(), -1);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001CA RID: 458 RVA: 0x000B0671 File Offset: 0x000ABA71
		internal override int Changes
		{
			get
			{
				return UnsafeNativeMethods.sqlite3_changes(this._sql);
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x000B0684 File Offset: 0x000ABA84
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
				int num = UnsafeNativeMethods.sqlite3_open_interop(SQLiteConvert.ToUTF8(strFilename), (int)flags, out db);
				if (num > 0)
				{
					throw new SQLiteException(num, null);
				}
				this._sql = db;
			}
			this._functionsArray = SQLiteFunction.BindFunctions(this);
			this.SetTimeout(0);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000B0702 File Offset: 0x000ABB02
		internal override void ClearPool()
		{
			SQLiteConnectionPool.ClearPool(this._fileName);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000B0710 File Offset: 0x000ABB10
		internal override void SetTimeout(int nTimeoutMS)
		{
			int num = UnsafeNativeMethods.sqlite3_busy_timeout(this._sql, nTimeoutMS);
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000B0740 File Offset: 0x000ABB40
		internal override bool Step(SQLiteStatement stmt)
		{
			Random random = null;
			uint tickCount = (uint)Environment.TickCount;
			uint num = (uint)(stmt._command._commandTimeout * 1000);
			int num2;
			int num3;
			for (;;)
			{
				num2 = UnsafeNativeMethods.sqlite3_step(stmt._sqlite_stmt);
				if (num2 == 100)
				{
					break;
				}
				if (num2 == 101)
				{
					return false;
				}
				if (num2 > 0)
				{
					num3 = this.Reset(stmt);
					if (num3 == 0)
					{
						goto Block_4;
					}
					if ((num3 == 6 || num3 == 5) && stmt._command != null)
					{
						if (random == null)
						{
							random = new Random();
						}
						if (Environment.TickCount - (int)tickCount > (int)num)
						{
							goto Block_8;
						}
						Thread.CurrentThread.Join(random.Next(1, 150));
					}
				}
			}
			return true;
			Block_4:
			throw new SQLiteException(num2, this.SQLiteLastError());
			Block_8:
			throw new SQLiteException(num3, this.SQLiteLastError());
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000B07F4 File Offset: 0x000ABBF4
		internal override int Reset(SQLiteStatement stmt)
		{
			int num = UnsafeNativeMethods.sqlite3_reset_interop(stmt._sqlite_stmt);
			if (num == 17)
			{
				string text;
				using (SQLiteStatement sqliteStatement = this.Prepare(null, stmt._sqlStatement, null, (uint)(stmt._command._commandTimeout * 1000), out text))
				{
					stmt._sqlite_stmt.Dispose();
					stmt._sqlite_stmt = sqliteStatement._sqlite_stmt;
					sqliteStatement._sqlite_stmt = null;
					stmt.BindParameters();
				}
				return -1;
			}
			if (num == 6 || num == 5)
			{
				return num;
			}
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
			return 0;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000B0898 File Offset: 0x000ABC98
		internal override string SQLiteLastError()
		{
			return SQLiteBase.SQLiteLastError(this._sql);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000B08A8 File Offset: 0x000ABCA8
		internal override SQLiteStatement Prepare(SQLiteConnection cnn, string strSql, SQLiteStatement previous, uint timeoutMS, out string strRemain)
		{
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			int nativestringlen = 0;
			int num = 17;
			int num2 = 0;
			byte[] array = SQLiteConvert.ToUTF8(strSql);
			SQLiteStatement sqliteStatement = null;
			Random random = null;
			uint tickCount = (uint)Environment.TickCount;
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			IntPtr pSql = gchandle.AddrOfPinnedObject();
			SQLiteStatement result;
			try
			{
				while ((num == 17 || num == 6 || num == 5) && num2 < 3)
				{
					num = UnsafeNativeMethods.sqlite3_prepare_interop(this._sql, pSql, array.Length - 1, out zero, out zero2, out nativestringlen);
					if (num == 17)
					{
						num2++;
					}
					else
					{
						if (num == 1)
						{
							if (string.Compare(this.SQLiteLastError(), "near \"TYPES\": syntax error", StringComparison.OrdinalIgnoreCase) == 0)
							{
								int num3 = strSql.IndexOf(';');
								if (num3 == -1)
								{
									num3 = strSql.Length - 1;
								}
								string types = strSql.Substring(0, num3 + 1);
								strSql = strSql.Substring(num3 + 1);
								strRemain = "";
								while (sqliteStatement == null && strSql.Length > 0)
								{
									sqliteStatement = this.Prepare(cnn, strSql, previous, timeoutMS, out strRemain);
									strSql = strRemain;
								}
								if (sqliteStatement != null)
								{
									sqliteStatement.SetTypes(types);
								}
								return sqliteStatement;
							}
							if (this._buildingSchema || string.Compare(this.SQLiteLastError(), 0, "no such table: TEMP.SCHEMA", 0, 26, StringComparison.OrdinalIgnoreCase) != 0)
							{
								continue;
							}
							strRemain = "";
							this._buildingSchema = true;
							try
							{
								ISQLiteSchemaExtensions isqliteSchemaExtensions = ((IServiceProvider)SQLiteFactory.Instance).GetService(typeof(ISQLiteSchemaExtensions)) as ISQLiteSchemaExtensions;
								if (isqliteSchemaExtensions != null)
								{
									isqliteSchemaExtensions.BuildTempSchema(cnn);
								}
								while (sqliteStatement == null && strSql.Length > 0)
								{
									sqliteStatement = this.Prepare(cnn, strSql, previous, timeoutMS, out strRemain);
									strSql = strRemain;
								}
								return sqliteStatement;
							}
							finally
							{
								this._buildingSchema = false;
							}
						}
						if (num == 6 || num == 5)
						{
							if (random == null)
							{
								random = new Random();
							}
							if (Environment.TickCount - (int)tickCount > (int)timeoutMS)
							{
								throw new SQLiteException(num, this.SQLiteLastError());
							}
							Thread.CurrentThread.Join(random.Next(1, 150));
						}
					}
				}
				if (num > 0)
				{
					throw new SQLiteException(num, this.SQLiteLastError());
				}
				strRemain = SQLiteConvert.UTF8ToString(zero2, nativestringlen);
				if (zero != IntPtr.Zero)
				{
					sqliteStatement = new SQLiteStatement(this, zero, strSql.Substring(0, strSql.Length - strRemain.Length), previous);
				}
				result = sqliteStatement;
			}
			finally
			{
				gchandle.Free();
			}
			return result;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000B0B30 File Offset: 0x000ABF30
		internal override void Bind_Double(SQLiteStatement stmt, int index, double value)
		{
			int num = UnsafeNativeMethods.sqlite3_bind_double(stmt._sqlite_stmt, index, value);
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000B0B64 File Offset: 0x000ABF64
		internal override void Bind_Int32(SQLiteStatement stmt, int index, int value)
		{
			int num = UnsafeNativeMethods.sqlite3_bind_int(stmt._sqlite_stmt, index, value);
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000B0B98 File Offset: 0x000ABF98
		internal override void Bind_Int64(SQLiteStatement stmt, int index, long value)
		{
			int num = UnsafeNativeMethods.sqlite3_bind_int64(stmt._sqlite_stmt, index, value);
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000B0BCC File Offset: 0x000ABFCC
		internal override void Bind_Text(SQLiteStatement stmt, int index, string value)
		{
			byte[] array = SQLiteConvert.ToUTF8(value);
			int num = UnsafeNativeMethods.sqlite3_bind_text(stmt._sqlite_stmt, index, array, array.Length - 1, (IntPtr)(-1));
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000B0C10 File Offset: 0x000AC010
		internal override void Bind_DateTime(SQLiteStatement stmt, int index, DateTime dt)
		{
			byte[] array = base.ToUTF8(dt);
			int num = UnsafeNativeMethods.sqlite3_bind_text(stmt._sqlite_stmt, index, array, array.Length - 1, (IntPtr)(-1));
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000B0C54 File Offset: 0x000AC054
		internal override void Bind_Blob(SQLiteStatement stmt, int index, byte[] blobData)
		{
			int num = UnsafeNativeMethods.sqlite3_bind_blob(stmt._sqlite_stmt, index, blobData, blobData.Length, (IntPtr)(-1));
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000B0C90 File Offset: 0x000AC090
		internal override void Bind_Null(SQLiteStatement stmt, int index)
		{
			int num = UnsafeNativeMethods.sqlite3_bind_null(stmt._sqlite_stmt, index);
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000B0CC0 File Offset: 0x000AC0C0
		internal override int Bind_ParamCount(SQLiteStatement stmt)
		{
			return UnsafeNativeMethods.sqlite3_bind_parameter_count(stmt._sqlite_stmt);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000B0CD4 File Offset: 0x000AC0D4
		internal override string Bind_ParamName(SQLiteStatement stmt, int index)
		{
			int nativestringlen;
			return SQLiteConvert.UTF8ToString(UnsafeNativeMethods.sqlite3_bind_parameter_name_interop(stmt._sqlite_stmt, index, out nativestringlen), nativestringlen);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000B0CFA File Offset: 0x000AC0FA
		internal override int Bind_ParamIndex(SQLiteStatement stmt, string paramName)
		{
			return UnsafeNativeMethods.sqlite3_bind_parameter_index(stmt._sqlite_stmt, SQLiteConvert.ToUTF8(paramName));
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000B0D12 File Offset: 0x000AC112
		internal override int ColumnCount(SQLiteStatement stmt)
		{
			return UnsafeNativeMethods.sqlite3_column_count(stmt._sqlite_stmt);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000B0D24 File Offset: 0x000AC124
		internal override string ColumnName(SQLiteStatement stmt, int index)
		{
			int nativestringlen;
			return SQLiteConvert.UTF8ToString(UnsafeNativeMethods.sqlite3_column_name_interop(stmt._sqlite_stmt, index, out nativestringlen), nativestringlen);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000B0D4A File Offset: 0x000AC14A
		internal override TypeAffinity ColumnAffinity(SQLiteStatement stmt, int index)
		{
			return UnsafeNativeMethods.sqlite3_column_type(stmt._sqlite_stmt, index);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000B0D60 File Offset: 0x000AC160
		internal override string ColumnType(SQLiteStatement stmt, int index, out TypeAffinity nAffinity)
		{
			int nativestringlen;
			IntPtr intPtr = UnsafeNativeMethods.sqlite3_column_decltype_interop(stmt._sqlite_stmt, index, out nativestringlen);
			nAffinity = this.ColumnAffinity(stmt, index);
			if (intPtr != IntPtr.Zero)
			{
				return SQLiteConvert.UTF8ToString(intPtr, nativestringlen);
			}
			string[] typeDefinitions = stmt.TypeDefinitions;
			if (typeDefinitions != null && index < typeDefinitions.Length && typeDefinitions[index] != null)
			{
				return typeDefinitions[index];
			}
			return string.Empty;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000B0DC0 File Offset: 0x000AC1C0
		internal override int ColumnIndex(SQLiteStatement stmt, string columnName)
		{
			int num = this.ColumnCount(stmt);
			for (int i = 0; i < num; i++)
			{
				if (string.Compare(columnName, this.ColumnName(stmt, i), true, CultureInfo.InvariantCulture) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000B0DFC File Offset: 0x000AC1FC
		internal override string ColumnOriginalName(SQLiteStatement stmt, int index)
		{
			int nativestringlen;
			return SQLiteConvert.UTF8ToString(UnsafeNativeMethods.sqlite3_column_origin_name_interop(stmt._sqlite_stmt, index, out nativestringlen), nativestringlen);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000B0E24 File Offset: 0x000AC224
		internal override string ColumnDatabaseName(SQLiteStatement stmt, int index)
		{
			int nativestringlen;
			return SQLiteConvert.UTF8ToString(UnsafeNativeMethods.sqlite3_column_database_name_interop(stmt._sqlite_stmt, index, out nativestringlen), nativestringlen);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000B0E4C File Offset: 0x000AC24C
		internal override string ColumnTableName(SQLiteStatement stmt, int index)
		{
			int nativestringlen;
			return SQLiteConvert.UTF8ToString(UnsafeNativeMethods.sqlite3_column_table_name_interop(stmt._sqlite_stmt, index, out nativestringlen), nativestringlen);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000B0E74 File Offset: 0x000AC274
		internal override void ColumnMetaData(string dataBase, string table, string column, out string dataType, out string collateSequence, out bool notNull, out bool primaryKey, out bool autoIncrement)
		{
			IntPtr nativestring;
			IntPtr nativestring2;
			int num2;
			int num3;
			int num4;
			int nativestringlen;
			int nativestringlen2;
			int num = UnsafeNativeMethods.sqlite3_table_column_metadata_interop(this._sql, SQLiteConvert.ToUTF8(dataBase), SQLiteConvert.ToUTF8(table), SQLiteConvert.ToUTF8(column), out nativestring, out nativestring2, out num2, out num3, out num4, out nativestringlen, out nativestringlen2);
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
			dataType = SQLiteConvert.UTF8ToString(nativestring, nativestringlen);
			collateSequence = SQLiteConvert.UTF8ToString(nativestring2, nativestringlen2);
			notNull = (num2 == 1);
			primaryKey = (num3 == 1);
			autoIncrement = (num4 == 1);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000B0EF4 File Offset: 0x000AC2F4
		internal override double GetDouble(SQLiteStatement stmt, int index)
		{
			return UnsafeNativeMethods.sqlite3_column_double(stmt._sqlite_stmt, index);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000B0F14 File Offset: 0x000AC314
		internal override int GetInt32(SQLiteStatement stmt, int index)
		{
			return UnsafeNativeMethods.sqlite3_column_int(stmt._sqlite_stmt, index);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000B0F28 File Offset: 0x000AC328
		internal override long GetInt64(SQLiteStatement stmt, int index)
		{
			return UnsafeNativeMethods.sqlite3_column_int64(stmt._sqlite_stmt, index);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000B0F48 File Offset: 0x000AC348
		internal override string GetText(SQLiteStatement stmt, int index)
		{
			int nativestringlen;
			return SQLiteConvert.UTF8ToString(UnsafeNativeMethods.sqlite3_column_text_interop(stmt._sqlite_stmt, index, out nativestringlen), nativestringlen);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000B0F70 File Offset: 0x000AC370
		internal override DateTime GetDateTime(SQLiteStatement stmt, int index)
		{
			int len;
			return base.ToDateTime(UnsafeNativeMethods.sqlite3_column_text_interop(stmt._sqlite_stmt, index, out len), len);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000B0F98 File Offset: 0x000AC398
		internal override long GetBytes(SQLiteStatement stmt, int index, int nDataOffset, byte[] bDest, int nStart, int nLength)
		{
			int num = nLength;
			int num2 = UnsafeNativeMethods.sqlite3_column_bytes(stmt._sqlite_stmt, index);
			IntPtr intPtr = UnsafeNativeMethods.sqlite3_column_blob(stmt._sqlite_stmt, index);
			if (bDest == null)
			{
				return (long)num2;
			}
			if (num + nStart > bDest.Length)
			{
				num = bDest.Length - nStart;
			}
			if (num + nDataOffset > num2)
			{
				num = num2 - nDataOffset;
			}
			if (num > 0)
			{
				Marshal.Copy((IntPtr)(intPtr.ToInt32() + nDataOffset), bDest, nStart, num);
			}
			else
			{
				num = 0;
			}
			return (long)num;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x000B1014 File Offset: 0x000AC414
		internal override long GetChars(SQLiteStatement stmt, int index, int nDataOffset, char[] bDest, int nStart, int nLength)
		{
			int num = nLength;
			string text = this.GetText(stmt, index);
			int length = text.Length;
			if (bDest == null)
			{
				return (long)length;
			}
			if (num + nStart > bDest.Length)
			{
				num = bDest.Length - nStart;
			}
			if (num + nDataOffset > length)
			{
				num = length - nDataOffset;
			}
			if (num > 0)
			{
				text.CopyTo(nDataOffset, bDest, nStart, num);
			}
			else
			{
				num = 0;
			}
			return (long)num;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x000B106D File Offset: 0x000AC46D
		internal override bool IsNull(SQLiteStatement stmt, int index)
		{
			return this.ColumnAffinity(stmt, index) == TypeAffinity.Null;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000B107A File Offset: 0x000AC47A
		internal override int AggregateCount(IntPtr context)
		{
			return UnsafeNativeMethods.sqlite3_aggregate_count(context);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000B1084 File Offset: 0x000AC484
		internal override void CreateFunction(string strFunction, int nArgs, bool needCollSeq, SQLiteCallback func, SQLiteCallback funcstep, SQLiteFinalCallback funcfinal)
		{
			int num = UnsafeNativeMethods.sqlite3_create_function_interop(this._sql, SQLiteConvert.ToUTF8(strFunction), nArgs, 4, IntPtr.Zero, func, funcstep, funcfinal, needCollSeq ? 1 : 0);
			if (num == 0)
			{
				num = UnsafeNativeMethods.sqlite3_create_function_interop(this._sql, SQLiteConvert.ToUTF8(strFunction), nArgs, 1, IntPtr.Zero, func, funcstep, funcfinal, needCollSeq ? 1 : 0);
			}
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x000B10FC File Offset: 0x000AC4FC
		internal override void CreateCollation(string strCollation, SQLiteCollation func, SQLiteCollation func16)
		{
			int num = UnsafeNativeMethods.sqlite3_create_collation(this._sql, SQLiteConvert.ToUTF8(strCollation), 2, IntPtr.Zero, func16);
			if (num == 0)
			{
				UnsafeNativeMethods.sqlite3_create_collation(this._sql, SQLiteConvert.ToUTF8(strCollation), 1, IntPtr.Zero, func);
			}
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x000B115C File Offset: 0x000AC55C
		internal override int ContextCollateCompare(CollationEncodingEnum enc, IntPtr context, string s1, string s2)
		{
			Encoding encoding = null;
			switch (enc)
			{
			case CollationEncodingEnum.UTF8:
				encoding = Encoding.UTF8;
				break;
			case CollationEncodingEnum.UTF16LE:
				encoding = Encoding.Unicode;
				break;
			case CollationEncodingEnum.UTF16BE:
				encoding = Encoding.BigEndianUnicode;
				break;
			}
			byte[] bytes = encoding.GetBytes(s1);
			byte[] bytes2 = encoding.GetBytes(s2);
			return UnsafeNativeMethods.sqlite3_context_collcompare(context, bytes, bytes.Length, bytes2, bytes2.Length);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x000B11B8 File Offset: 0x000AC5B8
		internal override int ContextCollateCompare(CollationEncodingEnum enc, IntPtr context, char[] c1, char[] c2)
		{
			Encoding encoding = null;
			switch (enc)
			{
			case CollationEncodingEnum.UTF8:
				encoding = Encoding.UTF8;
				break;
			case CollationEncodingEnum.UTF16LE:
				encoding = Encoding.Unicode;
				break;
			case CollationEncodingEnum.UTF16BE:
				encoding = Encoding.BigEndianUnicode;
				break;
			}
			byte[] bytes = encoding.GetBytes(c1);
			byte[] bytes2 = encoding.GetBytes(c2);
			return UnsafeNativeMethods.sqlite3_context_collcompare(context, bytes, bytes.Length, bytes2, bytes2.Length);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000B1214 File Offset: 0x000AC614
		internal override CollationSequence GetCollationSequence(SQLiteFunction func, IntPtr context)
		{
			CollationSequence result = default(CollationSequence);
			int type;
			int encoding;
			int nativestringlen;
			IntPtr nativestring = UnsafeNativeMethods.sqlite3_context_collseq(context, out type, out encoding, out nativestringlen);
			result.Name = SQLiteConvert.UTF8ToString(nativestring, nativestringlen);
			result.Type = (CollationTypeEnum)type;
			result._func = func;
			result.Encoding = (CollationEncodingEnum)encoding;
			return result;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x000B1260 File Offset: 0x000AC660
		internal override long GetParamValueBytes(IntPtr p, int nDataOffset, byte[] bDest, int nStart, int nLength)
		{
			int num = nLength;
			int num2 = UnsafeNativeMethods.sqlite3_value_bytes(p);
			IntPtr intPtr = UnsafeNativeMethods.sqlite3_value_blob(p);
			if (bDest == null)
			{
				return (long)num2;
			}
			if (num + nStart > bDest.Length)
			{
				num = bDest.Length - nStart;
			}
			if (num + nDataOffset > num2)
			{
				num = num2 - nDataOffset;
			}
			if (num > 0)
			{
				Marshal.Copy((IntPtr)(intPtr.ToInt32() + nDataOffset), bDest, nStart, num);
			}
			else
			{
				num = 0;
			}
			return (long)num;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000B12C0 File Offset: 0x000AC6C0
		internal override double GetParamValueDouble(IntPtr ptr)
		{
			return UnsafeNativeMethods.sqlite3_value_double(ptr);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000B12D5 File Offset: 0x000AC6D5
		internal override int GetParamValueInt32(IntPtr ptr)
		{
			return UnsafeNativeMethods.sqlite3_value_int(ptr);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000B12E0 File Offset: 0x000AC6E0
		internal override long GetParamValueInt64(IntPtr ptr)
		{
			return UnsafeNativeMethods.sqlite3_value_int64(ptr);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000B12F8 File Offset: 0x000AC6F8
		internal override string GetParamValueText(IntPtr ptr)
		{
			int nativestringlen;
			return SQLiteConvert.UTF8ToString(UnsafeNativeMethods.sqlite3_value_text_interop(ptr, out nativestringlen), nativestringlen);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000B1313 File Offset: 0x000AC713
		internal override TypeAffinity GetParamValueType(IntPtr ptr)
		{
			return UnsafeNativeMethods.sqlite3_value_type(ptr);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000B131B File Offset: 0x000AC71B
		internal override void ReturnBlob(IntPtr context, byte[] value)
		{
			UnsafeNativeMethods.sqlite3_result_blob(context, value, value.Length, (IntPtr)(-1));
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000B132D File Offset: 0x000AC72D
		internal override void ReturnDouble(IntPtr context, double value)
		{
			UnsafeNativeMethods.sqlite3_result_double(context, value);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000B1336 File Offset: 0x000AC736
		internal override void ReturnError(IntPtr context, string value)
		{
			UnsafeNativeMethods.sqlite3_result_error(context, SQLiteConvert.ToUTF8(value), value.Length);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x000B134A File Offset: 0x000AC74A
		internal override void ReturnInt32(IntPtr context, int value)
		{
			UnsafeNativeMethods.sqlite3_result_int(context, value);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x000B1353 File Offset: 0x000AC753
		internal override void ReturnInt64(IntPtr context, long value)
		{
			UnsafeNativeMethods.sqlite3_result_int64(context, value);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000B135C File Offset: 0x000AC75C
		internal override void ReturnNull(IntPtr context)
		{
			UnsafeNativeMethods.sqlite3_result_null(context);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000B1364 File Offset: 0x000AC764
		internal override void ReturnText(IntPtr context, string value)
		{
			byte[] array = SQLiteConvert.ToUTF8(value);
			UnsafeNativeMethods.sqlite3_result_text(context, SQLiteConvert.ToUTF8(value), array.Length - 1, (IntPtr)(-1));
		}

		// Token: 0x06000200 RID: 512 RVA: 0x000B138F File Offset: 0x000AC78F
		internal override IntPtr AggregateContext(IntPtr context)
		{
			return UnsafeNativeMethods.sqlite3_aggregate_context(context, 1);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x000B1398 File Offset: 0x000AC798
		internal override void SetPassword(byte[] passwordBytes)
		{
			int num = UnsafeNativeMethods.sqlite3_key(this._sql, passwordBytes, passwordBytes.Length);
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x000B13CC File Offset: 0x000AC7CC
		internal override void ChangePassword(byte[] newPasswordBytes)
		{
			int num = UnsafeNativeMethods.sqlite3_rekey(this._sql, newPasswordBytes, (newPasswordBytes == null) ? 0 : newPasswordBytes.Length);
			if (num > 0)
			{
				throw new SQLiteException(num, this.SQLiteLastError());
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x000B1405 File Offset: 0x000AC805
		internal override void SetUpdateHook(SQLiteUpdateCallback func)
		{
			UnsafeNativeMethods.sqlite3_update_hook(this._sql, func, IntPtr.Zero);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000B141E File Offset: 0x000AC81E
		internal override void SetCommitHook(SQLiteCommitCallback func)
		{
			UnsafeNativeMethods.sqlite3_commit_hook(this._sql, func, IntPtr.Zero);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000B1437 File Offset: 0x000AC837
		internal override void SetRollbackHook(SQLiteRollbackCallback func)
		{
			UnsafeNativeMethods.sqlite3_rollback_hook(this._sql, func, IntPtr.Zero);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x000B1450 File Offset: 0x000AC850
		internal override object GetValue(SQLiteStatement stmt, int index, SQLiteType typ)
		{
			if (this.IsNull(stmt, index))
			{
				return DBNull.Value;
			}
			TypeAffinity typeAffinity = typ.Affinity;
			Type type = null;
			if (typ.Type != DbType.Object)
			{
				type = SQLiteConvert.SQLiteTypeToType(typ);
				typeAffinity = SQLiteConvert.TypeToAffinity(type);
			}
			TypeAffinity typeAffinity2 = typeAffinity;
			switch (typeAffinity2)
			{
			case TypeAffinity.Int64:
				if (type == null)
				{
					return this.GetInt64(stmt, index);
				}
				return Convert.ChangeType(this.GetInt64(stmt, index), type, null);
			case TypeAffinity.Double:
				if (type == null)
				{
					return this.GetDouble(stmt, index);
				}
				return Convert.ChangeType(this.GetDouble(stmt, index), type, null);
			case TypeAffinity.Text:
				break;
			case TypeAffinity.Blob:
			{
				if (typ.Type == DbType.Guid && typ.Affinity == TypeAffinity.Text)
				{
					return new Guid(this.GetText(stmt, index));
				}
				int num = (int)this.GetBytes(stmt, index, 0, null, 0, 0);
				byte[] array = new byte[num];
				this.GetBytes(stmt, index, 0, array, 0, num);
				if (typ.Type == DbType.Guid && num == 16)
				{
					return new Guid(array);
				}
				return array;
			}
			default:
				if (typeAffinity2 == TypeAffinity.DateTime)
				{
					return this.GetDateTime(stmt, index);
				}
				break;
			}
			return this.GetText(stmt, index);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000B157C File Offset: 0x000AC97C
		internal override int GetCursorForTable(SQLiteStatement stmt, int db, int rootPage)
		{
			return UnsafeNativeMethods.sqlite3_table_cursor(stmt._sqlite_stmt, db, rootPage);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000B1590 File Offset: 0x000AC990
		internal override long GetRowIdForCursor(SQLiteStatement stmt, int cursor)
		{
			long result;
			if (UnsafeNativeMethods.sqlite3_cursor_rowid(stmt._sqlite_stmt, cursor, out result) == 0)
			{
				return result;
			}
			return 0L;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000B15B8 File Offset: 0x000AC9B8
		internal override void GetIndexColumnExtendedInfo(string database, string index, string column, out int sortMode, out int onError, out string collationSequence)
		{
			IntPtr nativestring;
			int nativestringlen;
			int num = UnsafeNativeMethods.sqlite3_index_column_info_interop(this._sql, SQLiteConvert.ToUTF8(database), SQLiteConvert.ToUTF8(index), SQLiteConvert.ToUTF8(column), out sortMode, out onError, out nativestring, out nativestringlen);
			if (num != 0)
			{
				throw new SQLiteException(num, "");
			}
			collationSequence = SQLiteConvert.UTF8ToString(nativestring, nativestringlen);
		}

		// Token: 0x0400009D RID: 157
		protected SQLiteConnectionHandle _sql;

		// Token: 0x0400009E RID: 158
		protected string _fileName;

		// Token: 0x0400009F RID: 159
		protected bool _usePool;

		// Token: 0x040000A0 RID: 160
		protected int _poolVersion;

		// Token: 0x040000A1 RID: 161
		private bool _buildingSchema;

		// Token: 0x040000A2 RID: 162
		protected SQLiteFunction[] _functionsArray;
	}
}
