using System;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000094 RID: 148
	public class Aggregate
	{
		/// <summary>
		/// Counts the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x060007F7 RID: 2039 RVA: 0x0002576C File Offset: 0x0002396C
		public static Aggregate Count(TableSchema.TableColumn tableColumn)
		{
			return new Aggregate(tableColumn, AggregateFunction.Count);
		}

		/// <summary>
		/// Counts the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x060007F8 RID: 2040 RVA: 0x00025784 File Offset: 0x00023984
		public static Aggregate Count(TableSchema.TableColumn tableColumn, string alias)
		{
			return new Aggregate(tableColumn, alias, AggregateFunction.Count);
		}

		/// <summary>
		/// Counts the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060007F9 RID: 2041 RVA: 0x0002579C File Offset: 0x0002399C
		public static Aggregate Count(string columnName)
		{
			return new Aggregate(columnName, AggregateFunction.Count);
		}

		/// <summary>
		/// Counts the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x060007FA RID: 2042 RVA: 0x000257B4 File Offset: 0x000239B4
		public static Aggregate Count(string columnName, string alias)
		{
			return new Aggregate(columnName, alias, AggregateFunction.Count);
		}

		/// <summary>
		/// Sums the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x060007FB RID: 2043 RVA: 0x000257CC File Offset: 0x000239CC
		public static Aggregate Sum(TableSchema.TableColumn tableColumn)
		{
			return new Aggregate(tableColumn, AggregateFunction.Sum);
		}

		/// <summary>
		/// Sums the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060007FC RID: 2044 RVA: 0x000257E4 File Offset: 0x000239E4
		public static Aggregate Sum(string columnName)
		{
			return new Aggregate(columnName, AggregateFunction.Sum);
		}

		/// <summary>
		/// Sums the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x060007FD RID: 2045 RVA: 0x000257FC File Offset: 0x000239FC
		public static Aggregate Sum(TableSchema.TableColumn tableColumn, string alias)
		{
			return new Aggregate(tableColumn, alias, AggregateFunction.Sum);
		}

		/// <summary>
		/// Sums the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x060007FE RID: 2046 RVA: 0x00025814 File Offset: 0x00023A14
		public static Aggregate Sum(string columnName, string alias)
		{
			return new Aggregate(columnName, alias, AggregateFunction.Sum);
		}

		/// <summary>
		/// Groups the by.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x060007FF RID: 2047 RVA: 0x0002582C File Offset: 0x00023A2C
		public static Aggregate GroupBy(TableSchema.TableColumn tableColumn)
		{
			return new Aggregate(tableColumn, AggregateFunction.GroupBy);
		}

		/// <summary>
		/// Groups the by.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000800 RID: 2048 RVA: 0x00025844 File Offset: 0x00023A44
		public static Aggregate GroupBy(string columnName)
		{
			return new Aggregate(columnName, AggregateFunction.GroupBy);
		}

		/// <summary>
		/// Groups the by.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x06000801 RID: 2049 RVA: 0x0002585C File Offset: 0x00023A5C
		public static Aggregate GroupBy(TableSchema.TableColumn tableColumn, string alias)
		{
			return new Aggregate(tableColumn, alias, AggregateFunction.GroupBy);
		}

		/// <summary>
		/// Groups the by.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x06000802 RID: 2050 RVA: 0x00025874 File Offset: 0x00023A74
		public static Aggregate GroupBy(string columnName, string alias)
		{
			return new Aggregate(columnName, alias, AggregateFunction.GroupBy);
		}

		/// <summary>
		/// Avgs the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x06000803 RID: 2051 RVA: 0x0002588C File Offset: 0x00023A8C
		public static Aggregate Avg(TableSchema.TableColumn tableColumn)
		{
			return new Aggregate(tableColumn, AggregateFunction.Avg);
		}

		/// <summary>
		/// Avgs the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000804 RID: 2052 RVA: 0x000258A4 File Offset: 0x00023AA4
		public static Aggregate Avg(string columnName)
		{
			return new Aggregate(columnName, AggregateFunction.Avg);
		}

		/// <summary>
		/// Avgs the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x06000805 RID: 2053 RVA: 0x000258BC File Offset: 0x00023ABC
		public static Aggregate Avg(TableSchema.TableColumn tableColumn, string alias)
		{
			return new Aggregate(tableColumn, alias, AggregateFunction.Avg);
		}

		/// <summary>
		/// Avgs the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x06000806 RID: 2054 RVA: 0x000258D4 File Offset: 0x00023AD4
		public static Aggregate Avg(string columnName, string alias)
		{
			return new Aggregate(columnName, alias, AggregateFunction.Avg);
		}

		/// <summary>
		/// Maxes the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x06000807 RID: 2055 RVA: 0x000258EC File Offset: 0x00023AEC
		public static Aggregate Max(TableSchema.TableColumn tableColumn)
		{
			return new Aggregate(tableColumn, AggregateFunction.Max);
		}

		/// <summary>
		/// Maxes the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000808 RID: 2056 RVA: 0x00025904 File Offset: 0x00023B04
		public static Aggregate Max(string columnName)
		{
			return new Aggregate(columnName, AggregateFunction.Max);
		}

		/// <summary>
		/// Maxes the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x06000809 RID: 2057 RVA: 0x0002591C File Offset: 0x00023B1C
		public static Aggregate Max(TableSchema.TableColumn tableColumn, string alias)
		{
			return new Aggregate(tableColumn, alias, AggregateFunction.Max);
		}

		/// <summary>
		/// Maxes the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x0600080A RID: 2058 RVA: 0x00025934 File Offset: 0x00023B34
		public static Aggregate Max(string columnName, string alias)
		{
			return new Aggregate(columnName, alias, AggregateFunction.Max);
		}

		/// <summary>
		/// Mins the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x0600080B RID: 2059 RVA: 0x0002594C File Offset: 0x00023B4C
		public static Aggregate Min(TableSchema.TableColumn tableColumn)
		{
			return new Aggregate(tableColumn, AggregateFunction.Min);
		}

		/// <summary>
		/// Mins the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x0600080C RID: 2060 RVA: 0x00025964 File Offset: 0x00023B64
		public static Aggregate Min(string columnName)
		{
			return new Aggregate(columnName, AggregateFunction.Min);
		}

		/// <summary>
		/// Mins the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x0600080D RID: 2061 RVA: 0x0002597C File Offset: 0x00023B7C
		public static Aggregate Min(TableSchema.TableColumn tableColumn, string alias)
		{
			return new Aggregate(tableColumn, alias, AggregateFunction.Min);
		}

		/// <summary>
		/// Mins the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x0600080E RID: 2062 RVA: 0x00025994 File Offset: 0x00023B94
		public static Aggregate Min(string columnName, string alias)
		{
			return new Aggregate(columnName, alias, AggregateFunction.Min);
		}

		/// <summary>
		/// Variances the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x0600080F RID: 2063 RVA: 0x000259AC File Offset: 0x00023BAC
		public static Aggregate Variance(TableSchema.TableColumn tableColumn)
		{
			return new Aggregate(tableColumn, AggregateFunction.Var);
		}

		/// <summary>
		/// Variances the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000810 RID: 2064 RVA: 0x000259C4 File Offset: 0x00023BC4
		public static Aggregate Variance(string columnName)
		{
			return new Aggregate(columnName, AggregateFunction.Var);
		}

		/// <summary>
		/// Variances the specified col.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x06000811 RID: 2065 RVA: 0x000259DC File Offset: 0x00023BDC
		public static Aggregate Variance(TableSchema.TableColumn tableColumn, string alias)
		{
			return new Aggregate(tableColumn, alias, AggregateFunction.Var);
		}

		/// <summary>
		/// Variances the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x06000812 RID: 2066 RVA: 0x000259F4 File Offset: 0x00023BF4
		public static Aggregate Variance(string columnName, string alias)
		{
			return new Aggregate(columnName, alias, AggregateFunction.Var);
		}

		/// <summary>
		/// Standards the deviation.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x06000813 RID: 2067 RVA: 0x00025A0C File Offset: 0x00023C0C
		public static Aggregate StandardDeviation(TableSchema.TableColumn tableColumn)
		{
			return new Aggregate(tableColumn, AggregateFunction.StDev);
		}

		/// <summary>
		/// Standards the deviation.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000814 RID: 2068 RVA: 0x00025A24 File Offset: 0x00023C24
		public static Aggregate StandardDeviation(string columnName)
		{
			return new Aggregate(columnName, AggregateFunction.StDev);
		}

		/// <summary>
		/// Standards the deviation.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x06000815 RID: 2069 RVA: 0x00025A3C File Offset: 0x00023C3C
		public static Aggregate StandardDeviation(TableSchema.TableColumn tableColumn, string alias)
		{
			return new Aggregate(tableColumn, alias, AggregateFunction.StDev);
		}

		/// <summary>
		/// Standards the deviation.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="alias">The alias.</param>
		/// <returns></returns>
		// Token: 0x06000816 RID: 2070 RVA: 0x00025A54 File Offset: 0x00023C54
		public static Aggregate StandardDeviation(string columnName, string alias)
		{
			return new Aggregate(columnName, alias, AggregateFunction.StDev);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Aggregate" /> class.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="aggregateType">Type of the aggregate.</param>
		// Token: 0x06000817 RID: 2071 RVA: 0x00025A6B File Offset: 0x00023C6B
		public Aggregate(string columnName, AggregateFunction aggregateType)
		{
			this._columnName = columnName;
			this._aggregateType = aggregateType;
			this._alias = Aggregate.GetFunctionType(this) + "Of" + columnName;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Aggregate" /> class.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="alias">The alias.</param>
		/// <param name="aggregateType">Type of the aggregate.</param>
		// Token: 0x06000818 RID: 2072 RVA: 0x00025A98 File Offset: 0x00023C98
		public Aggregate(string columnName, string alias, AggregateFunction aggregateType)
		{
			this._columnName = columnName;
			this._aggregateType = aggregateType;
			this._alias = alias;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Aggregate" /> class.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <param name="aggregateType">Type of the aggregate.</param>
		// Token: 0x06000819 RID: 2073 RVA: 0x00025AB5 File Offset: 0x00023CB5
		public Aggregate(TableSchema.TableColumn column, AggregateFunction aggregateType)
		{
			this._columnName = column.QualifiedName;
			this._aggregateType = aggregateType;
			this._alias = Aggregate.GetFunctionType(this) + "Of" + column.ColumnName;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Aggregate" /> class.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <param name="alias">The alias.</param>
		/// <param name="aggregateType">Type of the aggregate.</param>
		// Token: 0x0600081A RID: 2074 RVA: 0x00025AEC File Offset: 0x00023CEC
		public Aggregate(TableSchema.TableColumn column, string alias, AggregateFunction aggregateType)
		{
			this._columnName = column.QualifiedName;
			this._alias = alias;
			this._aggregateType = aggregateType;
		}

		/// <summary>
		/// Gets the type of the function.
		/// </summary>
		/// <param name="aggregate">The aggregate.</param>
		/// <returns></returns>
		// Token: 0x0600081B RID: 2075 RVA: 0x00025B0E File Offset: 0x00023D0E
		public static string GetFunctionType(Aggregate aggregate)
		{
			return Enum.GetName(typeof(AggregateFunction), aggregate.AggregateType);
		}

		/// <summary>
		/// Gets or sets the type of the aggregate.
		/// </summary>
		/// <value>The type of the aggregate.</value>
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x00025B2A File Offset: 0x00023D2A
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x00025B32 File Offset: 0x00023D32
		public AggregateFunction AggregateType
		{
			get
			{
				return this._aggregateType;
			}
			set
			{
				this._aggregateType = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the column.
		/// </summary>
		/// <value>The name of the column.</value>
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x00025B3B File Offset: 0x00023D3B
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x00025B43 File Offset: 0x00023D43
		public string ColumnName
		{
			get
			{
				return this._columnName;
			}
			set
			{
				this._columnName = value;
			}
		}

		/// <summary>
		/// Gets or sets the alias.
		/// </summary>
		/// <value>The alias.</value>
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x00025B4C File Offset: 0x00023D4C
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x00025B54 File Offset: 0x00023D54
		public string Alias
		{
			get
			{
				return this._alias;
			}
			set
			{
				this._alias = value;
			}
		}

		/// <summary>
		/// Gets the SQL function call without an alias.  Example: AVG(UnitPrice).
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000822 RID: 2082 RVA: 0x00025B60 File Offset: 0x00023D60
		public string WithoutAlias()
		{
			string result;
			if (this.AggregateType == AggregateFunction.GroupBy)
			{
				result = this.ColumnName;
			}
			else
			{
				string text = Aggregate.GetFunctionType(this);
				text = text.ToUpperInvariant();
				result = string.Format(" {0}({1})", text, this.ColumnName);
			}
			return result;
		}

		/// <summary>
		/// Overrides ToString() to return the SQL Function call
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000823 RID: 2083 RVA: 0x00025BA0 File Offset: 0x00023DA0
		public override string ToString()
		{
			string result;
			if (this.AggregateType == AggregateFunction.GroupBy)
			{
				result = this.ColumnName;
			}
			else
			{
				string text = Aggregate.GetFunctionType(this);
				text = text.ToUpperInvariant();
				result = string.Format(" {0}({1}) as '{2}'", text, this.ColumnName, this.Alias);
			}
			return result;
		}

		// Token: 0x04000374 RID: 884
		private AggregateFunction _aggregateType;

		// Token: 0x04000375 RID: 885
		private string _alias;

		// Token: 0x04000376 RID: 886
		private string _columnName;
	}
}
