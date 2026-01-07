using System;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Creates an ORDER BY statement for ANSI SQL
	/// </summary>
	// Token: 0x02000084 RID: 132
	[Serializable]
	public class OrderBy
	{
		// Token: 0x06000716 RID: 1814 RVA: 0x000232D7 File Offset: 0x000214D7
		private OrderBy()
		{
		}

		/// <summary>
		/// Gets or sets the order string.
		/// </summary>
		/// <value>The order string.</value>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x000232DF File Offset: 0x000214DF
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x000232E7 File Offset: 0x000214E7
		public string OrderString
		{
			get
			{
				return this.orderString;
			}
			set
			{
				this.orderString = value;
			}
		}

		/// <summary>
		/// Trims the directive.
		/// </summary>
		// Token: 0x06000719 RID: 1817 RVA: 0x000232F0 File Offset: 0x000214F0
		public void TrimDirective()
		{
			if (!string.IsNullOrEmpty(this.orderString))
			{
				this.orderString = this.orderString.Replace(" ORDER BY ", string.Empty).Trim();
			}
		}

		/// <summary>
		/// Specifies that query will ordered by the passed column in descending order. Allows table alias to explicity set.
		/// This is the preferred method for specifying order. It is provider neutral and will ensure full qualification of column names.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="tableAlias">The table alias.</param>
		/// <returns></returns>
		// Token: 0x0600071A RID: 1818 RVA: 0x00023320 File Offset: 0x00021520
		public static OrderBy Desc(TableSchema.TableColumn tableColumn, string tableAlias)
		{
			return new OrderBy
			{
				orderString = Utility.QualifyColumnName(tableAlias, tableColumn.ColumnName, tableColumn.Table.Provider) + " DESC"
			};
		}

		/// <summary>
		/// Specifies that query will ordered by the passed column in descending order.
		/// This is the preferred method for specifying order. It is provider neutral and will ensure full qualification of column names.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x0600071B RID: 1819 RVA: 0x0002335C File Offset: 0x0002155C
		public static OrderBy Desc(TableSchema.TableColumn tableColumn)
		{
			return new OrderBy
			{
				orderString = tableColumn.QualifiedName + " DESC"
			};
		}

		/// <summary>
		/// Specifies that query will ordered by the passed column in descending order.
		/// This method is NOT provider neutral! Pass a TableColumn instead to ensure provider-neutral unambiguous column definition.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x0600071C RID: 1820 RVA: 0x00023388 File Offset: 0x00021588
		public static OrderBy Desc(string columnName)
		{
			return new OrderBy
			{
				orderString = "[" + columnName + "] DESC"
			};
		}

		/// <summary>
		/// Specifies that query will ordered by the passed column in ascending order. Allows table alias to explicity set.
		/// This is the preferred method for specifying order. It is provider neutral and will ensure full qualification of column names.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="tableAlias">The table alias.</param>
		/// <returns></returns>
		// Token: 0x0600071D RID: 1821 RVA: 0x000233B4 File Offset: 0x000215B4
		public static OrderBy Asc(TableSchema.TableColumn tableColumn, string tableAlias)
		{
			return new OrderBy
			{
				orderString = Utility.QualifyColumnName(tableAlias, tableColumn.ColumnName, tableColumn.Table.Provider) + " ASC"
			};
		}

		/// <summary>
		/// Specifies that query will ordered by the passed column in ascending order.
		/// This is the preferred method for specifying order. It is provider neutral and will ensure full qualification of column names.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x0600071E RID: 1822 RVA: 0x000233F0 File Offset: 0x000215F0
		public static OrderBy Asc(TableSchema.TableColumn tableColumn)
		{
			return new OrderBy
			{
				orderString = tableColumn.QualifiedName + " ASC"
			};
		}

		/// <summary>
		/// Specifies that query will ordered by the passed column in ascending order.
		/// This method is NOT provider neutral! Pass a TableColumn instead to ensure provider-neutral unambiguous column definition.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x0600071F RID: 1823 RVA: 0x0002341C File Offset: 0x0002161C
		public static OrderBy Asc(string columnName)
		{
			return new OrderBy
			{
				orderString = "[" + columnName + "] ASC"
			};
		}

		/// <summary>
		/// Passeds the value.
		/// </summary>
		/// <param name="orderByValue">The order by value.</param>
		/// <returns></returns>
		// Token: 0x06000720 RID: 1824 RVA: 0x00023448 File Offset: 0x00021648
		public static OrderBy PassedValue(string orderByValue)
		{
			return new OrderBy
			{
				orderString = orderByValue
			};
		}

		// Token: 0x04000346 RID: 838
		private string orderString;
	}
}
