using System;
using System.Data;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Creates a WHERE clause for a SQL Statement
	/// </summary>
	// Token: 0x02000082 RID: 130
	[Serializable]
	public class Where
	{
		/// <summary>
		/// Gets or sets the condition.
		/// </summary>
		/// <value>The condition.</value>
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0002305C File Offset: 0x0002125C
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x00023064 File Offset: 0x00021264
		public Where.WhereCondition Condition
		{
			get
			{
				return this.condition;
			}
			set
			{
				this.condition = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the table.
		/// </summary>
		/// <value>The name of the table.</value>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x0002306D File Offset: 0x0002126D
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00023075 File Offset: 0x00021275
		public string TableName
		{
			get
			{
				return this.tableName;
			}
			set
			{
				this.tableName = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the column.
		/// </summary>
		/// <value>The name of the column.</value>
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0002307E File Offset: 0x0002127E
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00023086 File Offset: 0x00021286
		public string ColumnName
		{
			get
			{
				return this.columnName;
			}
			set
			{
				this.columnName = value;
			}
		}

		/// <summary>
		/// Gets or sets the comparison.
		/// </summary>
		/// <value>The comparison.</value>
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x0002308F File Offset: 0x0002128F
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x00023097 File Offset: 0x00021297
		public Comparison Comparison
		{
			get
			{
				return this.comp;
			}
			set
			{
				this.comp = value;
			}
		}

		/// <summary>
		/// Gets or sets the parameter value.
		/// </summary>
		/// <value>The parameter value.</value>
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x000230A0 File Offset: 0x000212A0
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x000230A8 File Offset: 0x000212A8
		public object ParameterValue
		{
			get
			{
				return this.paramValue;
			}
			set
			{
				this.paramValue = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the parameter.
		/// </summary>
		/// <value>The name of the parameter.</value>
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x000230B1 File Offset: 0x000212B1
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x000230C3 File Offset: 0x000212C3
		public string ParameterName
		{
			get
			{
				return this.parameterName ?? this.ColumnName;
			}
			set
			{
				this.parameterName = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of the db.
		/// </summary>
		/// <value>The type of the db.</value>
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x000230CC File Offset: 0x000212CC
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x000230D4 File Offset: 0x000212D4
		public DbType DbType
		{
			get
			{
				return this.dbType;
			}
			set
			{
				this.dbType = value;
			}
		}

		/// <summary>
		/// Parses the expression.
		/// </summary>
		/// <param name="expression">The expression.</param>
		/// <param name="condition">The condition.</param>
		/// <returns></returns>
		// Token: 0x06000712 RID: 1810 RVA: 0x000230E0 File Offset: 0x000212E0
		public static Where ParseExpression(string expression, Where.WhereCondition condition)
		{
			Comparison comparison = Comparison.Blank;
			Where where = null;
			if (Utility.IsRegexMatch(expression, "\\<.*\\>"))
			{
				comparison = Comparison.NotEquals;
			}
			else if (Utility.IsRegexMatch(expression, "\\>.*\\="))
			{
				comparison = Comparison.GreaterOrEquals;
			}
			else if (Utility.IsRegexMatch(expression, "\\<.*\\="))
			{
				comparison = Comparison.LessOrEquals;
			}
			else if (Utility.IsRegexMatch(expression, "\\<"))
			{
				comparison = Comparison.LessThan;
			}
			else if (Utility.IsRegexMatch(expression, "\\>"))
			{
				comparison = Comparison.GreaterThan;
			}
			else if (Utility.IsRegexMatch(expression, "\\="))
			{
				comparison = Comparison.Equals;
			}
			else if (Utility.IsRegexMatch(expression, "\\x20not\\x20like\\x20"))
			{
				comparison = Comparison.NotLike;
			}
			else if (Utility.IsRegexMatch(expression, "\\x20like\\x20"))
			{
				comparison = Comparison.Like;
			}
			else if (Utility.IsRegexMatch(expression, "\\x20is\\x20not\\x20"))
			{
				comparison = Comparison.IsNot;
			}
			else if (Utility.IsRegexMatch(expression, "\\x20is\\x20"))
			{
				comparison = Comparison.Is;
			}
			if (comparison != Comparison.Blank)
			{
				int comparisonIndex = Where.GetComparisonIndex(expression, Where.GetComparisonOperator(comparison));
				string pattern = expression.Substring(0, comparisonIndex).Trim();
				string pattern2 = Where.GetComparisonOperator(comparison).Trim();
				string parameterValue = Utility.FastReplace(Utility.FastReplace(expression, pattern, string.Empty), pattern2, string.Empty).Trim();
				where = new Where();
				where.ColumnName = pattern;
				where.Comparison = comparison;
				where.condition = condition;
				where.ParameterValue = parameterValue;
			}
			return where;
		}

		/// <summary>
		/// Gets the comparison operator.
		/// </summary>
		/// <param name="comp">The comp.</param>
		/// <returns></returns>
		// Token: 0x06000713 RID: 1811 RVA: 0x00023210 File Offset: 0x00021410
		public static string GetComparisonOperator(Comparison comp)
		{
			string result;
			switch (comp)
			{
			case Comparison.NotEquals:
				result = " <> ";
				break;
			case Comparison.Like:
				result = " LIKE ";
				break;
			case Comparison.NotLike:
				result = " NOT LIKE ";
				break;
			case Comparison.GreaterThan:
				result = " > ";
				break;
			case Comparison.GreaterOrEquals:
				result = " >= ";
				break;
			case Comparison.LessThan:
				result = " < ";
				break;
			case Comparison.LessOrEquals:
				result = " <= ";
				break;
			case Comparison.Blank:
				result = " ";
				break;
			case Comparison.Is:
				result = " IS ";
				break;
			case Comparison.IsNot:
				result = " IS NOT ";
				break;
			case Comparison.In:
				result = " IN ";
				break;
			case Comparison.NotIn:
				result = " NOT IN ";
				break;
			default:
				result = " = ";
				break;
			}
			return result;
		}

		/// <summary>
		/// Gets the index of the comparison.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <param name="searchString">The search string.</param>
		/// <returns></returns>
		// Token: 0x06000714 RID: 1812 RVA: 0x000232C0 File Offset: 0x000214C0
		private static int GetComparisonIndex(string sourceString, string searchString)
		{
			return sourceString.IndexOf(searchString.Trim(), StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x0400033C RID: 828
		private string columnName;

		// Token: 0x0400033D RID: 829
		private Comparison comp;

		// Token: 0x0400033E RID: 830
		private Where.WhereCondition condition;

		// Token: 0x0400033F RID: 831
		private DbType dbType;

		// Token: 0x04000340 RID: 832
		private string parameterName;

		// Token: 0x04000341 RID: 833
		private object paramValue;

		// Token: 0x04000342 RID: 834
		private string tableName;

		// Token: 0x02000083 RID: 131
		public enum WhereCondition
		{
			// Token: 0x04000344 RID: 836
			AND,
			// Token: 0x04000345 RID: 837
			OR
		}
	}
}
