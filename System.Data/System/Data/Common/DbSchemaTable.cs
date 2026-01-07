using System;

namespace System.Data.Common
{
	// Token: 0x020002FD RID: 765
	internal sealed class DbSchemaTable
	{
		// Token: 0x0600309F RID: 12447 RVA: 0x0012F21C File Offset: 0x0012E61C
		internal DbSchemaTable(DataTable dataTable, bool returnProviderSpecificTypes)
		{
			this.dataTable = dataTable;
			this.columns = dataTable.Columns;
			this._returnProviderSpecificTypes = returnProviderSpecificTypes;
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060030A0 RID: 12448 RVA: 0x0012F25C File Offset: 0x0012E65C
		internal DataColumn ColumnName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.ColumnName);
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060030A1 RID: 12449 RVA: 0x0012F270 File Offset: 0x0012E670
		internal DataColumn Size
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.ColumnSize);
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x0012F284 File Offset: 0x0012E684
		internal DataColumn BaseServerName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseServerName);
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x0012F298 File Offset: 0x0012E698
		internal DataColumn BaseColumnName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseColumnName);
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060030A4 RID: 12452 RVA: 0x0012F2AC File Offset: 0x0012E6AC
		internal DataColumn BaseTableName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseTableName);
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060030A5 RID: 12453 RVA: 0x0012F2C0 File Offset: 0x0012E6C0
		internal DataColumn BaseCatalogName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseCatalogName);
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x0012F2D4 File Offset: 0x0012E6D4
		internal DataColumn BaseSchemaName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseSchemaName);
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060030A7 RID: 12455 RVA: 0x0012F2E8 File Offset: 0x0012E6E8
		internal DataColumn IsAutoIncrement
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsAutoIncrement);
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060030A8 RID: 12456 RVA: 0x0012F2FC File Offset: 0x0012E6FC
		internal DataColumn IsUnique
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsUnique);
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060030A9 RID: 12457 RVA: 0x0012F314 File Offset: 0x0012E714
		internal DataColumn IsKey
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsKey);
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x0012F32C File Offset: 0x0012E72C
		internal DataColumn IsRowVersion
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsRowVersion);
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x0012F344 File Offset: 0x0012E744
		internal DataColumn AllowDBNull
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.AllowDBNull);
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x060030AC RID: 12460 RVA: 0x0012F35C File Offset: 0x0012E75C
		internal DataColumn IsExpression
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsExpression);
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060030AD RID: 12461 RVA: 0x0012F374 File Offset: 0x0012E774
		internal DataColumn IsHidden
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsHidden);
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x060030AE RID: 12462 RVA: 0x0012F38C File Offset: 0x0012E78C
		internal DataColumn IsLong
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsLong);
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x0012F3A4 File Offset: 0x0012E7A4
		internal DataColumn IsReadOnly
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsReadOnly);
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x060030B0 RID: 12464 RVA: 0x0012F3BC File Offset: 0x0012E7BC
		internal DataColumn UnsortedIndex
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.SchemaMappingUnsortedIndex);
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x060030B1 RID: 12465 RVA: 0x0012F3D4 File Offset: 0x0012E7D4
		internal DataColumn DataType
		{
			get
			{
				if (this._returnProviderSpecificTypes)
				{
					return this.CachedDataColumn(DbSchemaTable.ColumnEnum.ProviderSpecificDataType, DbSchemaTable.ColumnEnum.DataType);
				}
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.DataType);
			}
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x0012F3FC File Offset: 0x0012E7FC
		private DataColumn CachedDataColumn(DbSchemaTable.ColumnEnum column)
		{
			return this.CachedDataColumn(column, column);
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x0012F414 File Offset: 0x0012E814
		private DataColumn CachedDataColumn(DbSchemaTable.ColumnEnum column, DbSchemaTable.ColumnEnum column2)
		{
			DataColumn dataColumn = this.columnCache[(int)column];
			if (dataColumn == null)
			{
				int num = this.columns.IndexOf(DbSchemaTable.DBCOLUMN_NAME[(int)column]);
				if (-1 == num && column != column2)
				{
					num = this.columns.IndexOf(DbSchemaTable.DBCOLUMN_NAME[(int)column2]);
				}
				if (-1 != num)
				{
					dataColumn = this.columns[num];
					this.columnCache[(int)column] = dataColumn;
				}
			}
			return dataColumn;
		}

		// Token: 0x04001D4A RID: 7498
		private static readonly string[] DBCOLUMN_NAME = new string[]
		{
			SchemaTableColumn.ColumnName,
			SchemaTableColumn.ColumnOrdinal,
			SchemaTableColumn.ColumnSize,
			SchemaTableOptionalColumn.BaseServerName,
			SchemaTableOptionalColumn.BaseCatalogName,
			SchemaTableColumn.BaseColumnName,
			SchemaTableColumn.BaseSchemaName,
			SchemaTableColumn.BaseTableName,
			SchemaTableOptionalColumn.IsAutoIncrement,
			SchemaTableColumn.IsUnique,
			SchemaTableColumn.IsKey,
			SchemaTableOptionalColumn.IsRowVersion,
			SchemaTableColumn.DataType,
			SchemaTableOptionalColumn.ProviderSpecificDataType,
			SchemaTableColumn.AllowDBNull,
			SchemaTableColumn.ProviderType,
			SchemaTableColumn.IsExpression,
			SchemaTableOptionalColumn.IsHidden,
			SchemaTableColumn.IsLong,
			SchemaTableOptionalColumn.IsReadOnly,
			"SchemaMapping Unsorted Index"
		};

		// Token: 0x04001D4B RID: 7499
		internal DataTable dataTable;

		// Token: 0x04001D4C RID: 7500
		private DataColumnCollection columns;

		// Token: 0x04001D4D RID: 7501
		private DataColumn[] columnCache = new DataColumn[DbSchemaTable.DBCOLUMN_NAME.Length];

		// Token: 0x04001D4E RID: 7502
		private bool _returnProviderSpecificTypes;

		// Token: 0x02000439 RID: 1081
		private enum ColumnEnum
		{
			// Token: 0x04002347 RID: 9031
			ColumnName,
			// Token: 0x04002348 RID: 9032
			ColumnOrdinal,
			// Token: 0x04002349 RID: 9033
			ColumnSize,
			// Token: 0x0400234A RID: 9034
			BaseServerName,
			// Token: 0x0400234B RID: 9035
			BaseCatalogName,
			// Token: 0x0400234C RID: 9036
			BaseColumnName,
			// Token: 0x0400234D RID: 9037
			BaseSchemaName,
			// Token: 0x0400234E RID: 9038
			BaseTableName,
			// Token: 0x0400234F RID: 9039
			IsAutoIncrement,
			// Token: 0x04002350 RID: 9040
			IsUnique,
			// Token: 0x04002351 RID: 9041
			IsKey,
			// Token: 0x04002352 RID: 9042
			IsRowVersion,
			// Token: 0x04002353 RID: 9043
			DataType,
			// Token: 0x04002354 RID: 9044
			ProviderSpecificDataType,
			// Token: 0x04002355 RID: 9045
			AllowDBNull,
			// Token: 0x04002356 RID: 9046
			ProviderType,
			// Token: 0x04002357 RID: 9047
			IsExpression,
			// Token: 0x04002358 RID: 9048
			IsHidden,
			// Token: 0x04002359 RID: 9049
			IsLong,
			// Token: 0x0400235A RID: 9050
			IsReadOnly,
			// Token: 0x0400235B RID: 9051
			SchemaMappingUnsortedIndex
		}
	}
}
