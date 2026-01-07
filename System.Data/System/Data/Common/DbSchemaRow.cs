using System;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x020002FC RID: 764
	internal sealed class DbSchemaRow
	{
		// Token: 0x0600308A RID: 12426 RVA: 0x0012EBF8 File Offset: 0x0012DFF8
		internal static DbSchemaRow[] GetSortedSchemaRows(DataTable dataTable, bool returnProviderSpecificTypes)
		{
			DataColumn dataColumn = dataTable.Columns["SchemaMapping Unsorted Index"];
			if (dataColumn == null)
			{
				dataColumn = new DataColumn("SchemaMapping Unsorted Index", typeof(int));
				dataTable.Columns.Add(dataColumn);
			}
			int count = dataTable.Rows.Count;
			for (int i = 0; i < count; i++)
			{
				dataTable.Rows[i][dataColumn] = i;
			}
			DbSchemaTable dbSchemaTable = new DbSchemaTable(dataTable, returnProviderSpecificTypes);
			DataRow[] array = dataTable.Select(null, "ColumnOrdinal ASC", DataViewRowState.CurrentRows);
			DbSchemaRow[] array2 = new DbSchemaRow[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = new DbSchemaRow(dbSchemaTable, array[j]);
			}
			return array2;
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x0012ECAC File Offset: 0x0012E0AC
		internal DbSchemaRow(DbSchemaTable schemaTable, DataRow dataRow)
		{
			this.schemaTable = schemaTable;
			this.dataRow = dataRow;
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x0600308C RID: 12428 RVA: 0x0012ECD0 File Offset: 0x0012E0D0
		internal DataRow DataRow
		{
			get
			{
				return this.dataRow;
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x0600308D RID: 12429 RVA: 0x0012ECE4 File Offset: 0x0012E0E4
		internal string ColumnName
		{
			get
			{
				object value = this.dataRow[this.schemaTable.ColumnName, DataRowVersion.Default];
				if (!Convert.IsDBNull(value))
				{
					return Convert.ToString(value, CultureInfo.InvariantCulture);
				}
				return "";
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x0600308E RID: 12430 RVA: 0x0012ED28 File Offset: 0x0012E128
		internal int Size
		{
			get
			{
				object value = this.dataRow[this.schemaTable.Size, DataRowVersion.Default];
				if (!Convert.IsDBNull(value))
				{
					return Convert.ToInt32(value, CultureInfo.InvariantCulture);
				}
				return 0;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x0600308F RID: 12431 RVA: 0x0012ED68 File Offset: 0x0012E168
		internal string BaseColumnName
		{
			get
			{
				if (this.schemaTable.BaseColumnName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseColumnName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06003090 RID: 12432 RVA: 0x0012EDB8 File Offset: 0x0012E1B8
		internal string BaseServerName
		{
			get
			{
				if (this.schemaTable.BaseServerName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseServerName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06003091 RID: 12433 RVA: 0x0012EE08 File Offset: 0x0012E208
		internal string BaseCatalogName
		{
			get
			{
				if (this.schemaTable.BaseCatalogName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseCatalogName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06003092 RID: 12434 RVA: 0x0012EE58 File Offset: 0x0012E258
		internal string BaseSchemaName
		{
			get
			{
				if (this.schemaTable.BaseSchemaName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseSchemaName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06003093 RID: 12435 RVA: 0x0012EEA8 File Offset: 0x0012E2A8
		internal string BaseTableName
		{
			get
			{
				if (this.schemaTable.BaseTableName != null)
				{
					object value = this.dataRow[this.schemaTable.BaseTableName, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06003094 RID: 12436 RVA: 0x0012EEF8 File Offset: 0x0012E2F8
		internal bool IsAutoIncrement
		{
			get
			{
				if (this.schemaTable.IsAutoIncrement != null)
				{
					object value = this.dataRow[this.schemaTable.IsAutoIncrement, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06003095 RID: 12437 RVA: 0x0012EF44 File Offset: 0x0012E344
		internal bool IsUnique
		{
			get
			{
				if (this.schemaTable.IsUnique != null)
				{
					object value = this.dataRow[this.schemaTable.IsUnique, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x0012EF90 File Offset: 0x0012E390
		internal bool IsRowVersion
		{
			get
			{
				if (this.schemaTable.IsRowVersion != null)
				{
					object value = this.dataRow[this.schemaTable.IsRowVersion, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06003097 RID: 12439 RVA: 0x0012EFDC File Offset: 0x0012E3DC
		internal bool IsKey
		{
			get
			{
				if (this.schemaTable.IsKey != null)
				{
					object value = this.dataRow[this.schemaTable.IsKey, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06003098 RID: 12440 RVA: 0x0012F028 File Offset: 0x0012E428
		internal bool IsExpression
		{
			get
			{
				if (this.schemaTable.IsExpression != null)
				{
					object value = this.dataRow[this.schemaTable.IsExpression, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06003099 RID: 12441 RVA: 0x0012F074 File Offset: 0x0012E474
		internal bool IsHidden
		{
			get
			{
				if (this.schemaTable.IsHidden != null)
				{
					object value = this.dataRow[this.schemaTable.IsHidden, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x0600309A RID: 12442 RVA: 0x0012F0C0 File Offset: 0x0012E4C0
		internal bool IsLong
		{
			get
			{
				if (this.schemaTable.IsLong != null)
				{
					object value = this.dataRow[this.schemaTable.IsLong, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x0012F10C File Offset: 0x0012E50C
		internal bool IsReadOnly
		{
			get
			{
				if (this.schemaTable.IsReadOnly != null)
				{
					object value = this.dataRow[this.schemaTable.IsReadOnly, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x0012F158 File Offset: 0x0012E558
		internal Type DataType
		{
			get
			{
				if (this.schemaTable.DataType != null)
				{
					object obj = this.dataRow[this.schemaTable.DataType, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return (Type)obj;
					}
				}
				return null;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x0600309D RID: 12445 RVA: 0x0012F1A0 File Offset: 0x0012E5A0
		internal bool AllowDBNull
		{
			get
			{
				if (this.schemaTable.AllowDBNull != null)
				{
					object value = this.dataRow[this.schemaTable.AllowDBNull, DataRowVersion.Default];
					if (!Convert.IsDBNull(value))
					{
						return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
					}
				}
				return true;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x0012F1EC File Offset: 0x0012E5EC
		internal int UnsortedIndex
		{
			get
			{
				return (int)this.dataRow[this.schemaTable.UnsortedIndex, DataRowVersion.Default];
			}
		}

		// Token: 0x04001D47 RID: 7495
		internal const string SchemaMappingUnsortedIndex = "SchemaMapping Unsorted Index";

		// Token: 0x04001D48 RID: 7496
		private DbSchemaTable schemaTable;

		// Token: 0x04001D49 RID: 7497
		private DataRow dataRow;
	}
}
