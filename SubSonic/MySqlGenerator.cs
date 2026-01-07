using System;
using System.Data;
using System.Text;
using SubSonic.Sugar;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000042 RID: 66
	public class MySqlGenerator : ANSISqlGenerator
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.MySqlGenerator" /> class.
		/// </summary>
		/// <param name="query">The query.</param>
		// Token: 0x06000332 RID: 818 RVA: 0x0000D665 File Offset: 0x0000B865
		public MySqlGenerator(SqlQuery query) : base(query)
		{
		}

		/// <summary>
		/// Gets the type of the native.
		/// </summary>
		/// <param name="dbType">Type of the db.</param>
		/// <returns></returns>
		// Token: 0x06000333 RID: 819 RVA: 0x0000D670 File Offset: 0x0000B870
		protected override string GetNativeType(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.AnsiString:
			case DbType.Object:
			case DbType.String:
			case DbType.AnsiStringFixedLength:
			case DbType.StringFixedLength:
				return "nvarchar";
			case DbType.Binary:
			case DbType.Byte:
			case DbType.SByte:
				return "image";
			case DbType.Boolean:
				return "bit";
			case DbType.Currency:
				return "money";
			case DbType.Date:
			case DbType.DateTime:
			case DbType.Time:
				return "datetime";
			case DbType.Decimal:
				return "decimal";
			case DbType.Double:
				return "float";
			case DbType.Guid:
				return "uniqueidentifier";
			case DbType.Int16:
			case DbType.Int32:
			case DbType.UInt16:
			case DbType.UInt32:
				return "INTEGER";
			case DbType.Int64:
			case DbType.UInt64:
				return "bigint";
			case DbType.Single:
				return "real";
			case DbType.VarNumeric:
				return "numeric";
			case DbType.Xml:
				return "xml";
			}
			return "nvarchar";
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000D744 File Offset: 0x0000B944
		public override string BuildCreateTableStatement(TableSchema.Table table)
		{
			string arg = this.GenerateColumns(table);
			return string.Format("CREATE TABLE {0} ({1} \r\n)", "`" + table.Name + "`", arg);
		}

		/// <summary>
		/// Generates SQL for all the columns in table
		/// </summary>
		/// <param name="table">Table containing the columns.</param>
		/// <returns>
		/// SQL fragment representing the supplied columns.
		/// </returns>
		// Token: 0x06000335 RID: 821 RVA: 0x0000D77C File Offset: 0x0000B97C
		protected override string GenerateColumns(TableSchema.Table table)
		{
			if (table.Columns.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (TableSchema.TableColumn tableColumn in table.Columns)
			{
				stringBuilder.AppendFormat("\r\n  `{0}`{1},", tableColumn.ColumnName, this.GenerateColumnAttributes(tableColumn));
			}
			if (table.HasPrimaryKey)
			{
				stringBuilder.AppendFormat("\r\n  PRIMARY KEY (`{0}`),", table.PrimaryKey.ColumnName);
			}
			string sourceString = stringBuilder.ToString();
			return Strings.Chop(sourceString, ",");
		}

		/// <summary>
		/// Sets the column attributes.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x06000336 RID: 822 RVA: 0x0000D82C File Offset: 0x0000BA2C
		protected override string GenerateColumnAttributes(TableSchema.TableColumn column)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (column.DataType == DbType.DateTime && column.DefaultSetting == "getdate()")
			{
				stringBuilder.Append(" datetime ");
			}
			else
			{
				stringBuilder.Append(" " + this.GetNativeType(column.DataType));
				if (column.IsPrimaryKey)
				{
					stringBuilder.Append(" NOT NULL");
					if (column.IsNumeric)
					{
						stringBuilder.Append(" AUTO_INCREMENT");
					}
				}
				else
				{
					if (column.MaxLength > 0 && column.MaxLength < 8000)
					{
						stringBuilder.Append("(" + column.MaxLength + ")");
					}
					if (!column.IsNullable)
					{
						stringBuilder.Append(" NOT NULL");
					}
					else
					{
						stringBuilder.Append(" NULL");
					}
					if (!string.IsNullOrEmpty(column.DefaultSetting))
					{
						stringBuilder.Append(" DEFAULT " + column.DefaultSetting + " ");
					}
				}
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Builds the paged select statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000337 RID: 823 RVA: 0x0000D940 File Offset: 0x0000BB40
		public override string BuildPagedSelectStatement()
		{
			string str = this.GenerateCommandLine();
			string str2 = this.GenerateFromList();
			string str3 = this.GenerateJoins();
			string str4 = this.GenerateWhere();
			string str5 = this.GenerateOrderBy();
			string str6 = string.Empty;
			string str7 = string.Empty;
			if (this.query.Aggregates.Count > 0)
			{
				str6 = this.GenerateHaving();
				str7 = this.GenerateGroupBy();
			}
			return string.Format("{0}\r\n        {1}\r\n        LIMIT {2}, {3};", new object[]
			{
				str + str2 + str3,
				str4 + str7 + str6 + str5,
				(this.query.CurrentPage - 1) * this.query.PageSize,
				this.query.PageSize
			});
		}

		// Token: 0x040001EB RID: 491
		private const string PAGING_SQL = "{0}\r\n        {1}\r\n        LIMIT {2}, {3};";
	}
}
