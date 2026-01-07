using System;
using System.Data;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200008A RID: 138
	public class OracleGenerator : ANSISqlGenerator
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.OracleGenerator" /> class.
		/// </summary>
		/// <param name="query">The query.</param>
		// Token: 0x060007A4 RID: 1956 RVA: 0x00024E11 File Offset: 0x00023011
		public OracleGenerator(SqlQuery query) : base(query)
		{
		}

		/// <summary>
		/// Qualifies the name of the table.
		/// </summary>
		/// <param name="tableSchema">The table schema.</param>
		/// <returns></returns>
		// Token: 0x060007A5 RID: 1957 RVA: 0x00024E1C File Offset: 0x0002301C
		public override string QualifyTableName(TableSchema.Table tableSchema)
		{
			return string.Format("\"{0}\".\"{1}\"", tableSchema.SchemaName, tableSchema.Name);
		}

		/// <summary>
		/// Generates the 'SELECT' part of an <see cref="T:SubSonic.Aggregate" />
		/// </summary>
		/// <param name="aggregate">The aggregate to include in the SELECT clause</param>
		/// <returns>
		/// The portion of the SELECT clause represented by this <see cref="T:SubSonic.Aggregate" />
		/// </returns>
		/// <remarks>
		/// The ToString() logic moved from <see cref="M:SubSonic.Aggregate.ToString" />, rather than
		/// including it in the Aggregate class itself...
		/// </remarks>
		// Token: 0x060007A6 RID: 1958 RVA: 0x00024E44 File Offset: 0x00023044
		protected override string GenerateAggregateSelect(Aggregate aggregate)
		{
			bool flag = !string.IsNullOrEmpty(aggregate.Alias);
			if (aggregate.AggregateType == AggregateFunction.GroupBy && flag)
			{
				return string.Format("{0} AS \"{1}\"", aggregate.ColumnName, aggregate.Alias);
			}
			if (aggregate.AggregateType == AggregateFunction.GroupBy)
			{
				return aggregate.ColumnName;
			}
			if (flag)
			{
				return string.Format("{0}({1}) AS \"{2}\"", Aggregate.GetFunctionType(aggregate).ToUpper(), aggregate.ColumnName, aggregate.Alias);
			}
			return string.Format("{0}({1})", Aggregate.GetFunctionType(aggregate).ToUpper(), aggregate.ColumnName);
		}

		/// <summary>
		/// Builds the paged select statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060007A7 RID: 1959 RVA: 0x00024ED4 File Offset: 0x000230D4
		public override string BuildPagedSelectStatement()
		{
			string columnName = this.GetSelectColumns()[0];
			TableSchema.TableColumn tableColumn = base.FindColumn(columnName);
			if (tableColumn != null)
			{
				string str = string.Empty;
				if (Utility.IsString(tableColumn))
				{
					str = "(" + tableColumn.MaxLength + ")";
				}
				string str2 = Enum.GetName(typeof(SqlDbType), Utility.GetSqlDBType(tableColumn.DataType));
				str2 += str;
			}
			else
			{
				string str2 = Enum.GetName(typeof(SqlDbType), SqlDbType.Int);
			}
			string str3 = this.GenerateCommandLine();
			string text = this.GenerateFromList();
			string text2 = this.GenerateJoins();
			string text3 = this.GenerateWhere();
			string empty = string.Empty;
			text3.Replace("WHERE", "AND");
			this.GenerateOrderBy();
			if (this.query.Aggregates.Count > 0)
			{
				text2 += this.GenerateGroupBy();
				this.GenerateHaving();
			}
			int num = this.query.PageSize * this.query.CurrentPage + 1;
			int num2 = this.query.PageSize * this.query.CurrentPage + this.query.PageSize;
			return string.Format("\t\tSELECT *\r\n                    FROM(\r\n\t\t\t\t\t\t{0}\r\n                    )\r\n\t\t\t\t\tWHERE row_number BETWEEN {1} AND {2}              \r\n                    ", str3 + text.Replace("FROM", ", ROWNUM as row_number  FROM") + text2, num, num2);
		}

		// Token: 0x04000361 RID: 865
		private const string PAGING_SQL = "\t\tSELECT *\r\n                    FROM(\r\n\t\t\t\t\t\t{0}\r\n                    )\r\n\t\t\t\t\tWHERE row_number BETWEEN {1} AND {2}              \r\n                    ";
	}
}
