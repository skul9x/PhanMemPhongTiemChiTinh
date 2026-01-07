using System;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data.SQLite
{
	// Token: 0x02000038 RID: 56
	public sealed class SQLiteCommandBuilder : DbCommandBuilder
	{
		// Token: 0x060002D4 RID: 724 RVA: 0x000B253D File Offset: 0x000AD93D
		public SQLiteCommandBuilder() : this(null)
		{
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000B2546 File Offset: 0x000AD946
		public SQLiteCommandBuilder(SQLiteDataAdapter adp)
		{
			this.QuotePrefix = "[";
			this.QuoteSuffix = "]";
			this.DataAdapter = adp;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000B256C File Offset: 0x000AD96C
		protected override void ApplyParameterInfo(DbParameter parameter, DataRow row, StatementType statementType, bool whereClause)
		{
			SQLiteParameter sqliteParameter = (SQLiteParameter)parameter;
			sqliteParameter.DbType = (DbType)row[SchemaTableColumn.ProviderType];
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000B2598 File Offset: 0x000AD998
		protected override string GetParameterName(string parameterName)
		{
			return string.Format(CultureInfo.InvariantCulture, "@{0}", new object[]
			{
				parameterName
			});
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000B25C0 File Offset: 0x000AD9C0
		protected override string GetParameterName(int parameterOrdinal)
		{
			return string.Format(CultureInfo.InvariantCulture, "@param{0}", new object[]
			{
				parameterOrdinal
			});
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x000B25ED File Offset: 0x000AD9ED
		protected override string GetParameterPlaceholder(int parameterOrdinal)
		{
			return this.GetParameterName(parameterOrdinal);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x000B25F6 File Offset: 0x000AD9F6
		protected override void SetRowUpdatingHandler(DbDataAdapter adapter)
		{
			if (adapter == base.DataAdapter)
			{
				((SQLiteDataAdapter)adapter).RowUpdating -= this.RowUpdatingEventHandler;
				return;
			}
			((SQLiteDataAdapter)adapter).RowUpdating += this.RowUpdatingEventHandler;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x000B2630 File Offset: 0x000ADA30
		private void RowUpdatingEventHandler(object sender, RowUpdatingEventArgs e)
		{
			base.RowUpdatingHandler(e);
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002DC RID: 732 RVA: 0x000B2639 File Offset: 0x000ADA39
		// (set) Token: 0x060002DD RID: 733 RVA: 0x000B2646 File Offset: 0x000ADA46
		public new SQLiteDataAdapter DataAdapter
		{
			get
			{
				return (SQLiteDataAdapter)base.DataAdapter;
			}
			set
			{
				base.DataAdapter = value;
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000B264F File Offset: 0x000ADA4F
		public new SQLiteCommand GetDeleteCommand()
		{
			return (SQLiteCommand)base.GetDeleteCommand();
		}

		// Token: 0x060002DF RID: 735 RVA: 0x000B265C File Offset: 0x000ADA5C
		public new SQLiteCommand GetDeleteCommand(bool useColumnsForParameterNames)
		{
			return (SQLiteCommand)base.GetDeleteCommand(useColumnsForParameterNames);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x000B266A File Offset: 0x000ADA6A
		public new SQLiteCommand GetUpdateCommand()
		{
			return (SQLiteCommand)base.GetUpdateCommand();
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000B2677 File Offset: 0x000ADA77
		public new SQLiteCommand GetUpdateCommand(bool useColumnsForParameterNames)
		{
			return (SQLiteCommand)base.GetUpdateCommand(useColumnsForParameterNames);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000B2685 File Offset: 0x000ADA85
		public new SQLiteCommand GetInsertCommand()
		{
			return (SQLiteCommand)base.GetInsertCommand();
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000B2692 File Offset: 0x000ADA92
		public new SQLiteCommand GetInsertCommand(bool useColumnsForParameterNames)
		{
			return (SQLiteCommand)base.GetInsertCommand(useColumnsForParameterNames);
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x000B26A0 File Offset: 0x000ADAA0
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x000B26A8 File Offset: 0x000ADAA8
		[Browsable(false)]
		public override CatalogLocation CatalogLocation
		{
			get
			{
				return base.CatalogLocation;
			}
			set
			{
				base.CatalogLocation = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x000B26B1 File Offset: 0x000ADAB1
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x000B26B9 File Offset: 0x000ADAB9
		[Browsable(false)]
		public override string CatalogSeparator
		{
			get
			{
				return base.CatalogSeparator;
			}
			set
			{
				base.CatalogSeparator = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x000B26C2 File Offset: 0x000ADAC2
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x000B26CA File Offset: 0x000ADACA
		[DefaultValue("[")]
		[Browsable(false)]
		public override string QuotePrefix
		{
			get
			{
				return base.QuotePrefix;
			}
			set
			{
				base.QuotePrefix = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002EA RID: 746 RVA: 0x000B26D3 File Offset: 0x000ADAD3
		// (set) Token: 0x060002EB RID: 747 RVA: 0x000B26DB File Offset: 0x000ADADB
		[Browsable(false)]
		public override string QuoteSuffix
		{
			get
			{
				return base.QuoteSuffix;
			}
			set
			{
				base.QuoteSuffix = value;
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x000B26E4 File Offset: 0x000ADAE4
		public override string QuoteIdentifier(string unquotedIdentifier)
		{
			if (string.IsNullOrEmpty(this.QuotePrefix) || string.IsNullOrEmpty(this.QuoteSuffix) || string.IsNullOrEmpty(unquotedIdentifier))
			{
				return unquotedIdentifier;
			}
			return this.QuotePrefix + unquotedIdentifier.Replace(this.QuoteSuffix, this.QuoteSuffix + this.QuoteSuffix) + this.QuoteSuffix;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x000B2744 File Offset: 0x000ADB44
		public override string UnquoteIdentifier(string quotedIdentifier)
		{
			if (string.IsNullOrEmpty(this.QuotePrefix) || string.IsNullOrEmpty(this.QuoteSuffix) || string.IsNullOrEmpty(quotedIdentifier))
			{
				return quotedIdentifier;
			}
			if (!quotedIdentifier.StartsWith(this.QuotePrefix, StringComparison.InvariantCultureIgnoreCase) || !quotedIdentifier.EndsWith(this.QuoteSuffix, StringComparison.InvariantCultureIgnoreCase))
			{
				return quotedIdentifier;
			}
			return quotedIdentifier.Substring(this.QuotePrefix.Length, quotedIdentifier.Length - (this.QuotePrefix.Length + this.QuoteSuffix.Length)).Replace(this.QuoteSuffix + this.QuoteSuffix, this.QuoteSuffix);
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002EE RID: 750 RVA: 0x000B27E0 File Offset: 0x000ADBE0
		// (set) Token: 0x060002EF RID: 751 RVA: 0x000B27E8 File Offset: 0x000ADBE8
		[Browsable(false)]
		public override string SchemaSeparator
		{
			get
			{
				return base.SchemaSeparator;
			}
			set
			{
				base.SchemaSeparator = value;
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000B27F4 File Offset: 0x000ADBF4
		protected override DataTable GetSchemaTable(DbCommand sourceCommand)
		{
			DataTable result;
			using (IDataReader dataReader = sourceCommand.ExecuteReader(CommandBehavior.SchemaOnly | CommandBehavior.KeyInfo))
			{
				DataTable schemaTable = dataReader.GetSchemaTable();
				if (this.HasSchemaPrimaryKey(schemaTable))
				{
					this.ResetIsUniqueSchemaColumn(schemaTable);
				}
				result = schemaTable;
			}
			return result;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000B2840 File Offset: 0x000ADC40
		private bool HasSchemaPrimaryKey(DataTable schema)
		{
			DataColumn column = schema.Columns[SchemaTableColumn.IsKey];
			foreach (object obj in schema.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if ((bool)dataRow[column])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000B28BC File Offset: 0x000ADCBC
		private void ResetIsUniqueSchemaColumn(DataTable schema)
		{
			DataColumn column = schema.Columns[SchemaTableColumn.IsUnique];
			DataColumn column2 = schema.Columns[SchemaTableColumn.IsKey];
			foreach (object obj in schema.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (!(bool)dataRow[column2])
				{
					dataRow[column] = false;
				}
			}
			schema.AcceptChanges();
		}
	}
}
