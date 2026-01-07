using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;
using SubSonic.Sugar;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Creates a SQL Statement and SQL Commands
	/// </summary>
	// Token: 0x02000086 RID: 134
	public class Query
	{
		/// <summary>
		/// Gets or sets the schema.
		/// </summary>
		/// <value>The schema.</value>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x0002346B File Offset: 0x0002166B
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x00023473 File Offset: 0x00021673
		public TableSchema.Table Schema
		{
			get
			{
				return this.table;
			}
			set
			{
				this.table = value;
			}
		}

		/// <summary>
		/// Gets the update settings.
		/// </summary>
		/// <value>The update settings.</value>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x0002347C File Offset: 0x0002167C
		internal Hashtable UpdateSettings
		{
			get
			{
				return this.updateSettings;
			}
		}

		/// <summary>
		/// Parses the and run SQL file.
		/// </summary>
		/// <param name="sqlFilePath">The SQL file path.</param>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x06000725 RID: 1829 RVA: 0x00023484 File Offset: 0x00021684
		public static void ParseAndRunSqlFile(string sqlFilePath, string providerName)
		{
			string fileText = Files.GetFileText(sqlFilePath);
			Query.ParseAndRunSqlCommand(fileText, providerName);
		}

		/// <summary>
		/// Parses the and run SQL command.
		/// </summary>
		/// <param name="sqlText">The SQL text.</param>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x06000726 RID: 1830 RVA: 0x000234A0 File Offset: 0x000216A0
		public static void ParseAndRunSqlCommand(string sqlText, string providerName)
		{
			Regex regex = new Regex("^GO", RegexOptions.IgnoreCase | RegexOptions.Multiline);
			string[] array = regex.Split(sqlText);
			foreach (string sql in array)
			{
				QueryCommand cmd = new QueryCommand(sql, providerName);
				DataService.ExecuteQuery(cmd);
			}
		}

		/// <summary>
		/// Builds the table schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000727 RID: 1831 RVA: 0x000234EC File Offset: 0x000216EC
		public static TableSchema.Table BuildTableSchema(string tableName)
		{
			return Query.BuildTableSchema(tableName, string.Empty);
		}

		/// <summary>
		/// Builds the table schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000728 RID: 1832 RVA: 0x000234F9 File Offset: 0x000216F9
		public static TableSchema.Table BuildTableSchema(string tableName, string providerName)
		{
			return DataService.GetTableSchema(tableName, providerName);
		}

		/// <summary>
		/// Takes the enum value and returns the proper SQL
		/// </summary>
		/// <param name="comp">The Comparison enum whose SQL equivalent will be returned</param>
		/// <returns></returns>
		// Token: 0x06000729 RID: 1833 RVA: 0x00023502 File Offset: 0x00021702
		public static string GetComparisonOperator(Comparison comp)
		{
			return Where.GetComparisonOperator(comp);
		}

		/// <summary>
		/// Adds the update setting.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="value">The value.</param>
		/// <returns></returns>
		// Token: 0x0600072A RID: 1834 RVA: 0x0002350C File Offset: 0x0002170C
		public Query AddUpdateSetting(string columnName, object value)
		{
			if (Utility.IsMatch(value.ToString(), bool.FalseString))
			{
				value = 0;
			}
			else if (Utility.IsMatch(value.ToString(), bool.TrueString))
			{
				value = 1;
			}
			if (this.updateSettings == null)
			{
				this.updateSettings = new Hashtable();
			}
			if (this.updateSettings.Contains(columnName))
			{
				this.updateSettings.Remove(columnName);
			}
			this.updateSettings.Add(columnName, value);
			this.QueryType = QueryType.Update;
			return this;
		}

		/// <summary>
		/// Gets the type of the db.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x0600072B RID: 1835 RVA: 0x00023594 File Offset: 0x00021794
		private DbType GetDbType(string columnName)
		{
			TableSchema.TableColumn column = this.table.GetColumn(columnName);
			if (column == null)
			{
				throw new ArgumentException("There is no column named '" + columnName + "' in table " + this.table.Name, "columnName");
			}
			return column.DataType;
		}

		/// <summary>
		/// DISTINCTs this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600072C RID: 1836 RVA: 0x000235DD File Offset: 0x000217DD
		public Query DISTINCT()
		{
			this.isDistinct = true;
			return this;
		}

		/// <summary>
		/// Creates an IN statement based on the passed-in object array.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="listItems">The list items.</param>
		/// <returns></returns>
		// Token: 0x0600072D RID: 1837 RVA: 0x000235E8 File Offset: 0x000217E8
		public Query IN(string columnName, object[] listItems)
		{
			this.inColumn = columnName;
			if (listItems == null || listItems.Length == 0)
			{
				listItems = new object[]
				{
					"NULL"
				};
			}
			this.inList = listItems;
			return this;
		}

		/// <summary>
		/// Creates an IN list based on a passed in ArrayList
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="listItems">The list items.</param>
		/// <returns></returns>
		// Token: 0x0600072E RID: 1838 RVA: 0x00023620 File Offset: 0x00021820
		public Query IN(string columnName, ArrayList listItems)
		{
			this.inColumn = columnName;
			if (listItems == null)
			{
				listItems = new ArrayList();
			}
			if (listItems.Count == 0)
			{
				listItems.Add("NULL");
			}
			this.inList = new object[listItems.Count];
			for (int i = 0; i < listItems.Count; i++)
			{
				this.inList[i] = listItems[i];
			}
			return this;
		}

		/// <summary>
		/// Creates an IN statement from a passed-in ListItemCollection. Only the selected list items will be included.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="listItems">The list items.</param>
		/// <returns></returns>
		// Token: 0x0600072F RID: 1839 RVA: 0x00023684 File Offset: 0x00021884
		public Query IN(string columnName, ListItemCollection listItems)
		{
			this.inColumn = columnName;
			this.inList = new object[listItems.Count];
			int num = 0;
			foreach (object obj in listItems)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Selected)
				{
					this.inList[num] = listItem.Value;
					num++;
				}
			}
			return this;
		}

		/// <summary>
		/// Creates an NOT IN statement based on the passed-in object array.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="listItems">The list items.</param>
		/// <returns></returns>
		// Token: 0x06000730 RID: 1840 RVA: 0x00023708 File Offset: 0x00021908
		public Query NOT_IN(string columnName, object[] listItems)
		{
			this.notInColumn = columnName;
			if (listItems == null || listItems.Length == 0)
			{
				listItems = new object[]
				{
					"NULL"
				};
			}
			this.notInList = listItems;
			return this;
		}

		/// <summary>
		/// Creates an NOT IN list based on a passed in ArrayList
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="listItems">The list items.</param>
		/// <returns></returns>
		// Token: 0x06000731 RID: 1841 RVA: 0x00023740 File Offset: 0x00021940
		public Query NOT_IN(string columnName, ArrayList listItems)
		{
			this.notInColumn = columnName;
			if (listItems == null)
			{
				listItems = new ArrayList();
			}
			if (listItems.Count == 0)
			{
				listItems.Add("NULL");
			}
			this.notInList = new object[listItems.Count];
			for (int i = 0; i < listItems.Count; i++)
			{
				this.notInList[i] = listItems[i];
			}
			return this;
		}

		/// <summary>
		/// Creates an NOT IN statement from a passed-in ListItemCollection. Only the selected list items will be included.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="listItems">The list items.</param>
		/// <returns></returns>
		// Token: 0x06000732 RID: 1842 RVA: 0x000237A4 File Offset: 0x000219A4
		public Query NOT_IN(string columnName, ListItemCollection listItems)
		{
			this.notInColumn = columnName;
			this.notInList = new object[listItems.Count];
			int num = 0;
			foreach (object obj in listItems)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Selected)
				{
					this.notInList[num] = listItem.Value;
					num++;
				}
			}
			return this;
		}

		/// <summary>
		/// ANDs the specified expression.
		/// </summary>
		/// <param name="expression">The expression.</param>
		/// <returns></returns>
		// Token: 0x06000733 RID: 1843 RVA: 0x00023828 File Offset: 0x00021A28
		public Query AND(string expression)
		{
			Where where = Where.ParseExpression(expression, Where.WhereCondition.AND);
			if (where != null)
			{
				where.TableName = this.table.Name;
				where.DbType = this.GetDbType(where.ColumnName);
				this.AddWhere(where);
			}
			return this;
		}

		/// <summary>
		/// ORs the specified expression.
		/// </summary>
		/// <param name="expression">The expression.</param>
		/// <returns></returns>
		// Token: 0x06000734 RID: 1844 RVA: 0x0002386C File Offset: 0x00021A6C
		public Query OR(string expression)
		{
			Where where = Where.ParseExpression(expression, Where.WhereCondition.OR);
			if (where != null)
			{
				where.TableName = this.table.Name;
				where.DbType = this.GetDbType(where.ColumnName);
				this.AddWhere(where);
			}
			return this;
		}

		/// <summary>
		/// ANDs the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000735 RID: 1845 RVA: 0x000238B0 File Offset: 0x00021AB0
		public Query AND(string columnName, object paramValue)
		{
			this.AddWhere(this.table.Name, columnName, Comparison.Equals, paramValue);
			return this;
		}

		/// <summary>
		/// ANDs the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000736 RID: 1846 RVA: 0x000238C8 File Offset: 0x00021AC8
		public Query AND(string columnName, Comparison comp, object paramValue)
		{
			this.AddWhere(this.table.Name, columnName, comp, paramValue);
			return this;
		}

		/// <summary>
		/// ANDs the specified table name.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000737 RID: 1847 RVA: 0x000238E0 File Offset: 0x00021AE0
		public Query AND(string tableName, string columnName, object paramValue)
		{
			this.AddWhere(tableName, columnName, Comparison.Equals, paramValue);
			return this;
		}

		/// <summary>
		/// ANDs the specified table name.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000738 RID: 1848 RVA: 0x000238EE File Offset: 0x00021AEE
		public Query AND(string tableName, string columnName, Comparison comp, object paramValue)
		{
			return this.AddWhere(tableName, columnName, columnName, comp, paramValue);
		}

		/// <summary>
		/// ORs the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000739 RID: 1849 RVA: 0x000238FC File Offset: 0x00021AFC
		public Query OR(string columnName, object paramValue)
		{
			this.AddWhere(this.table.Name, columnName, columnName, Comparison.Equals, paramValue, Where.WhereCondition.OR);
			return this;
		}

		/// <summary>
		/// ORs the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x0600073A RID: 1850 RVA: 0x00023916 File Offset: 0x00021B16
		public Query OR(string columnName, Comparison comp, object paramValue)
		{
			this.AddWhere(this.table.Name, columnName, columnName, comp, paramValue, Where.WhereCondition.OR);
			return this;
		}

		/// <summary>
		/// ORs the specified table name.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x0600073B RID: 1851 RVA: 0x00023930 File Offset: 0x00021B30
		public Query OR(string tableName, string columnName, object paramValue)
		{
			this.AddWhere(tableName, columnName, columnName, Comparison.Equals, paramValue, Where.WhereCondition.OR);
			return this;
		}

		/// <summary>
		/// ORs the specified table name.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x0600073C RID: 1852 RVA: 0x00023940 File Offset: 0x00021B40
		public Query OR(string tableName, string columnName, Comparison comp, object paramValue)
		{
			this.AddWhere(tableName, columnName, columnName, comp, paramValue, Where.WhereCondition.OR);
			return this;
		}

		/// <summary>
		/// WHEREs the specified expression.
		/// </summary>
		/// <param name="expression">The expression.</param>
		/// <returns></returns>
		// Token: 0x0600073D RID: 1853 RVA: 0x00023954 File Offset: 0x00021B54
		public Query WHERE(string expression)
		{
			Where where = Where.ParseExpression(expression, Where.WhereCondition.AND);
			if (where != null)
			{
				where.TableName = this.table.Name;
				where.DbType = this.GetDbType(where.ColumnName);
				this.AddWhere(where);
			}
			return this;
		}

		/// <summary>
		/// WHEREs the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x0600073E RID: 1854 RVA: 0x00023998 File Offset: 0x00021B98
		public Query WHERE(string columnName, object paramValue)
		{
			this.AddWhere(this.table.Name, columnName, Comparison.Equals, paramValue);
			return this;
		}

		/// <summary>
		/// WHEREs the specified table name.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x0600073F RID: 1855 RVA: 0x000239B0 File Offset: 0x00021BB0
		public Query WHERE(string tableName, string columnName, object paramValue)
		{
			this.AddWhere(tableName, columnName, Comparison.Equals, paramValue);
			return this;
		}

		/// <summary>
		/// WHEREs the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000740 RID: 1856 RVA: 0x000239BE File Offset: 0x00021BBE
		public Query WHERE(string columnName, Comparison comp, object paramValue)
		{
			this.AddWhere(this.table.Name, columnName, comp, paramValue);
			return this;
		}

		/// <summary>
		/// WHEREs the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="constraint">The constraint.</param>
		/// <returns></returns>
		// Token: 0x06000741 RID: 1857 RVA: 0x000239D6 File Offset: 0x00021BD6
		public Query WHERE(string columnName, IConstraint constraint)
		{
			this.AddWhere(this.table.Name, columnName, constraint.Comparison, constraint.Value);
			return this;
		}

		/// <summary>
		/// WHEREs the specified table name.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000742 RID: 1858 RVA: 0x000239F8 File Offset: 0x00021BF8
		public Query WHERE(string tableName, string columnName, Comparison comp, object paramValue)
		{
			return this.AddWhere(tableName, columnName, columnName, comp, paramValue);
		}

		/// <summary>
		/// WHEREs the specified table name.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000743 RID: 1859 RVA: 0x00023A06 File Offset: 0x00021C06
		public Query WHERE(string tableName, string parameterName, string columnName, Comparison comp, object paramValue)
		{
			this.AddWhere(tableName, parameterName, columnName, comp, paramValue, Where.WhereCondition.AND);
			return this;
		}

		/// <summary>
		/// WHEREs the specified table name.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <param name="condition">The condition.</param>
		/// <returns></returns>
		// Token: 0x06000744 RID: 1860 RVA: 0x00023A18 File Offset: 0x00021C18
		public Query WHERE(string tableName, string parameterName, string columnName, Comparison comp, object paramValue, Where.WhereCondition condition)
		{
			this.AddWhere(tableName, parameterName, columnName, comp, paramValue, condition);
			return this;
		}

		/// <summary>
		/// ORDEs the r_ BY.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x06000745 RID: 1861 RVA: 0x00023A2B File Offset: 0x00021C2B
		public Query ORDER_BY(TableSchema.TableColumn tableColumn)
		{
			return this.ORDER_BY(tableColumn, " ASC");
		}

		/// <summary>
		/// ORDEs the r_ BY.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="sortDirection">The sort direction.</param>
		/// <returns></returns>
		// Token: 0x06000746 RID: 1862 RVA: 0x00023A3C File Offset: 0x00021C3C
		public Query ORDER_BY(TableSchema.TableColumn tableColumn, string sortDirection)
		{
			if (string.IsNullOrEmpty(sortDirection) || Utility.IsMatch(sortDirection, " ASC", true))
			{
				this.AddQueryToCollection(OrderBy.Asc(tableColumn));
			}
			else if (Utility.IsMatch(sortDirection, " DESC", true))
			{
				this.AddQueryToCollection(OrderBy.Desc(tableColumn));
			}
			return this;
		}

		/// <summary>
		/// ORDEs the r_ BY.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="sortDirection">The sort direction.</param>
		/// <param name="tableAlias">The table alias.</param>
		/// <returns></returns>
		// Token: 0x06000747 RID: 1863 RVA: 0x00023A88 File Offset: 0x00021C88
		public Query ORDER_BY(TableSchema.TableColumn tableColumn, string sortDirection, string tableAlias)
		{
			if (!string.IsNullOrEmpty(tableAlias))
			{
				if (string.IsNullOrEmpty(sortDirection) || Utility.IsMatch(sortDirection, " ASC", true))
				{
					this.AddQueryToCollection(OrderBy.Asc(tableColumn, tableAlias));
				}
				else if (Utility.IsMatch(sortDirection, " DESC", true))
				{
					this.AddQueryToCollection(OrderBy.Desc(tableColumn, tableAlias));
				}
				return this;
			}
			return this.ORDER_BY(tableColumn, sortDirection);
		}

		/// <summary>
		/// ORDEs the r_ BY.
		/// </summary>
		/// <param name="orderExpression">The order expression.</param>
		/// <returns></returns>
		// Token: 0x06000748 RID: 1864 RVA: 0x00023AE9 File Offset: 0x00021CE9
		public Query ORDER_BY(string orderExpression)
		{
			this.AddQueryToCollection(OrderBy.PassedValue(orderExpression));
			return this;
		}

		/// <summary>
		/// ORDEs the r_ BY.
		/// </summary>
		/// <param name="orderExpression">The order expression.</param>
		/// <param name="sortDirection">The sort direction.</param>
		/// <returns></returns>
		// Token: 0x06000749 RID: 1865 RVA: 0x00023AF8 File Offset: 0x00021CF8
		public Query ORDER_BY(string orderExpression, string sortDirection)
		{
			sortDirection = sortDirection.Trim();
			if (!string.IsNullOrEmpty(sortDirection))
			{
				if (Utility.IsMatch(sortDirection, " ASC", true))
				{
					this.AddQueryToCollection(OrderBy.Asc(orderExpression));
				}
				else if (Utility.IsMatch(sortDirection, " DESC", true))
				{
					this.AddQueryToCollection(OrderBy.Desc(orderExpression));
				}
			}
			else
			{
				this.ORDER_BY(orderExpression);
			}
			return this;
		}

		/// <summary>
		/// Adds the query to collection.
		/// </summary>
		/// <param name="orderBy">The order by.</param>
		// Token: 0x0600074A RID: 1866 RVA: 0x00023B56 File Offset: 0x00021D56
		private void AddQueryToCollection(OrderBy orderBy)
		{
			if (this.OrderByCollection.Count > 0)
			{
				orderBy.TrimDirective();
			}
			this.OrderByCollection.Add(orderBy);
		}

		/// <summary>
		/// Os the r_ BETWEE n_ AND.
		/// </summary>
		/// <param name="columName">Name of the colum.</param>
		/// <param name="dateTimeStart">The date time start.</param>
		/// <param name="dateTimeEnd">The date time end.</param>
		/// <returns></returns>
		// Token: 0x0600074B RID: 1867 RVA: 0x00023B78 File Offset: 0x00021D78
		public Query OR_BETWEEN_AND(string columName, string dateTimeStart, string dateTimeEnd)
		{
			this.OR_BETWEEN_AND(columName, DateTime.Parse(dateTimeStart), DateTime.Parse(dateTimeEnd));
			return this;
		}

		/// <summary>
		/// BETWEEs the n_ AND.
		/// </summary>
		/// <param name="columName">Name of the colum.</param>
		/// <param name="dateTimeStart">The date time start.</param>
		/// <param name="dateTimeEnd">The date time end.</param>
		/// <returns></returns>
		// Token: 0x0600074C RID: 1868 RVA: 0x00023B8F File Offset: 0x00021D8F
		public Query BETWEEN_AND(string columName, string dateTimeStart, string dateTimeEnd)
		{
			this.BETWEEN_AND(columName, DateTime.Parse(dateTimeStart), DateTime.Parse(dateTimeEnd));
			return this;
		}

		/// <summary>
		/// Os the r_ BETWEE n_ AND.
		/// </summary>
		/// <param name="columName">Name of the colum.</param>
		/// <param name="dateStart">The date start.</param>
		/// <param name="dateEnd">The date end.</param>
		/// <returns></returns>
		// Token: 0x0600074D RID: 1869 RVA: 0x00023BA6 File Offset: 0x00021DA6
		public Query OR_BETWEEN_AND(string columName, DateTime dateStart, DateTime dateEnd)
		{
			this.AddBetweenAnd(this.table.Name, columName, dateStart, dateEnd, Where.WhereCondition.OR);
			return this;
		}

		/// <summary>
		/// BETWEEs the n_ AND.
		/// </summary>
		/// <param name="columName">Name of the colum.</param>
		/// <param name="dateStart">The date start.</param>
		/// <param name="dateEnd">The date end.</param>
		/// <returns></returns>
		// Token: 0x0600074E RID: 1870 RVA: 0x00023BBF File Offset: 0x00021DBF
		public Query BETWEEN_AND(string columName, DateTime dateStart, DateTime dateEnd)
		{
			this.AddBetweenAnd(this.table.Name, columName, dateStart, dateEnd);
			return this;
		}

		/// <summary>
		/// BETWEEs the n_ AND.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columName">Name of the colum.</param>
		/// <param name="dateStart">The date start.</param>
		/// <param name="dateEnd">The date end.</param>
		/// <param name="condition">The condition.</param>
		/// <returns></returns>
		// Token: 0x0600074F RID: 1871 RVA: 0x00023BD7 File Offset: 0x00021DD7
		public Query BETWEEN_AND(string tableName, string columName, DateTime dateStart, DateTime dateEnd, Where.WhereCondition condition)
		{
			this.AddBetweenAnd(tableName, columName, dateStart, dateEnd, condition);
			return this;
		}

		/// <summary>
		/// BETWEEs the n_ VALUES.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="value1">The value1.</param>
		/// <param name="value2">The value2.</param>
		/// <returns></returns>
		// Token: 0x06000750 RID: 1872 RVA: 0x00023BE8 File Offset: 0x00021DE8
		public Query BETWEEN_VALUES(string columnName, object value1, object value2)
		{
			this.AddBetweenValues(columnName, value1, value2);
			return this;
		}

		/// <summary>
		/// Adds the between values.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="value1">The value1.</param>
		/// <param name="value2">The value2.</param>
		/// <returns></returns>
		// Token: 0x06000751 RID: 1873 RVA: 0x00023BF5 File Offset: 0x00021DF5
		public Query AddBetweenValues(string columnName, object value1, object value2)
		{
			this.AddWhere(columnName, Comparison.GreaterOrEquals, value1);
			this.AddWhere(this.table.Name, columnName + "2", columnName, Comparison.LessOrEquals, value2);
			return this;
		}

		/// <summary>
		/// Adds the where.
		/// </summary>
		/// <param name="where">The where.</param>
		/// <returns></returns>
		// Token: 0x06000752 RID: 1874 RVA: 0x00023C24 File Offset: 0x00021E24
		public Query AddWhere(Where where)
		{
			where.ParameterName = Utility.PrefixParameter(where.ParameterName.Trim() + this.wheres.Count, this.Provider);
			where.DbType = this.GetDbType(where.ColumnName.Trim());
			this.wheres.Add(where);
			if (string.IsNullOrEmpty(where.TableName))
			{
				where.TableName = this.table.Name;
				TableSchema.TableColumn column = this.table.GetColumn(where.ColumnName);
				if (column != null)
				{
					where.DbType = column.DataType;
				}
			}
			return this;
		}

		/// <summary>
		/// Adds the where.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000753 RID: 1875 RVA: 0x00023CC5 File Offset: 0x00021EC5
		public Query AddWhere(string columnName, object paramValue)
		{
			return this.AddWhere(this.table.Name, columnName, Comparison.Equals, paramValue);
		}

		/// <summary>
		/// Adds the where.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000754 RID: 1876 RVA: 0x00023CDB File Offset: 0x00021EDB
		public Query AddWhere(string tableName, string columnName, object paramValue)
		{
			return this.AddWhere(tableName, columnName, Comparison.Equals, paramValue);
		}

		/// <summary>
		/// Adds the where.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000755 RID: 1877 RVA: 0x00023CE7 File Offset: 0x00021EE7
		public Query AddWhere(string columnName, Comparison comp, object paramValue)
		{
			return this.AddWhere(this.table.Name, columnName, comp, paramValue);
		}

		/// <summary>
		/// Adds the where.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000756 RID: 1878 RVA: 0x00023CFD File Offset: 0x00021EFD
		public Query AddWhere(string tableName, string columnName, Comparison comp, object paramValue)
		{
			return this.AddWhere(tableName, columnName, columnName, comp, paramValue, Where.WhereCondition.AND);
		}

		/// <summary>
		/// Adds the where.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <returns></returns>
		// Token: 0x06000757 RID: 1879 RVA: 0x00023D0C File Offset: 0x00021F0C
		public Query AddWhere(string tableName, string parameterName, string columnName, Comparison comp, object paramValue)
		{
			return this.AddWhere(tableName, parameterName, columnName, comp, paramValue, Where.WhereCondition.AND);
		}

		/// <summary>
		/// Adds the where.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="paramValue">The param value.</param>
		/// <param name="condition">The condition.</param>
		/// <returns></returns>
		// Token: 0x06000758 RID: 1880 RVA: 0x00023D1C File Offset: 0x00021F1C
		public Query AddWhere(string tableName, string parameterName, string columnName, Comparison comp, object paramValue, Where.WhereCondition condition)
		{
			return this.AddWhere(new Where
			{
				ColumnName = columnName,
				ParameterValue = paramValue,
				Comparison = comp,
				TableName = tableName,
				Condition = condition
			});
		}

		/// <summary>
		/// Adds the between and.
		/// </summary>
		/// <param name="columName">Name of the colum.</param>
		/// <param name="dateStart">The date start.</param>
		/// <param name="dateEnd">The date end.</param>
		/// <returns></returns>
		// Token: 0x06000759 RID: 1881 RVA: 0x00023D5C File Offset: 0x00021F5C
		public Query AddBetweenAnd(string columName, DateTime dateStart, DateTime dateEnd)
		{
			return this.AddBetweenAnd(this.table.Name, columName, dateStart, dateEnd);
		}

		/// <summary>
		/// Adds the between and.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columName">Name of the colum.</param>
		/// <param name="dateStart">The date start.</param>
		/// <param name="dateEnd">The date end.</param>
		/// <param name="condition">The condition.</param>
		/// <returns></returns>
		// Token: 0x0600075A RID: 1882 RVA: 0x00023D74 File Offset: 0x00021F74
		public Query AddBetweenAnd(string tableName, string columName, DateTime dateStart, DateTime dateEnd, Where.WhereCondition condition)
		{
			BetweenAnd betweenAnd = new BetweenAnd();
			betweenAnd.ColumnName = columName;
			betweenAnd.TableName = tableName;
			betweenAnd.StartDate = dateStart;
			betweenAnd.EndDate = dateEnd;
			betweenAnd.Condition = condition;
			betweenAnd.StartParameterName = "start" + betweenAnd.ColumnName + this.betweens.Count;
			betweenAnd.EndParameterName = "end" + betweenAnd.ColumnName + this.betweens.Count;
			return this.AddBetweenAnd(betweenAnd);
		}

		/// <summary>
		/// Adds the between and.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columName">Name of the colum.</param>
		/// <param name="dateStart">The date start.</param>
		/// <param name="dateEnd">The date end.</param>
		/// <returns></returns>
		// Token: 0x0600075B RID: 1883 RVA: 0x00023DFF File Offset: 0x00021FFF
		public Query AddBetweenAnd(string tableName, string columName, DateTime dateStart, DateTime dateEnd)
		{
			return this.AddBetweenAnd(tableName, columName, dateStart, dateEnd, Where.WhereCondition.AND);
		}

		/// <summary>
		/// Adds the between and.
		/// </summary>
		/// <param name="between">The between.</param>
		/// <returns></returns>
		// Token: 0x0600075C RID: 1884 RVA: 0x00023E0D File Offset: 0x0002200D
		public Query AddBetweenAnd(BetweenAnd between)
		{
			if (string.IsNullOrEmpty(between.TableName))
			{
				between.TableName = this.table.Name;
			}
			this.betweens.Add(between);
			return this;
		}

		/// <summary>
		/// Creates a SELECT command based on the Query object's settings.
		/// If you need a more complex query you should consider using a Stored Procedure
		/// </summary>
		/// <returns>System.Data.Common.SqlCommand</returns>
		// Token: 0x0600075D RID: 1885 RVA: 0x00023E3A File Offset: 0x0002203A
		public QueryCommand BuildSelectCommand()
		{
			this.queryType = QueryType.Select;
			return DataService.BuildCommand(this);
		}

		/// <summary>
		/// Builds a Delete command based on a give WHERE condition
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600075E RID: 1886 RVA: 0x00023E49 File Offset: 0x00022049
		public QueryCommand BuildDeleteCommand()
		{
			this.queryType = QueryType.Delete;
			return DataService.BuildCommand(this);
		}

		/// <summary>
		/// Builds an update query for this table with the passed-in hash values
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600075F RID: 1887 RVA: 0x00023E58 File Offset: 0x00022058
		public QueryCommand BuildUpdateCommand()
		{
			this.queryType = QueryType.Update;
			return DataService.BuildCommand(this);
		}

		/// <summary>
		/// Builds an query for this table based on the QueryType
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000760 RID: 1888 RVA: 0x00023E67 File Offset: 0x00022067
		public QueryCommand BuildCommand()
		{
			return DataService.BuildCommand(this);
		}

		/// <summary>
		/// Returns the SQL generated for this command
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000761 RID: 1889 RVA: 0x00023E6F File Offset: 0x0002206F
		public string GetSql()
		{
			return DataService.GetSql(this);
		}

		/// <summary>
		/// Inspects this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000762 RID: 1890 RVA: 0x00023E78 File Offset: 0x00022078
		public string Inspect()
		{
			bool flag = HttpContext.Current != null;
			DateTime now = DateTime.Now;
			StringBuilder stringBuilder = new StringBuilder();
			DataSet dataSet = DataService.GetDataSet(this.GetCommand());
			TimeSpan timeSpan = new TimeSpan(DateTime.Now.Ticks - now.Ticks);
			if (flag)
			{
				stringBuilder.Append("<h2>Query Inspection: " + this.Schema.Name + "</h2>");
				stringBuilder.Append("<b>Execution Time:</b> " + timeSpan.Milliseconds + " milliseconds <br/><br/>");
				stringBuilder.Append("<b>Query: </b><xmp>" + this.GetSql() + "</xmp><br/><br/>");
				stringBuilder.Append(DataProvider.BuildWhere(this));
				stringBuilder.Append("<br/>");
			}
			else
			{
				stringBuilder.Append("Query Inspection: " + this.Schema.Name + Environment.NewLine);
				stringBuilder.Append(string.Concat(new object[]
				{
					"Execution Time: ",
					timeSpan.Milliseconds,
					" milliseconds",
					Environment.NewLine,
					Environment.NewLine
				}));
				stringBuilder.Append("Query: " + this.GetSql() + Environment.NewLine + Environment.NewLine);
				stringBuilder.Append(DataProvider.BuildWhere(this));
				stringBuilder.Append(Environment.NewLine);
			}
			if (dataSet != null)
			{
				if (dataSet.Tables.Count > 0)
				{
					DataTable tbl = dataSet.Tables[0];
					if (flag)
					{
						stringBuilder.Append("<b>Total Records:</b> ");
						stringBuilder.Append(dataSet.Tables[0].Rows.Count.ToString());
						stringBuilder.Append("<br/><br/>");
						stringBuilder.Append(Utility.DataTableToHtmlTable(tbl, "80%"));
					}
					else
					{
						stringBuilder.Append("Total Records: ");
						stringBuilder.Append(dataSet.Tables[0].Rows.Count.ToString());
					}
				}
			}
			else
			{
				stringBuilder.Append("No Data");
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Returns the number of records matching the current query.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000763 RID: 1891 RVA: 0x000240AC File Offset: 0x000222AC
		public int GetRecordCount()
		{
			return DataService.GetRecordCount(this);
		}

		/// <summary>
		/// Returns an IDataReader using the passed-in command
		/// </summary>
		/// <returns>IDataReader</returns>
		// Token: 0x06000764 RID: 1892 RVA: 0x000240B4 File Offset: 0x000222B4
		public IDataReader ExecuteReader()
		{
			return DataService.GetReader(this.GetCommand());
		}

		/// <summary>
		/// Returns a DataSet based on the passed-in command
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000765 RID: 1893 RVA: 0x000240C1 File Offset: 0x000222C1
		public DataSet ExecuteDataSet()
		{
			return DataService.GetDataSet(this.GetCommand());
		}

		/// <summary>
		/// Executes the data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000766 RID: 1894 RVA: 0x000240CE File Offset: 0x000222CE
		public T ExecuteDataSet<T>() where T : DataSet, new()
		{
			return DataService.GetDataSet<T>(this.GetCommand());
		}

		/// <summary>
		/// Returns a DataSet based on the passed-in command
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000767 RID: 1895 RVA: 0x000240DB File Offset: 0x000222DB
		public DataSet ExecuteJoinedDataSet()
		{
			return this.ExecuteJoinedDataSet<DataSet>();
		}

		/// <summary>
		/// Executes the joined data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000768 RID: 1896 RVA: 0x000240E4 File Offset: 0x000222E4
		public T ExecuteJoinedDataSet<T>() where T : DataSet, new()
		{
			StringBuilder stringBuilder = new StringBuilder("SELECT ");
			string value = " FROM " + this.table.QualifiedName;
			StringBuilder stringBuilder2 = new StringBuilder();
			int i = 0;
			while (i < this.table.Columns.Count)
			{
				string value2 = " INNER JOIN ";
				TableSchema.TableColumn tableColumn = this.table.Columns[i];
				if (tableColumn.IsNullable)
				{
					value2 = " LEFT JOIN ";
				}
				StringBuilder stringBuilder3;
				if (i == 0 && tableColumn.IsForeignKey && !string.IsNullOrEmpty(tableColumn.ForeignKeyTableName) && Utility.IsMappingTable(this.table))
				{
					stringBuilder3 = new StringBuilder(Utility.QualifyColumnName(this.table.Name, tableColumn.ColumnName, this.table.Provider));
					stringBuilder3.Append(" AS ");
					stringBuilder3.Append("PK" + tableColumn.ColumnName);
					if (i + 1 != this.table.Columns.Count)
					{
						stringBuilder3.Append(", ");
					}
					stringBuilder.Append(stringBuilder3);
				}
				if (!tableColumn.IsForeignKey || tableColumn.IsPrimaryKey || string.IsNullOrEmpty(tableColumn.ForeignKeyTableName))
				{
					goto IL_27F;
				}
				string text = "J" + i;
				TableSchema.Table schema = DataService.GetSchema(tableColumn.ForeignKeyTableName, this.ProviderName, TableType.Table);
				TableSchema.TableColumn displayTableColumn = Utility.GetDisplayTableColumn(schema);
				bool flag = Utility.GetEffectiveMaxLength(displayTableColumn) < 256;
				string columnName = displayTableColumn.ColumnName;
				string text2 = Utility.QualifyColumnName(text, columnName, this.table.Provider);
				stringBuilder3 = new StringBuilder(text2);
				stringBuilder2.Append(value2);
				stringBuilder2.Append(Utility.QualifyTableName(schema.SchemaName, schema.TableName, schema.Provider));
				stringBuilder2.Append(" ");
				stringBuilder2.Append(text);
				stringBuilder2.Append(" ON ");
				string qualifiedName = tableColumn.QualifiedName;
				stringBuilder2.Append(qualifiedName);
				stringBuilder2.Append(" = ");
				string value3 = Utility.QualifyColumnName(text, schema.PrimaryKey.ColumnName, this.table.Provider);
				stringBuilder2.Append(value3);
				if (flag && this.OrderByCollection.Count > 0)
				{
					using (List<OrderBy>.Enumerator enumerator = this.OrderByCollection.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							OrderBy orderBy = enumerator.Current;
							orderBy.OrderString = orderBy.OrderString.Replace(qualifiedName, text2);
						}
						goto IL_2A8;
					}
					goto IL_27F;
				}
				IL_2A8:
				stringBuilder3.Append(" AS ");
				stringBuilder3.Append(tableColumn.Table.Provider.DelimitDbName(tableColumn.ColumnName));
				if (i + 1 != this.table.Columns.Count)
				{
					stringBuilder3.Append(", ");
				}
				stringBuilder.Append(stringBuilder3);
				i++;
				continue;
				IL_27F:
				stringBuilder3 = new StringBuilder(Utility.QualifyColumnName(this.table.Name, tableColumn.ColumnName, this.table.Provider));
				goto IL_2A8;
			}
			StringBuilder stringBuilder4 = new StringBuilder();
			stringBuilder4.Append(stringBuilder);
			stringBuilder4.Append(value);
			stringBuilder4.Append(stringBuilder2);
			if (this.wheres.Count > 0 || this.betweens.Count > 0 || this.inList != null || this.notInList != null)
			{
				string value4 = DataProvider.BuildWhere(this);
				stringBuilder4.Append(value4);
			}
			if (this.OrderByCollection.Count > 0)
			{
				stringBuilder4.Append(" ORDER BY ");
				for (int j = 0; j < this.orderByCollection.Count; j++)
				{
					string orderString = this.OrderByCollection[j].OrderString;
					if (!string.IsNullOrEmpty(orderString))
					{
						stringBuilder4.Append(orderString);
						if (j + 1 != this.OrderByCollection.Count)
						{
							stringBuilder4.Append(", ");
						}
					}
				}
			}
			QueryCommand queryCommand = new QueryCommand(stringBuilder4.ToString(), this.table.Provider.Name);
			foreach (Where where in this.wheres)
			{
				queryCommand.AddParameter(where.ParameterName, where.ParameterValue, where.DbType);
			}
			foreach (BetweenAnd betweenAnd in this.betweens)
			{
				queryCommand.AddParameter(betweenAnd.StartParameterName, betweenAnd.StartDate, DbType.DateTime);
				queryCommand.AddParameter(betweenAnd.EndParameterName, betweenAnd.EndDate, DbType.DateTime);
			}
			Query.AddInNotInParameters(queryCommand, this.inList, "in");
			Query.AddInNotInParameters(queryCommand, this.notInList, "notIn");
			return DataService.GetDataSet<T>(queryCommand);
		}

		/// <summary>
		/// Add In/NotIn parameters to a QueryCommand
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000769 RID: 1897 RVA: 0x0002460C File Offset: 0x0002280C
		private static void AddInNotInParameters(QueryCommand qryCommand, object[] oList, string prefix)
		{
			if (oList != null && oList.Length > 0)
			{
				int num = 1;
				foreach (object parameterValue in oList)
				{
					qryCommand.AddParameter(prefix + num, parameterValue, DbType.AnsiString);
					num++;
				}
			}
		}

		/// <summary>
		/// Returns a scalar object based on the passed-in command
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600076A RID: 1898 RVA: 0x00024650 File Offset: 0x00022850
		public object ExecuteScalar()
		{
			return DataService.ExecuteScalar(this.GetCommand());
		}

		/// <summary>
		/// Executes a pass-through query on the DB
		/// </summary>
		// Token: 0x0600076B RID: 1899 RVA: 0x0002465D File Offset: 0x0002285D
		public void Execute()
		{
			DataService.ExecuteQuery(this.GetCommand());
		}

		/// <summary>
		/// Gets the command.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600076C RID: 1900 RVA: 0x0002466C File Offset: 0x0002286C
		private QueryCommand GetCommand()
		{
			QueryCommand queryCommand;
			switch (this.QueryType)
			{
			case QueryType.Select:
				queryCommand = this.BuildSelectCommand();
				break;
			case QueryType.Update:
				queryCommand = this.BuildUpdateCommand();
				break;
			case QueryType.Insert:
				queryCommand = null;
				break;
			case QueryType.Delete:
				queryCommand = this.BuildDeleteCommand();
				break;
			default:
				queryCommand = null;
				break;
			}
			if (queryCommand != null)
			{
				queryCommand.ProviderName = this.ProviderName;
			}
			return queryCommand;
		}

		/// <summary>
		/// Adjusts the where query if the affected table contains a logical delete column.
		/// </summary>
		// Token: 0x0600076D RID: 1901 RVA: 0x000246CC File Offset: 0x000228CC
		public void CheckLogicalDelete()
		{
			foreach (Where where in this.wheres)
			{
				if (Utility.IsLogicalDeleteColumn(where.ColumnName))
				{
					return;
				}
			}
			foreach (TableSchema.TableColumn tableColumn in this.Schema.Columns)
			{
				if (Utility.IsLogicalDeleteColumn(tableColumn.ColumnName))
				{
					this.LogicalDeleteColumn = tableColumn.ColumnName;
					break;
				}
			}
		}

		/// <summary>
		/// Gets the betweens.
		/// </summary>
		/// <value>The betweens.</value>
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00024784 File Offset: 0x00022984
		public List<BetweenAnd> Betweens
		{
			get
			{
				return this.betweens;
			}
		}

		/// <summary>
		/// Gets the columns.
		/// </summary>
		/// <value>The columns.</value>
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x0002478C File Offset: 0x0002298C
		public List<TableSchema.TableColumn> Columns
		{
			get
			{
				return this.columns;
			}
		}

		/// <summary>
		/// Gets the in column.
		/// </summary>
		/// <value>The in column.</value>
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00024794 File Offset: 0x00022994
		public string InColumn
		{
			get
			{
				return this.inColumn;
			}
		}

		/// <summary>
		/// Gets the in list.
		/// </summary>
		/// <value>The in list.</value>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0002479C File Offset: 0x0002299C
		public object[] InList
		{
			get
			{
				return this.inList;
			}
		}

		/// <summary>
		/// Gets the wheres.
		/// </summary>
		/// <value>The wheres.</value>
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x000247A4 File Offset: 0x000229A4
		public List<Where> Wheres
		{
			get
			{
				return this.wheres;
			}
		}

		/// <summary>
		/// Connection timeout in seconds. For you Phil...
		/// </summary>
		/// <value>The command timeout.</value>
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x000247AC File Offset: 0x000229AC
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x000247B4 File Offset: 0x000229B4
		public int CommandTimeout
		{
			get
			{
				return this.commandTimeout;
			}
			set
			{
				this.commandTimeout = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this instance is distinct.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance is distinct; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x000247BD File Offset: 0x000229BD
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x000247C5 File Offset: 0x000229C5
		public bool IsDistinct
		{
			get
			{
				return this.isDistinct;
			}
			set
			{
				this.isDistinct = value;
			}
		}

		/// <summary>
		/// Controls the number of records returned when paging.
		/// </summary>
		/// <value>The size of the page.</value>
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x000247CE File Offset: 0x000229CE
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x000247D6 File Offset: 0x000229D6
		public int PageSize
		{
			get
			{
				return this.pageSize;
			}
			set
			{
				this.pageSize = value;
			}
		}

		/// <summary>
		/// Returns a particular page. Index is zero based. -1 (default) returns all results
		/// </summary>
		/// <value>The index of the page.</value>
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x000247DF File Offset: 0x000229DF
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x000247E7 File Offset: 0x000229E7
		public int PageIndex
		{
			get
			{
				return this.pageIndex;
			}
			set
			{
				this.pageIndex = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of the query.
		/// </summary>
		/// <value>The type of the query.</value>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x000247F0 File Offset: 0x000229F0
		// (set) Token: 0x0600077C RID: 1916 RVA: 0x000247F8 File Offset: 0x000229F8
		public QueryType QueryType
		{
			get
			{
				return this.queryType;
			}
			set
			{
				this.queryType = value;
			}
		}

		/// <summary>
		/// Gets or sets the top.
		/// </summary>
		/// <value>The top.</value>
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00024801 File Offset: 0x00022A01
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x00024809 File Offset: 0x00022A09
		public string Top
		{
			get
			{
				return this.top;
			}
			set
			{
				this.top = value;
			}
		}

		/// <summary>
		/// Gets or sets the select list.
		/// </summary>
		/// <value>The select list.</value>
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00024812 File Offset: 0x00022A12
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x0002481A File Offset: 0x00022A1A
		public string SelectList
		{
			get
			{
				return this.selectList;
			}
			set
			{
				this.selectList = value;
			}
		}

		/// <summary>
		/// Gets or sets the order by.
		/// </summary>
		/// <value>The order by.</value>
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x00024823 File Offset: 0x00022A23
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x00024841 File Offset: 0x00022A41
		public OrderBy OrderBy
		{
			get
			{
				if (this.orderByCollection.Count > 0)
				{
					return this.orderByCollection[0];
				}
				return null;
			}
			set
			{
				this.orderByCollection.Clear();
				this.orderByCollection.Add(value);
			}
		}

		/// <summary>
		/// Gets or sets the order by collection.
		/// </summary>
		/// <value>The order by collection.</value>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0002485A File Offset: 0x00022A5A
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x00024862 File Offset: 0x00022A62
		public OrderByCollection OrderByCollection
		{
			get
			{
				return this.orderByCollection;
			}
			set
			{
				this.orderByCollection = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x0002486B File Offset: 0x00022A6B
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x00024873 File Offset: 0x00022A73
		public string ProviderName
		{
			get
			{
				return this._providerName;
			}
			set
			{
				this._providerName = value;
			}
		}

		/// <summary>
		/// Gets or sets the provider.
		/// </summary>
		/// <value>The provider.</value>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x0002487C File Offset: 0x00022A7C
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x00024884 File Offset: 0x00022A84
		public DataProvider Provider
		{
			get
			{
				return this._provider;
			}
			set
			{
				this._provider = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether foreign keys should be aliased when constructing queries.
		/// </summary>
		/// <value><c>true</c> if they should be aliased; otherwise, <c>false</c>.</value>
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0002488D File Offset: 0x00022A8D
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x00024895 File Offset: 0x00022A95
		public bool AliasForeignKeys
		{
			get
			{
				return this._aliasForeignKeys;
			}
			set
			{
				this._aliasForeignKeys = value;
			}
		}

		/// <summary>
		/// Gets or sets the logical delete column.
		/// </summary>
		/// <value>The logical delete column.</value>
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0002489E File Offset: 0x00022A9E
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x000248A6 File Offset: 0x00022AA6
		public string LogicalDeleteColumn
		{
			get
			{
				return this._logicalDeleteColumn;
			}
			set
			{
				this._logicalDeleteColumn = value;
			}
		}

		/// <summary>
		/// Returns a Query object from the passed comma-separated list of column names
		/// </summary>
		/// <param name="list">The comma-separated list of column names.</param>
		/// <returns></returns>
		// Token: 0x0600078D RID: 1933 RVA: 0x000248AF File Offset: 0x00022AAF
		public Query SetSelectList(string list)
		{
			this.selectList = list;
			return this;
		}

		/// <summary>
		/// Sets the top.
		/// </summary>
		/// <param name="tops">The tops.</param>
		/// <returns></returns>
		// Token: 0x0600078E RID: 1934 RVA: 0x000248B9 File Offset: 0x00022AB9
		public Query SetTop(string tops)
		{
			this.top = tops;
			return this;
		}

		/// <summary>
		/// Builds the internal schema structure by querying the database for the given table name as
		/// part of the query process.
		/// WARNING: This method incurs more overhead than Query(TableSchema.Table).
		/// It is HIGHLY recommended that if possible, you pass a Schema to Query() instead.
		/// </summary>
		/// <param name="tableName">The name of the table that the database will be queried for.</param>
		// Token: 0x0600078F RID: 1935 RVA: 0x000248C4 File Offset: 0x00022AC4
		public Query(string tableName)
		{
			this.table = Query.BuildTableSchema(tableName);
			this.Provider = this.table.Provider;
			this.SetLists();
		}

		/// <summary>
		/// Builds the internal schema structure by querying the database for the given table name as
		/// part of the query process.
		/// WARNING: This method incurs more overhead than Query(TableSchema.Table).
		/// It is HIGHLY recommended that if possible, you pass a Schema to Query() instead.
		/// </summary>
		/// <param name="tableName">The name of the table that the database will be queried for.</param>
		/// <param name="providerName">The provider used for this query.</param>
		// Token: 0x06000790 RID: 1936 RVA: 0x00024960 File Offset: 0x00022B60
		public Query(string tableName, string providerName)
		{
			this.table = Query.BuildTableSchema(tableName, providerName);
			this.ProviderName = providerName;
			this.Provider = this.table.Provider;
			this.SetLists();
		}

		/// <summary>
		/// Executes a query by deriving parameters from the passed schema.
		/// This is the fastest and most efficient way to execute a query.
		/// It is HIGHLY recommended that you use this method instead of Query(string tableName)
		/// </summary>
		/// <param name="tbl">The table schema that will be used to derive parameters for the query</param>
		// Token: 0x06000791 RID: 1937 RVA: 0x00024A04 File Offset: 0x00022C04
		public Query(TableSchema.Table tbl)
		{
			if (tbl == null)
			{
				throw new ArgumentNullException("tbl", "The Schema Table you passed in is null. If you've added a constructor to a class, make sure you reference 'GetTableSchema()' on the top line, so that the static schema is loaded.");
			}
			if (tbl.Columns == null)
			{
				throw new ArgumentException("The Schema Table you passed in has no columns");
			}
			this.ProviderName = tbl.Provider.Name;
			this.Provider = tbl.Provider;
			this.table = tbl;
			this.SetLists();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Query" /> class.
		/// </summary>
		/// <param name="primaryTable">The primary table.</param>
		/// <param name="cols">The cols.</param>
		// Token: 0x06000792 RID: 1938 RVA: 0x00024ACC File Offset: 0x00022CCC
		public Query(TableSchema.Table primaryTable, params TableSchema.TableColumn[] cols)
		{
			if (primaryTable == null)
			{
				throw new ArgumentNullException("primaryTable", "The Schema Table you passed in is null. If you've added a constructor to a class, make sure you reference 'GetTableSchema()' on the top line, so that the static schema is loaded.");
			}
			this.ProviderName = primaryTable.Provider.Name;
			this.Provider = primaryTable.Provider;
			this.table = primaryTable;
			this.SetLists();
			this.columns.AddRange(cols);
		}

		/// <summary>
		/// Sets the lists.
		/// </summary>
		// Token: 0x06000793 RID: 1939 RVA: 0x00024B8C File Offset: 0x00022D8C
		private void SetLists()
		{
			this.wheres = new List<Where>();
			this.betweens = new List<BetweenAnd>();
			this.updateSettings = new Hashtable();
		}

		/// <summary>
		/// Gets the count.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000794 RID: 1940 RVA: 0x00024BAF File Offset: 0x00022DAF
		public int GetCount(string columnName)
		{
			return Convert.ToInt32(this.ExecuteAggregate(columnName, "COUNT", this.IsDistinct));
		}

		/// <summary>
		/// Gets the count.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="where">The where.</param>
		/// <returns></returns>
		// Token: 0x06000795 RID: 1941 RVA: 0x00024BC8 File Offset: 0x00022DC8
		public int GetCount(string columnName, Where where)
		{
			return Convert.ToInt32(this.ExecuteAggregate(columnName, where, "COUNT", this.IsDistinct));
		}

		/// <summary>
		/// Gets the sum.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000796 RID: 1942 RVA: 0x00024BE2 File Offset: 0x00022DE2
		public object GetSum(string columnName)
		{
			return this.ExecuteAggregate(columnName, "SUM", this.IsDistinct);
		}

		/// <summary>
		/// Gets the sum.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="where">The where.</param>
		/// <returns></returns>
		// Token: 0x06000797 RID: 1943 RVA: 0x00024BF6 File Offset: 0x00022DF6
		public object GetSum(string columnName, Where where)
		{
			return this.ExecuteAggregate(columnName, where, "SUM", this.IsDistinct);
		}

		/// <summary>
		/// Gets the average.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000798 RID: 1944 RVA: 0x00024C0B File Offset: 0x00022E0B
		public object GetAverage(string columnName)
		{
			return this.ExecuteAggregate(columnName, "AVG", this.IsDistinct);
		}

		/// <summary>
		/// Gets the average.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="where">The where.</param>
		/// <returns></returns>
		// Token: 0x06000799 RID: 1945 RVA: 0x00024C1F File Offset: 0x00022E1F
		public object GetAverage(string columnName, Where where)
		{
			return this.ExecuteAggregate(columnName, where, "AVG", this.IsDistinct);
		}

		/// <summary>
		/// Gets the max.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x0600079A RID: 1946 RVA: 0x00024C34 File Offset: 0x00022E34
		public object GetMax(string columnName)
		{
			return this.ExecuteAggregate(columnName, "MAX", false);
		}

		/// <summary>
		/// Gets the max.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="where">The where.</param>
		/// <returns></returns>
		// Token: 0x0600079B RID: 1947 RVA: 0x00024C43 File Offset: 0x00022E43
		public object GetMax(string columnName, Where where)
		{
			return this.ExecuteAggregate(columnName, where, "MAX", false);
		}

		/// <summary>
		/// Gets the min.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x0600079C RID: 1948 RVA: 0x00024C53 File Offset: 0x00022E53
		public object GetMin(string columnName)
		{
			return this.ExecuteAggregate(columnName, "MIN", false);
		}

		/// <summary>
		/// Gets the min.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="where">The where.</param>
		/// <returns></returns>
		// Token: 0x0600079D RID: 1949 RVA: 0x00024C62 File Offset: 0x00022E62
		public object GetMin(string columnName, Where where)
		{
			return this.ExecuteAggregate(columnName, where, "MIN", false);
		}

		/// <summary>
		/// Executes the aggregate.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="aggregateFunction">The aggregate function.</param>
		/// <param name="isDistinctQuery">if set to <c>true</c> [is distinct query].</param>
		/// <returns></returns>
		// Token: 0x0600079E RID: 1950 RVA: 0x00024C74 File Offset: 0x00022E74
		private object ExecuteAggregate(string columnName, string aggregateFunction, bool isDistinctQuery)
		{
			StringBuilder stringBuilder = new StringBuilder("SELECT ");
			stringBuilder.Append(Utility.MakeFunction(aggregateFunction, columnName, isDistinctQuery, this.Provider));
			stringBuilder.Append(" FROM ");
			stringBuilder.Append(this.Provider.DelimitDbName(this.Schema.Name));
			stringBuilder.Append(DataProvider.BuildWhere(this));
			QueryCommand cmd = new QueryCommand(stringBuilder.ToString(), this.ProviderName);
			DataProvider.AddWhereParameters(cmd, this);
			return DataService.ExecuteScalar(cmd);
		}

		/// <summary>
		/// Executes the aggregate.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="where">The where.</param>
		/// <param name="aggregateFunction">The aggregate function.</param>
		/// <param name="isDistinctQuery">if set to <c>true</c> [is distinct query].</param>
		/// <returns></returns>
		// Token: 0x0600079F RID: 1951 RVA: 0x00024CF8 File Offset: 0x00022EF8
		private object ExecuteAggregate(string columnName, Where where, string aggregateFunction, bool isDistinctQuery)
		{
			StringBuilder stringBuilder = new StringBuilder("SELECT ");
			stringBuilder.Append(Utility.MakeFunction(aggregateFunction, columnName, isDistinctQuery, this.Provider));
			stringBuilder.Append(" FROM ");
			stringBuilder.Append(this.Provider.DelimitDbName(this.Schema.Name));
			if (where != null)
			{
				stringBuilder.Append(" WHERE ");
				stringBuilder.Append(this.Provider.DelimitDbName(where.ColumnName));
				stringBuilder.Append(Where.GetComparisonOperator(where.Comparison));
				stringBuilder.Append(Utility.PrefixParameter("p1", this.Provider));
			}
			QueryCommand queryCommand = new QueryCommand(stringBuilder.ToString(), this.ProviderName);
			if (where != null)
			{
				queryCommand.AddParameter("p1", where.ParameterValue, where.DbType);
			}
			return DataService.ExecuteScalar(queryCommand);
		}

		// Token: 0x04000347 RID: 839
		private Hashtable updateSettings;

		// Token: 0x04000348 RID: 840
		private bool _aliasForeignKeys;

		// Token: 0x04000349 RID: 841
		private string _logicalDeleteColumn;

		// Token: 0x0400034A RID: 842
		private DataProvider _provider;

		// Token: 0x0400034B RID: 843
		private string _providerName = string.Empty;

		/// <summary>
		///
		/// </summary>
		// Token: 0x0400034C RID: 844
		internal List<BetweenAnd> betweens;

		/// <summary>
		///
		/// </summary>
		// Token: 0x0400034D RID: 845
		internal List<TableSchema.TableColumn> columns = new List<TableSchema.TableColumn>();

		// Token: 0x0400034E RID: 846
		private int commandTimeout = 60;

		/// <summary>
		///
		/// </summary>
		// Token: 0x0400034F RID: 847
		internal string inColumn = string.Empty;

		/// <summary>
		///
		/// </summary>
		// Token: 0x04000350 RID: 848
		internal object[] inList;

		// Token: 0x04000351 RID: 849
		private bool isDistinct;

		/// <summary>
		///
		/// </summary>
		// Token: 0x04000352 RID: 850
		internal string notInColumn = string.Empty;

		/// <summary>
		///
		/// </summary>
		// Token: 0x04000353 RID: 851
		internal object[] notInList;

		// Token: 0x04000354 RID: 852
		private OrderByCollection orderByCollection = new OrderByCollection();

		// Token: 0x04000355 RID: 853
		private int pageIndex = -1;

		// Token: 0x04000356 RID: 854
		private int pageSize = 20;

		// Token: 0x04000357 RID: 855
		private QueryType queryType;

		// Token: 0x04000358 RID: 856
		private string selectList = " * ";

		// Token: 0x04000359 RID: 857
		private TableSchema.Table table;

		// Token: 0x0400035A RID: 858
		private string top = "100 PERCENT";

		/// <summary>
		///
		/// </summary>
		// Token: 0x0400035B RID: 859
		internal List<Where> wheres;
	}
}
