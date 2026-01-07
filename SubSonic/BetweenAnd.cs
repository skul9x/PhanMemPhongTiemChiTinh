using System;

namespace SubSonic
{
	/// <summary>
	/// Summary for the BetweenAnd class
	/// </summary>
	// Token: 0x02000081 RID: 129
	[Serializable]
	public class BetweenAnd
	{
		/// <summary>
		/// Gets or sets the start date.
		/// </summary>
		/// <value>The start date.</value>
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00022FDD File Offset: 0x000211DD
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x00022FE5 File Offset: 0x000211E5
		public DateTime StartDate
		{
			get
			{
				return this.startDate;
			}
			set
			{
				this.startDate = value;
			}
		}

		/// <summary>
		/// Gets or sets the end date.
		/// </summary>
		/// <value>The end date.</value>
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00022FEE File Offset: 0x000211EE
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x00022FF6 File Offset: 0x000211F6
		public DateTime EndDate
		{
			get
			{
				return this.endDate;
			}
			set
			{
				this.endDate = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the column.
		/// </summary>
		/// <value>The name of the column.</value>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x00022FFF File Offset: 0x000211FF
		// (set) Token: 0x060006FA RID: 1786 RVA: 0x00023007 File Offset: 0x00021207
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
		/// Gets or sets the name of the table.
		/// </summary>
		/// <value>The name of the table.</value>
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00023010 File Offset: 0x00021210
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x00023018 File Offset: 0x00021218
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
		/// Gets or sets the condition.
		/// </summary>
		/// <value>The condition.</value>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x00023021 File Offset: 0x00021221
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x00023029 File Offset: 0x00021229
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
		/// Gets or sets the start name of the parameter.
		/// </summary>
		/// <value>The start name of the parameter.</value>
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x00023032 File Offset: 0x00021232
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x0002303A File Offset: 0x0002123A
		public string StartParameterName
		{
			get
			{
				return this.startParameterName;
			}
			set
			{
				this.startParameterName = value;
			}
		}

		/// <summary>
		/// Gets or sets the end name of the parameter.
		/// </summary>
		/// <value>The end name of the parameter.</value>
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x00023043 File Offset: 0x00021243
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x0002304B File Offset: 0x0002124B
		public string EndParameterName
		{
			get
			{
				return this.endParameterName;
			}
			set
			{
				this.endParameterName = value;
			}
		}

		// Token: 0x04000335 RID: 821
		private string columnName;

		// Token: 0x04000336 RID: 822
		private Where.WhereCondition condition;

		// Token: 0x04000337 RID: 823
		private DateTime endDate;

		// Token: 0x04000338 RID: 824
		private string endParameterName;

		// Token: 0x04000339 RID: 825
		private DateTime startDate;

		// Token: 0x0400033A RID: 826
		private string startParameterName;

		// Token: 0x0400033B RID: 827
		private string tableName;
	}
}
