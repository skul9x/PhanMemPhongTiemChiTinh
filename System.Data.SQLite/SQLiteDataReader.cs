using System;
using System.Collections;
using System.Data.Common;
using System.Globalization;

namespace System.Data.SQLite
{
	// Token: 0x0200001B RID: 27
	public sealed class SQLiteDataReader : DbDataReader
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x000ADC74 File Offset: 0x000A9074
		internal SQLiteDataReader(SQLiteCommand cmd, CommandBehavior behave)
		{
			this._command = cmd;
			this._version = this._command.Connection._version;
			this._commandBehavior = behave;
			this._activeStatementIndex = -1;
			this._activeStatement = null;
			this._rowsAffected = -1;
			this._fieldCount = 0;
			if (this._command != null)
			{
				this.NextResult();
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000ADCD6 File Offset: 0x000A90D6
		internal void Cancel()
		{
			this._version = 0L;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000ADCE0 File Offset: 0x000A90E0
		public override void Close()
		{
			try
			{
				if (this._command != null)
				{
					try
					{
						try
						{
							if (this._version != 0L)
							{
								try
								{
									while (this.NextResult())
									{
									}
								}
								catch
								{
								}
							}
							this._command.ClearDataReader();
						}
						finally
						{
							if ((this._commandBehavior & CommandBehavior.CloseConnection) != CommandBehavior.Default && this._command.Connection != null)
							{
								this._command.Connection.Close();
							}
						}
					}
					finally
					{
						if (this._disposeCommand)
						{
							this._command.Dispose();
						}
					}
				}
				this._command = null;
				this._activeStatement = null;
				this._fieldTypeArray = null;
			}
			finally
			{
				if (this._keyInfo != null)
				{
					this._keyInfo.Dispose();
					this._keyInfo = null;
				}
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000ADDC0 File Offset: 0x000A91C0
		private void CheckClosed()
		{
			if (this._command == null)
			{
				throw new InvalidOperationException("DataReader has been closed");
			}
			if (this._version == 0L)
			{
				throw new SQLiteException(4, "Execution was aborted by the user");
			}
			if (this._command.Connection.State != ConnectionState.Open || this._command.Connection._version != this._version)
			{
				throw new InvalidOperationException("Connection was closed, statement was terminated");
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000ADE2C File Offset: 0x000A922C
		private void CheckValidRow()
		{
			if (this._readingState != 0)
			{
				throw new InvalidOperationException("No current row");
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000ADE41 File Offset: 0x000A9241
		public override IEnumerator GetEnumerator()
		{
			return new DbEnumerator(this, (this._commandBehavior & CommandBehavior.CloseConnection) == CommandBehavior.CloseConnection);
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000ADE56 File Offset: 0x000A9256
		public override int Depth
		{
			get
			{
				this.CheckClosed();
				return 0;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x000ADE5F File Offset: 0x000A925F
		public override int FieldCount
		{
			get
			{
				this.CheckClosed();
				if (this._keyInfo == null)
				{
					return this._fieldCount;
				}
				return this._fieldCount + this._keyInfo.Count;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000ADE88 File Offset: 0x000A9288
		public override int VisibleFieldCount
		{
			get
			{
				this.CheckClosed();
				return this._fieldCount;
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000ADE98 File Offset: 0x000A9298
		private TypeAffinity VerifyType(int i, DbType typ)
		{
			this.CheckClosed();
			this.CheckValidRow();
			TypeAffinity affinity = this.GetSQLiteType(i).Affinity;
			switch (affinity)
			{
			case TypeAffinity.Int64:
				if (typ == DbType.Int16)
				{
					return affinity;
				}
				if (typ == DbType.Int32)
				{
					return affinity;
				}
				if (typ == DbType.Int64)
				{
					return affinity;
				}
				if (typ == DbType.Boolean)
				{
					return affinity;
				}
				if (typ == DbType.Byte)
				{
					return affinity;
				}
				if (typ == DbType.DateTime)
				{
					return affinity;
				}
				if (typ == DbType.Single)
				{
					return affinity;
				}
				if (typ == DbType.Double)
				{
					return affinity;
				}
				if (typ == DbType.Decimal)
				{
					return affinity;
				}
				break;
			case TypeAffinity.Double:
				if (typ == DbType.Single)
				{
					return affinity;
				}
				if (typ == DbType.Double)
				{
					return affinity;
				}
				if (typ == DbType.Decimal)
				{
					return affinity;
				}
				if (typ == DbType.DateTime)
				{
					return affinity;
				}
				break;
			case TypeAffinity.Text:
				if (typ == DbType.SByte)
				{
					return affinity;
				}
				if (typ == DbType.String)
				{
					return affinity;
				}
				if (typ == DbType.SByte)
				{
					return affinity;
				}
				if (typ == DbType.Guid)
				{
					return affinity;
				}
				if (typ == DbType.DateTime)
				{
					return affinity;
				}
				if (typ == DbType.Decimal)
				{
					return affinity;
				}
				break;
			case TypeAffinity.Blob:
				if (typ == DbType.Guid)
				{
					return affinity;
				}
				if (typ == DbType.String)
				{
					return affinity;
				}
				if (typ == DbType.Binary)
				{
					return affinity;
				}
				break;
			}
			throw new InvalidCastException();
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000ADF74 File Offset: 0x000A9374
		public override bool GetBoolean(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetBoolean(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.Boolean);
			return Convert.ToBoolean(this.GetValue(i), CultureInfo.CurrentCulture);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000ADFC0 File Offset: 0x000A93C0
		public override byte GetByte(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetByte(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.Byte);
			return Convert.ToByte(this._activeStatement._sql.GetInt32(this._activeStatement, i));
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000AE018 File Offset: 0x000A9418
		public override long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetBytes(i - this.VisibleFieldCount, fieldOffset, buffer, bufferoffset, length);
			}
			this.VerifyType(i, DbType.Binary);
			return this._activeStatement._sql.GetBytes(this._activeStatement, i, (int)fieldOffset, buffer, bufferoffset, length);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000AE078 File Offset: 0x000A9478
		public override char GetChar(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetChar(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.SByte);
			return Convert.ToChar(this._activeStatement._sql.GetInt32(this._activeStatement, i));
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000AE0D0 File Offset: 0x000A94D0
		public override long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetChars(i - this.VisibleFieldCount, fieldoffset, buffer, bufferoffset, length);
			}
			this.VerifyType(i, DbType.String);
			return this._activeStatement._sql.GetChars(this._activeStatement, i, (int)fieldoffset, buffer, bufferoffset, length);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000AE130 File Offset: 0x000A9530
		public override string GetDataTypeName(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetDataTypeName(i - this.VisibleFieldCount);
			}
			SQLiteType sqliteType = this.GetSQLiteType(i);
			if (sqliteType.Type == DbType.Object)
			{
				return SQLiteConvert.SQLiteTypeToType(sqliteType).Name;
			}
			return this._activeStatement._sql.ColumnType(this._activeStatement, i, out sqliteType.Affinity);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000AE1A0 File Offset: 0x000A95A0
		public override DateTime GetDateTime(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetDateTime(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.DateTime);
			return this._activeStatement._sql.GetDateTime(this._activeStatement, i);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000AE1F4 File Offset: 0x000A95F4
		public override decimal GetDecimal(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetDecimal(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.Decimal);
			return Convert.ToDecimal(this._activeStatement._sql.GetText(this._activeStatement, i), CultureInfo.InvariantCulture);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000AE250 File Offset: 0x000A9650
		public override double GetDouble(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetDouble(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.Double);
			return this._activeStatement._sql.GetDouble(this._activeStatement, i);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000AE2A2 File Offset: 0x000A96A2
		public override Type GetFieldType(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetFieldType(i - this.VisibleFieldCount);
			}
			return SQLiteConvert.SQLiteTypeToType(this.GetSQLiteType(i));
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000AE2D8 File Offset: 0x000A96D8
		public override float GetFloat(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetFloat(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.Single);
			return Convert.ToSingle(this._activeStatement._sql.GetDouble(this._activeStatement, i));
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000AE330 File Offset: 0x000A9730
		public override Guid GetGuid(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetGuid(i - this.VisibleFieldCount);
			}
			TypeAffinity typeAffinity = this.VerifyType(i, DbType.Guid);
			if (typeAffinity == TypeAffinity.Blob)
			{
				byte[] array = new byte[16];
				this._activeStatement._sql.GetBytes(this._activeStatement, i, 0, array, 0, 16);
				return new Guid(array);
			}
			return new Guid(this._activeStatement._sql.GetText(this._activeStatement, i));
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000AE3B8 File Offset: 0x000A97B8
		public override short GetInt16(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetInt16(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.Int16);
			return Convert.ToInt16(this._activeStatement._sql.GetInt32(this._activeStatement, i));
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000AE410 File Offset: 0x000A9810
		public override int GetInt32(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetInt32(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.Int32);
			return this._activeStatement._sql.GetInt32(this._activeStatement, i);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000AE464 File Offset: 0x000A9864
		public override long GetInt64(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetInt64(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.Int64);
			return this._activeStatement._sql.GetInt64(this._activeStatement, i);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000AE4B7 File Offset: 0x000A98B7
		public override string GetName(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetName(i - this.VisibleFieldCount);
			}
			return this._activeStatement._sql.ColumnName(this._activeStatement, i);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000AE4F8 File Offset: 0x000A98F8
		public override int GetOrdinal(string name)
		{
			this.CheckClosed();
			int num = this._activeStatement._sql.ColumnIndex(this._activeStatement, name);
			if (num == -1 && this._keyInfo != null)
			{
				num = this._keyInfo.GetOrdinal(name);
				if (num > -1)
				{
					num += this.VisibleFieldCount;
				}
			}
			return num;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000AE54A File Offset: 0x000A994A
		public override DataTable GetSchemaTable()
		{
			return this.GetSchemaTable(true, false);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000AE554 File Offset: 0x000A9954
		internal DataTable GetSchemaTable(bool wantUniqueInfo, bool wantDefaultValue)
		{
			this.CheckClosed();
			DataTable dataTable = new DataTable("SchemaTable");
			DataTable dataTable2 = null;
			string b = "";
			string b2 = "";
			string text = "";
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add(SchemaTableColumn.ColumnName, typeof(string));
			dataTable.Columns.Add(SchemaTableColumn.ColumnOrdinal, typeof(int));
			dataTable.Columns.Add(SchemaTableColumn.ColumnSize, typeof(int));
			dataTable.Columns.Add(SchemaTableColumn.NumericPrecision, typeof(short));
			dataTable.Columns.Add(SchemaTableColumn.NumericScale, typeof(short));
			dataTable.Columns.Add(SchemaTableColumn.IsUnique, typeof(bool));
			dataTable.Columns.Add(SchemaTableColumn.IsKey, typeof(bool));
			dataTable.Columns.Add(SchemaTableOptionalColumn.BaseServerName, typeof(string));
			dataTable.Columns.Add(SchemaTableOptionalColumn.BaseCatalogName, typeof(string));
			dataTable.Columns.Add(SchemaTableColumn.BaseColumnName, typeof(string));
			dataTable.Columns.Add(SchemaTableColumn.BaseSchemaName, typeof(string));
			dataTable.Columns.Add(SchemaTableColumn.BaseTableName, typeof(string));
			dataTable.Columns.Add(SchemaTableColumn.DataType, typeof(Type));
			dataTable.Columns.Add(SchemaTableColumn.AllowDBNull, typeof(bool));
			dataTable.Columns.Add(SchemaTableColumn.ProviderType, typeof(int));
			dataTable.Columns.Add(SchemaTableColumn.IsAliased, typeof(bool));
			dataTable.Columns.Add(SchemaTableColumn.IsExpression, typeof(bool));
			dataTable.Columns.Add(SchemaTableOptionalColumn.IsAutoIncrement, typeof(bool));
			dataTable.Columns.Add(SchemaTableOptionalColumn.IsRowVersion, typeof(bool));
			dataTable.Columns.Add(SchemaTableOptionalColumn.IsHidden, typeof(bool));
			dataTable.Columns.Add(SchemaTableColumn.IsLong, typeof(bool));
			dataTable.Columns.Add(SchemaTableOptionalColumn.IsReadOnly, typeof(bool));
			dataTable.Columns.Add(SchemaTableOptionalColumn.ProviderSpecificDataType, typeof(Type));
			dataTable.Columns.Add(SchemaTableOptionalColumn.DefaultValue, typeof(object));
			dataTable.Columns.Add("DataTypeName", typeof(string));
			dataTable.Columns.Add("CollationType", typeof(string));
			dataTable.BeginLoadData();
			for (int i = 0; i < this._fieldCount; i++)
			{
				DataRow dataRow = dataTable.NewRow();
				DbType type = this.GetSQLiteType(i).Type;
				dataRow[SchemaTableColumn.ColumnName] = this.GetName(i);
				dataRow[SchemaTableColumn.ColumnOrdinal] = i;
				dataRow[SchemaTableColumn.ColumnSize] = SQLiteConvert.DbTypeToColumnSize(type);
				dataRow[SchemaTableColumn.NumericPrecision] = SQLiteConvert.DbTypeToNumericPrecision(type);
				dataRow[SchemaTableColumn.NumericScale] = SQLiteConvert.DbTypeToNumericScale(type);
				dataRow[SchemaTableColumn.ProviderType] = this.GetSQLiteType(i).Type;
				dataRow[SchemaTableColumn.IsLong] = false;
				dataRow[SchemaTableColumn.AllowDBNull] = true;
				dataRow[SchemaTableOptionalColumn.IsReadOnly] = false;
				dataRow[SchemaTableOptionalColumn.IsRowVersion] = false;
				dataRow[SchemaTableColumn.IsUnique] = false;
				dataRow[SchemaTableColumn.IsKey] = false;
				dataRow[SchemaTableOptionalColumn.IsAutoIncrement] = false;
				dataRow[SchemaTableColumn.DataType] = this.GetFieldType(i);
				dataRow[SchemaTableOptionalColumn.IsHidden] = false;
				text = this._command.Connection._sql.ColumnOriginalName(this._activeStatement, i);
				if (!string.IsNullOrEmpty(text))
				{
					dataRow[SchemaTableColumn.BaseColumnName] = text;
				}
				dataRow[SchemaTableColumn.IsExpression] = string.IsNullOrEmpty(text);
				dataRow[SchemaTableColumn.IsAliased] = (string.Compare(this.GetName(i), text, true, CultureInfo.InvariantCulture) != 0);
				string value = this._command.Connection._sql.ColumnTableName(this._activeStatement, i);
				if (!string.IsNullOrEmpty(value))
				{
					dataRow[SchemaTableColumn.BaseTableName] = value;
				}
				value = this._command.Connection._sql.ColumnDatabaseName(this._activeStatement, i);
				if (!string.IsNullOrEmpty(value))
				{
					dataRow[SchemaTableOptionalColumn.BaseCatalogName] = value;
				}
				string text2 = null;
				if (!string.IsNullOrEmpty(text))
				{
					string value2;
					bool flag;
					bool flag2;
					bool flag3;
					this._command.Connection._sql.ColumnMetaData((string)dataRow[SchemaTableOptionalColumn.BaseCatalogName], (string)dataRow[SchemaTableColumn.BaseTableName], text, out text2, out value2, out flag, out flag2, out flag3);
					if (flag || flag2)
					{
						dataRow[SchemaTableColumn.AllowDBNull] = false;
					}
					dataRow[SchemaTableColumn.IsKey] = flag2;
					dataRow[SchemaTableOptionalColumn.IsAutoIncrement] = flag3;
					dataRow["CollationType"] = value2;
					string[] array = text2.Split(new char[]
					{
						'('
					});
					if (array.Length > 1)
					{
						text2 = array[0];
						array = array[1].Split(new char[]
						{
							')'
						});
						if (array.Length > 1)
						{
							array = array[0].Split(new char[]
							{
								',',
								'.'
							});
							if (this.GetSQLiteType(i).Type == DbType.String || this.GetSQLiteType(i).Type == DbType.Binary)
							{
								dataRow[SchemaTableColumn.ColumnSize] = Convert.ToInt32(array[0], CultureInfo.InvariantCulture);
							}
							else
							{
								dataRow[SchemaTableColumn.NumericPrecision] = Convert.ToInt32(array[0], CultureInfo.InvariantCulture);
								if (array.Length > 1)
								{
									dataRow[SchemaTableColumn.NumericScale] = Convert.ToInt32(array[1], CultureInfo.InvariantCulture);
								}
							}
						}
					}
					if (wantDefaultValue)
					{
						using (SQLiteCommand sqliteCommand = new SQLiteCommand(string.Format(CultureInfo.InvariantCulture, "PRAGMA [{0}].TABLE_INFO([{1}])", new object[]
						{
							dataRow[SchemaTableOptionalColumn.BaseCatalogName],
							dataRow[SchemaTableColumn.BaseTableName]
						}), this._command.Connection))
						{
							using (DbDataReader dbDataReader = sqliteCommand.ExecuteReader())
							{
								while (dbDataReader.Read())
								{
									if (string.Compare((string)dataRow[SchemaTableColumn.BaseColumnName], dbDataReader.GetString(1), true, CultureInfo.InvariantCulture) == 0)
									{
										if (!dbDataReader.IsDBNull(4))
										{
											dataRow[SchemaTableOptionalColumn.DefaultValue] = dbDataReader[4];
											break;
										}
										break;
									}
								}
							}
						}
					}
					if (wantUniqueInfo)
					{
						if ((string)dataRow[SchemaTableOptionalColumn.BaseCatalogName] != b || (string)dataRow[SchemaTableColumn.BaseTableName] != b2)
						{
							b = (string)dataRow[SchemaTableOptionalColumn.BaseCatalogName];
							b2 = (string)dataRow[SchemaTableColumn.BaseTableName];
							DbConnection connection = this._command.Connection;
							string collectionName = "Indexes";
							string[] array2 = new string[4];
							array2[0] = (string)dataRow[SchemaTableOptionalColumn.BaseCatalogName];
							array2[2] = (string)dataRow[SchemaTableColumn.BaseTableName];
							dataTable2 = connection.GetSchema(collectionName, array2);
						}
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj;
							DbConnection connection2 = this._command.Connection;
							string collectionName2 = "IndexColumns";
							string[] array3 = new string[5];
							array3[0] = (string)dataRow[SchemaTableOptionalColumn.BaseCatalogName];
							array3[2] = (string)dataRow[SchemaTableColumn.BaseTableName];
							array3[3] = (string)dataRow2["INDEX_NAME"];
							DataTable schema = connection2.GetSchema(collectionName2, array3);
							foreach (object obj2 in schema.Rows)
							{
								DataRow dataRow3 = (DataRow)obj2;
								if (string.Compare((string)dataRow3["COLUMN_NAME"], text, true, CultureInfo.InvariantCulture) == 0)
								{
									if (schema.Rows.Count == 1 && !(bool)dataRow[SchemaTableColumn.AllowDBNull])
									{
										dataRow[SchemaTableColumn.IsUnique] = dataRow2["UNIQUE"];
									}
									if (schema.Rows.Count == 1 && (bool)dataRow2["PRIMARY_KEY"] && !string.IsNullOrEmpty(text2) && string.Compare(text2, "integer", true, CultureInfo.InvariantCulture) == 0)
									{
										break;
									}
									break;
								}
							}
						}
					}
					if (string.IsNullOrEmpty(text2))
					{
						TypeAffinity typeAffinity;
						text2 = this._activeStatement._sql.ColumnType(this._activeStatement, i, out typeAffinity);
					}
					if (!string.IsNullOrEmpty(text2))
					{
						dataRow["DataTypeName"] = text2;
					}
				}
				dataTable.Rows.Add(dataRow);
			}
			if (this._keyInfo != null)
			{
				this._keyInfo.AppendSchemaTable(dataTable);
			}
			dataTable.AcceptChanges();
			dataTable.EndLoadData();
			return dataTable;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000AEFBC File Offset: 0x000AA3BC
		public override string GetString(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetString(i - this.VisibleFieldCount);
			}
			this.VerifyType(i, DbType.String);
			return this._activeStatement._sql.GetText(this._activeStatement, i);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000AF010 File Offset: 0x000AA410
		public override object GetValue(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.GetValue(i - this.VisibleFieldCount);
			}
			SQLiteType sqliteType = this.GetSQLiteType(i);
			return this._activeStatement._sql.GetValue(this._activeStatement, i, sqliteType);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000AF064 File Offset: 0x000AA464
		public override int GetValues(object[] values)
		{
			int num = this.FieldCount;
			if (values.Length < num)
			{
				num = values.Length;
			}
			for (int i = 0; i < num; i++)
			{
				values[i] = this.GetValue(i);
			}
			return num;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000AF099 File Offset: 0x000AA499
		public override bool HasRows
		{
			get
			{
				this.CheckClosed();
				return this._readingState != 1;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000AF0AD File Offset: 0x000AA4AD
		public override bool IsClosed
		{
			get
			{
				return this._command == null;
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000AF0B8 File Offset: 0x000AA4B8
		public override bool IsDBNull(int i)
		{
			if (i >= this.VisibleFieldCount && this._keyInfo != null)
			{
				return this._keyInfo.IsDBNull(i - this.VisibleFieldCount);
			}
			return this._activeStatement._sql.IsNull(this._activeStatement, i);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000AF0F8 File Offset: 0x000AA4F8
		public override bool NextResult()
		{
			this.CheckClosed();
			SQLiteStatement sqliteStatement = null;
			int num;
			for (;;)
			{
				if (this._activeStatement != null && sqliteStatement == null)
				{
					this._activeStatement._sql.Reset(this._activeStatement);
					if ((this._commandBehavior & CommandBehavior.SingleResult) != CommandBehavior.Default)
					{
						break;
					}
				}
				sqliteStatement = this._command.GetStatement(this._activeStatementIndex + 1);
				if (sqliteStatement == null)
				{
					return false;
				}
				if (this._readingState < 1)
				{
					this._readingState = 1;
				}
				this._activeStatementIndex++;
				num = sqliteStatement._sql.ColumnCount(sqliteStatement);
				if ((this._commandBehavior & CommandBehavior.SchemaOnly) != CommandBehavior.Default && num != 0)
				{
					goto IL_15F;
				}
				if (sqliteStatement._sql.Step(sqliteStatement))
				{
					goto Block_9;
				}
				if (num != 0)
				{
					goto IL_158;
				}
				if (this._rowsAffected == -1)
				{
					this._rowsAffected = 0;
				}
				this._rowsAffected += sqliteStatement._sql.Changes;
				sqliteStatement._sql.Reset(sqliteStatement);
			}
			for (;;)
			{
				sqliteStatement = this._command.GetStatement(this._activeStatementIndex + 1);
				if (sqliteStatement == null)
				{
					break;
				}
				this._activeStatementIndex++;
				sqliteStatement._sql.Step(sqliteStatement);
				if (sqliteStatement._sql.ColumnCount(sqliteStatement) == 0)
				{
					if (this._rowsAffected == -1)
					{
						this._rowsAffected = 0;
					}
					this._rowsAffected += sqliteStatement._sql.Changes;
				}
				sqliteStatement._sql.Reset(sqliteStatement);
			}
			return false;
			Block_9:
			this._readingState = -1;
			goto IL_15F;
			IL_158:
			this._readingState = 1;
			IL_15F:
			this._activeStatement = sqliteStatement;
			this._fieldCount = num;
			this._fieldTypeArray = null;
			if ((this._commandBehavior & CommandBehavior.KeyInfo) != CommandBehavior.Default)
			{
				this.LoadKeyInfo();
			}
			return true;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000AF28C File Offset: 0x000AA68C
		private SQLiteType GetSQLiteType(int i)
		{
			if (this._fieldTypeArray == null)
			{
				this._fieldTypeArray = new SQLiteType[this.VisibleFieldCount];
			}
			if (this._fieldTypeArray[i] == null)
			{
				this._fieldTypeArray[i] = new SQLiteType();
			}
			SQLiteType sqliteType = this._fieldTypeArray[i];
			if (sqliteType.Affinity == TypeAffinity.Uninitialized)
			{
				sqliteType.Type = SQLiteConvert.TypeNameToDbType(this._activeStatement._sql.ColumnType(this._activeStatement, i, out sqliteType.Affinity));
			}
			else
			{
				sqliteType.Affinity = this._activeStatement._sql.ColumnAffinity(this._activeStatement, i);
			}
			return sqliteType;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000AF324 File Offset: 0x000AA724
		public override bool Read()
		{
			this.CheckClosed();
			if (this._readingState == -1)
			{
				this._readingState = 0;
				return true;
			}
			if (this._readingState == 0)
			{
				if ((this._commandBehavior & CommandBehavior.SingleRow) == CommandBehavior.Default && this._activeStatement._sql.Step(this._activeStatement))
				{
					if (this._keyInfo != null)
					{
						this._keyInfo.Reset();
					}
					return true;
				}
				this._readingState = 1;
			}
			return false;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000AF390 File Offset: 0x000AA790
		public override int RecordsAffected
		{
			get
			{
				if (this._rowsAffected >= 0)
				{
					return this._rowsAffected;
				}
				return 0;
			}
		}

		// Token: 0x17000019 RID: 25
		public override object this[string name]
		{
			get
			{
				return this.GetValue(this.GetOrdinal(name));
			}
		}

		// Token: 0x1700001A RID: 26
		public override object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000AF3BB File Offset: 0x000AA7BB
		private void LoadKeyInfo()
		{
			if (this._keyInfo != null)
			{
				this._keyInfo.Dispose();
			}
			this._keyInfo = new SQLiteKeyReader(this._command.Connection, this, this._activeStatement);
		}

		// Token: 0x0400006D RID: 109
		private SQLiteCommand _command;

		// Token: 0x0400006E RID: 110
		private int _activeStatementIndex;

		// Token: 0x0400006F RID: 111
		private SQLiteStatement _activeStatement;

		// Token: 0x04000070 RID: 112
		private int _readingState;

		// Token: 0x04000071 RID: 113
		private int _rowsAffected;

		// Token: 0x04000072 RID: 114
		private int _fieldCount;

		// Token: 0x04000073 RID: 115
		private SQLiteType[] _fieldTypeArray;

		// Token: 0x04000074 RID: 116
		private CommandBehavior _commandBehavior;

		// Token: 0x04000075 RID: 117
		internal bool _disposeCommand;

		// Token: 0x04000076 RID: 118
		private SQLiteKeyReader _keyInfo;

		// Token: 0x04000077 RID: 119
		internal long _version;
	}
}
