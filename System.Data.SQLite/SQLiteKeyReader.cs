using System;
using System.Collections.Generic;
using System.Data.Common;

namespace System.Data.SQLite
{
	// Token: 0x0200000D RID: 13
	internal sealed class SQLiteKeyReader : IDisposable
	{
		// Token: 0x06000088 RID: 136 RVA: 0x000ABEE0 File Offset: 0x000A72E0
		internal SQLiteKeyReader(SQLiteConnection cnn, SQLiteDataReader reader, SQLiteStatement stmt)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			Dictionary<string, List<string>> dictionary2 = new Dictionary<string, List<string>>();
			List<SQLiteKeyReader.KeyInfo> list = new List<SQLiteKeyReader.KeyInfo>();
			this._stmt = stmt;
			using (DataTable schema = cnn.GetSchema("Catalogs"))
			{
				foreach (object obj in schema.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dictionary.Add((string)dataRow["CATALOG_NAME"], Convert.ToInt32(dataRow["ID"]));
				}
			}
			using (DataTable schemaTable = reader.GetSchemaTable(false, false))
			{
				foreach (object obj2 in schemaTable.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (dataRow2[SchemaTableOptionalColumn.BaseCatalogName] != DBNull.Value)
					{
						string key = (string)dataRow2[SchemaTableOptionalColumn.BaseCatalogName];
						string item = (string)dataRow2[SchemaTableColumn.BaseTableName];
						List<string> list2;
						if (!dictionary2.ContainsKey(key))
						{
							list2 = new List<string>();
							dictionary2.Add(key, list2);
						}
						else
						{
							list2 = dictionary2[key];
						}
						if (!list2.Contains(item))
						{
							list2.Add(item);
						}
					}
				}
				foreach (KeyValuePair<string, List<string>> keyValuePair in dictionary2)
				{
					for (int i = 0; i < keyValuePair.Value.Count; i++)
					{
						string text = keyValuePair.Value[i];
						DataRow dataRow3 = null;
						using (DataTable schema2 = cnn.GetSchema("Indexes", new string[]
						{
							keyValuePair.Key,
							null,
							text
						}))
						{
							int num = 0;
							while (num < 2 && dataRow3 == null)
							{
								foreach (object obj3 in schema2.Rows)
								{
									DataRow dataRow4 = (DataRow)obj3;
									if (num == 0 && (bool)dataRow4["PRIMARY_KEY"])
									{
										dataRow3 = dataRow4;
										break;
									}
									if (num == 1 && (bool)dataRow4["UNIQUE"])
									{
										dataRow3 = dataRow4;
										break;
									}
								}
								num++;
							}
							if (dataRow3 == null)
							{
								keyValuePair.Value.RemoveAt(i);
								i--;
							}
							else
							{
								using (DataTable schema3 = cnn.GetSchema("Tables", new string[]
								{
									keyValuePair.Key,
									null,
									text
								}))
								{
									int database = dictionary[keyValuePair.Key];
									int rootPage = Convert.ToInt32(schema3.Rows[0]["TABLE_ROOTPAGE"]);
									int cursorForTable = stmt._sql.GetCursorForTable(stmt, database, rootPage);
									using (DataTable schema4 = cnn.GetSchema("IndexColumns", new string[]
									{
										keyValuePair.Key,
										null,
										text,
										(string)dataRow3["INDEX_NAME"]
									}))
									{
										SQLiteKeyReader.KeyQuery query = null;
										List<string> list3 = new List<string>();
										for (int j = 0; j < schema4.Rows.Count; j++)
										{
											bool flag = true;
											foreach (object obj4 in schemaTable.Rows)
											{
												DataRow dataRow5 = (DataRow)obj4;
												if (!dataRow5.IsNull(SchemaTableColumn.BaseColumnName) && (string)dataRow5[SchemaTableColumn.BaseColumnName] == (string)schema4.Rows[j]["COLUMN_NAME"] && (string)dataRow5[SchemaTableColumn.BaseTableName] == text && (string)dataRow5[SchemaTableOptionalColumn.BaseCatalogName] == keyValuePair.Key)
												{
													schema4.Rows.RemoveAt(j);
													j--;
													flag = false;
													break;
												}
											}
											if (flag)
											{
												list3.Add((string)schema4.Rows[j]["COLUMN_NAME"]);
											}
										}
										if ((string)dataRow3["INDEX_NAME"] != "sqlite_master_PK_" + text && list3.Count > 0)
										{
											string[] array = new string[list3.Count];
											list3.CopyTo(array);
											query = new SQLiteKeyReader.KeyQuery(cnn, keyValuePair.Key, text, array);
										}
										for (int k = 0; k < schema4.Rows.Count; k++)
										{
											string columnName = (string)schema4.Rows[k]["COLUMN_NAME"];
											list.Add(new SQLiteKeyReader.KeyInfo
											{
												rootPage = rootPage,
												cursor = cursorForTable,
												database = database,
												databaseName = keyValuePair.Key,
												tableName = text,
												columnName = columnName,
												query = query,
												column = k
											});
										}
									}
								}
							}
						}
					}
				}
			}
			this._keyInfo = new SQLiteKeyReader.KeyInfo[list.Count];
			list.CopyTo(this._keyInfo);
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000AC598 File Offset: 0x000A7998
		internal int Count
		{
			get
			{
				if (this._keyInfo != null)
				{
					return this._keyInfo.Length;
				}
				return 0;
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000AC5AC File Offset: 0x000A79AC
		internal void Sync(int i)
		{
			this.Sync();
			if (this._keyInfo[i].cursor == -1)
			{
				throw new InvalidCastException();
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000AC5D0 File Offset: 0x000A79D0
		internal void Sync()
		{
			if (this._isValid)
			{
				return;
			}
			SQLiteKeyReader.KeyQuery keyQuery = null;
			for (int i = 0; i < this._keyInfo.Length; i++)
			{
				if (this._keyInfo[i].query == null || this._keyInfo[i].query != keyQuery)
				{
					keyQuery = this._keyInfo[i].query;
					if (keyQuery != null)
					{
						keyQuery.Sync(this._stmt._sql.GetRowIdForCursor(this._stmt, this._keyInfo[i].cursor));
					}
				}
			}
			this._isValid = true;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000AC66C File Offset: 0x000A7A6C
		internal void Reset()
		{
			this._isValid = false;
			if (this._keyInfo == null)
			{
				return;
			}
			for (int i = 0; i < this._keyInfo.Length; i++)
			{
				if (this._keyInfo[i].query != null)
				{
					this._keyInfo[i].query.IsValid = false;
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000AC6C8 File Offset: 0x000A7AC8
		public void Dispose()
		{
			this._stmt = null;
			if (this._keyInfo == null)
			{
				return;
			}
			for (int i = 0; i < this._keyInfo.Length; i++)
			{
				if (this._keyInfo[i].query != null)
				{
					this._keyInfo[i].query.Dispose();
				}
			}
			this._keyInfo = null;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000AC728 File Offset: 0x000A7B28
		internal string GetDataTypeName(int i)
		{
			this.Sync();
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetDataTypeName(this._keyInfo[i].column);
			}
			return "integer";
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000AC780 File Offset: 0x000A7B80
		internal Type GetFieldType(int i)
		{
			this.Sync();
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetFieldType(this._keyInfo[i].column);
			}
			return typeof(long);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000AC7DD File Offset: 0x000A7BDD
		internal string GetName(int i)
		{
			return this._keyInfo[i].columnName;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000AC7F0 File Offset: 0x000A7BF0
		internal int GetOrdinal(string name)
		{
			for (int i = 0; i < this._keyInfo.Length; i++)
			{
				if (string.Compare(name, this._keyInfo[i].columnName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000AC830 File Offset: 0x000A7C30
		internal bool GetBoolean(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetBoolean(this._keyInfo[i].column);
			}
			throw new InvalidCastException();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000AC88C File Offset: 0x000A7C8C
		internal byte GetByte(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetByte(this._keyInfo[i].column);
			}
			throw new InvalidCastException();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000AC8E8 File Offset: 0x000A7CE8
		internal long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetBytes(this._keyInfo[i].column, fieldOffset, buffer, bufferoffset, length);
			}
			throw new InvalidCastException();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000AC948 File Offset: 0x000A7D48
		internal char GetChar(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetChar(this._keyInfo[i].column);
			}
			throw new InvalidCastException();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000AC9A4 File Offset: 0x000A7DA4
		internal long GetChars(int i, long fieldOffset, char[] buffer, int bufferoffset, int length)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetChars(this._keyInfo[i].column, fieldOffset, buffer, bufferoffset, length);
			}
			throw new InvalidCastException();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000ACA04 File Offset: 0x000A7E04
		internal DateTime GetDateTime(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetDateTime(this._keyInfo[i].column);
			}
			throw new InvalidCastException();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000ACA60 File Offset: 0x000A7E60
		internal decimal GetDecimal(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetDecimal(this._keyInfo[i].column);
			}
			throw new InvalidCastException();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000ACABC File Offset: 0x000A7EBC
		internal double GetDouble(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetDouble(this._keyInfo[i].column);
			}
			throw new InvalidCastException();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000ACB18 File Offset: 0x000A7F18
		internal float GetFloat(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetFloat(this._keyInfo[i].column);
			}
			throw new InvalidCastException();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000ACB74 File Offset: 0x000A7F74
		internal Guid GetGuid(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetGuid(this._keyInfo[i].column);
			}
			throw new InvalidCastException();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000ACBD0 File Offset: 0x000A7FD0
		internal short GetInt16(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetInt16(this._keyInfo[i].column);
			}
			long rowIdForCursor = this._stmt._sql.GetRowIdForCursor(this._stmt, this._keyInfo[i].cursor);
			if (rowIdForCursor == 0L)
			{
				throw new InvalidCastException();
			}
			return Convert.ToInt16(rowIdForCursor);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000ACC60 File Offset: 0x000A8060
		internal int GetInt32(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetInt32(this._keyInfo[i].column);
			}
			long rowIdForCursor = this._stmt._sql.GetRowIdForCursor(this._stmt, this._keyInfo[i].cursor);
			if (rowIdForCursor == 0L)
			{
				throw new InvalidCastException();
			}
			return Convert.ToInt32(rowIdForCursor);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000ACCF0 File Offset: 0x000A80F0
		internal long GetInt64(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetInt64(this._keyInfo[i].column);
			}
			long rowIdForCursor = this._stmt._sql.GetRowIdForCursor(this._stmt, this._keyInfo[i].cursor);
			if (rowIdForCursor == 0L)
			{
				throw new InvalidCastException();
			}
			return Convert.ToInt64(rowIdForCursor);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000ACD80 File Offset: 0x000A8180
		internal string GetString(int i)
		{
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetString(this._keyInfo[i].column);
			}
			throw new InvalidCastException();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000ACDDC File Offset: 0x000A81DC
		internal object GetValue(int i)
		{
			if (this._keyInfo[i].cursor == -1)
			{
				return DBNull.Value;
			}
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.GetValue(this._keyInfo[i].column);
			}
			if (this.IsDBNull(i))
			{
				return DBNull.Value;
			}
			return this.GetInt64(i);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000ACE68 File Offset: 0x000A8268
		internal bool IsDBNull(int i)
		{
			if (this._keyInfo[i].cursor == -1)
			{
				return true;
			}
			this.Sync(i);
			if (this._keyInfo[i].query != null)
			{
				return this._keyInfo[i].query._reader.IsDBNull(this._keyInfo[i].column);
			}
			return this._stmt._sql.GetRowIdForCursor(this._stmt, this._keyInfo[i].cursor) == 0L;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000ACF00 File Offset: 0x000A8300
		internal void AppendSchemaTable(DataTable tbl)
		{
			SQLiteKeyReader.KeyQuery keyQuery = null;
			for (int i = 0; i < this._keyInfo.Length; i++)
			{
				if (this._keyInfo[i].query == null || this._keyInfo[i].query != keyQuery)
				{
					keyQuery = this._keyInfo[i].query;
					if (keyQuery == null)
					{
						DataRow dataRow = tbl.NewRow();
						dataRow[SchemaTableColumn.ColumnName] = this._keyInfo[i].columnName;
						dataRow[SchemaTableColumn.ColumnOrdinal] = tbl.Rows.Count;
						dataRow[SchemaTableColumn.ColumnSize] = 8;
						dataRow[SchemaTableColumn.NumericPrecision] = 255;
						dataRow[SchemaTableColumn.NumericScale] = 255;
						dataRow[SchemaTableColumn.ProviderType] = DbType.Int64;
						dataRow[SchemaTableColumn.IsLong] = false;
						dataRow[SchemaTableColumn.AllowDBNull] = false;
						dataRow[SchemaTableOptionalColumn.IsReadOnly] = false;
						dataRow[SchemaTableOptionalColumn.IsRowVersion] = false;
						dataRow[SchemaTableColumn.IsUnique] = false;
						dataRow[SchemaTableColumn.IsKey] = true;
						dataRow[SchemaTableColumn.DataType] = typeof(long);
						dataRow[SchemaTableOptionalColumn.IsHidden] = true;
						dataRow[SchemaTableColumn.BaseColumnName] = this._keyInfo[i].columnName;
						dataRow[SchemaTableColumn.IsExpression] = false;
						dataRow[SchemaTableColumn.IsAliased] = false;
						dataRow[SchemaTableColumn.BaseTableName] = this._keyInfo[i].tableName;
						dataRow[SchemaTableOptionalColumn.BaseCatalogName] = this._keyInfo[i].databaseName;
						dataRow[SchemaTableOptionalColumn.IsAutoIncrement] = true;
						dataRow["DataTypeName"] = "integer";
						tbl.Rows.Add(dataRow);
					}
					else
					{
						keyQuery.Sync(0L);
						using (DataTable schemaTable = keyQuery._reader.GetSchemaTable())
						{
							foreach (object obj in schemaTable.Rows)
							{
								DataRow dataRow2 = (DataRow)obj;
								object[] itemArray = dataRow2.ItemArray;
								DataRow dataRow3 = tbl.Rows.Add(itemArray);
								dataRow3[SchemaTableOptionalColumn.IsHidden] = true;
								dataRow3[SchemaTableColumn.ColumnOrdinal] = tbl.Rows.Count - 1;
							}
						}
					}
				}
			}
		}

		// Token: 0x04000041 RID: 65
		private SQLiteKeyReader.KeyInfo[] _keyInfo;

		// Token: 0x04000042 RID: 66
		private SQLiteStatement _stmt;

		// Token: 0x04000043 RID: 67
		private bool _isValid;

		// Token: 0x0200000E RID: 14
		private struct KeyInfo
		{
			// Token: 0x04000044 RID: 68
			internal string databaseName;

			// Token: 0x04000045 RID: 69
			internal string tableName;

			// Token: 0x04000046 RID: 70
			internal string columnName;

			// Token: 0x04000047 RID: 71
			internal int database;

			// Token: 0x04000048 RID: 72
			internal int rootPage;

			// Token: 0x04000049 RID: 73
			internal int cursor;

			// Token: 0x0400004A RID: 74
			internal SQLiteKeyReader.KeyQuery query;

			// Token: 0x0400004B RID: 75
			internal int column;
		}

		// Token: 0x0200000F RID: 15
		private sealed class KeyQuery : IDisposable
		{
			// Token: 0x060000A3 RID: 163 RVA: 0x000AD1EC File Offset: 0x000A85EC
			internal KeyQuery(SQLiteConnection cnn, string database, string table, params string[] columns)
			{
				using (SQLiteCommandBuilder sqliteCommandBuilder = new SQLiteCommandBuilder())
				{
					this._command = cnn.CreateCommand();
					for (int i = 0; i < columns.Length; i++)
					{
						columns[i] = sqliteCommandBuilder.QuoteIdentifier(columns[i]);
					}
				}
				this._command.CommandText = string.Format("SELECT {0} FROM [{1}].[{2}] WHERE ROWID = ?", string.Join(",", columns), database, table);
				this._command.Parameters.AddWithValue(null, 0L);
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x060000A4 RID: 164 RVA: 0x000AD288 File Offset: 0x000A8688
			// (set) Token: 0x060000A5 RID: 165 RVA: 0x000AD296 File Offset: 0x000A8696
			internal bool IsValid
			{
				get
				{
					return this._reader != null;
				}
				set
				{
					if (value)
					{
						throw new ArgumentException();
					}
					if (this._reader != null)
					{
						this._reader.Dispose();
						this._reader = null;
					}
				}
			}

			// Token: 0x060000A6 RID: 166 RVA: 0x000AD2BC File Offset: 0x000A86BC
			internal void Sync(long rowid)
			{
				this.IsValid = false;
				this._command.Parameters[0].Value = rowid;
				this._reader = this._command.ExecuteReader();
				this._reader.Read();
			}

			// Token: 0x060000A7 RID: 167 RVA: 0x000AD309 File Offset: 0x000A8709
			public void Dispose()
			{
				this.IsValid = false;
				if (this._command != null)
				{
					this._command.Dispose();
				}
				this._command = null;
			}

			// Token: 0x0400004C RID: 76
			private SQLiteCommand _command;

			// Token: 0x0400004D RID: 77
			internal SQLiteDataReader _reader;
		}
	}
}
