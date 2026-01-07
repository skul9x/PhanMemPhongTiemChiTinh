using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using SubSonic.Sugar;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000071 RID: 113
	public class Insert
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Insert" /> class.
		/// </summary>
		// Token: 0x06000651 RID: 1617 RVA: 0x0001E151 File Offset: 0x0001C351
		public Insert()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Insert" /> class.
		/// WARNING: This overload should only be used with applications that use a single provider!
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		// Token: 0x06000652 RID: 1618 RVA: 0x0001E170 File Offset: 0x0001C370
		public Insert(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, string.Empty);
			this.Init(schema);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Insert" /> class.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x06000653 RID: 1619 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
		public Insert(string tableName, string providerName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, providerName);
			this.Init(schema);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Insert" /> class.
		/// </summary>
		/// <param name="table">The table.</param>
		// Token: 0x06000654 RID: 1620 RVA: 0x0001E1E9 File Offset: 0x0001C3E9
		public Insert(TableSchema.Table table)
		{
			this.Init(table);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Insert" /> class.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <param name="initializeAllColumns">if set to <c>true</c> [initialize all columns].</param>
		// Token: 0x06000655 RID: 1621 RVA: 0x0001E20F File Offset: 0x0001C40F
		public Insert(TableSchema.Table table, bool initializeAllColumns)
		{
			if (initializeAllColumns)
			{
				this.Init(table);
				return;
			}
			this.Table = table;
			this.provider = table.Provider;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0001E24C File Offset: 0x0001C44C
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x0001E254 File Offset: 0x0001C454
		public SqlQuery SelectValues
		{
			get
			{
				return this._selectValues;
			}
			internal set
			{
				this._selectValues = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001E25D File Offset: 0x0001C45D
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x0001E265 File Offset: 0x0001C465
		public TableSchema.Table Table
		{
			get
			{
				return this._table;
			}
			internal set
			{
				this._table = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0001E26E File Offset: 0x0001C46E
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x0001E276 File Offset: 0x0001C476
		public List<InsertSetting> Inserts
		{
			get
			{
				return this._inserts;
			}
			internal set
			{
				this._inserts = value;
			}
		}

		/// <summary>
		/// Gets or sets the provider.
		/// </summary>
		/// <value>The provider.</value>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0001E27F File Offset: 0x0001C47F
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x0001E287 File Offset: 0x0001C487
		public DataProvider Provider
		{
			get
			{
				return this.provider;
			}
			set
			{
				this.provider = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0001E290 File Offset: 0x0001C490
		public string SelectColumns
		{
			get
			{
				return Strings.ToDelimitedList(this.SelectColumnList);
			}
		}

		/// <summary>
		/// Adds the specified columns into a new Insert object.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="columns">The columns.</param>
		/// <returns></returns>
		// Token: 0x0600065F RID: 1631 RVA: 0x0001E2A0 File Offset: 0x0001C4A0
		public Insert Into<T>(params string[] columns) where T : ActiveRecord<T>, new()
		{
			this.SelectColumnList.Clear();
			this.SelectColumnList.AddRange(columns);
			T t = Activator.CreateInstance<T>();
			return this.Init(t.GetSchema());
		}

		/// <summary>
		/// Adds the specified columns into a new Insert object.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <param name="columns">The columns.</param>
		/// <returns></returns>
		// Token: 0x06000660 RID: 1632 RVA: 0x0001E2DD File Offset: 0x0001C4DD
		public Insert Into(TableSchema.Table table, params string[] columns)
		{
			this.SelectColumnList.Clear();
			this.SelectColumnList.AddRange(columns);
			return this.Init(table);
		}

		/// <summary>
		/// Returns a new Insert object using the specified table.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <returns></returns>
		// Token: 0x06000661 RID: 1633 RVA: 0x0001E2FD File Offset: 0x0001C4FD
		public Insert Into(TableSchema.Table table)
		{
			return this.Init(table);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001E308 File Offset: 0x0001C508
		private Insert Init(TableSchema.Table table)
		{
			if (table == null)
			{
				throw new SqlQueryException("Can't find the table schema - please specify the provider if there is more than one, or check the spelling");
			}
			if (this.SelectColumnList.Count == 0)
			{
				string delimitedColumnList = table.GetDelimitedColumnList(",", false, true);
				this.SelectColumnList.AddRange(delimitedColumnList.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries));
			}
			else
			{
				bool flag = true;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string value in this.SelectColumnList)
				{
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(value);
					flag = false;
				}
			}
			if (this.Table == null)
			{
				this.Table = table;
			}
			this.provider = table.Provider;
			return this;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001E3E0 File Offset: 0x0001C5E0
		private Insert AddValues(bool isExpression, params object[] values)
		{
			if (values.Length != this.SelectColumnList.Count)
			{
				throw new SqlQueryException("The Select list and value list don't match - they need to match exactly if you're creating an INSERT VALUES query");
			}
			int num = 0;
			foreach (string columnName in this.SelectColumnList)
			{
				this.AddInsertSetting(columnName, values[num], DbType.AnsiString, isExpression);
				num++;
			}
			return this;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001E45C File Offset: 0x0001C65C
		private void AddInsertSetting(string columnName, object columnValue, DbType dbType, bool isExpression)
		{
			InsertSetting insertSetting = new InsertSetting();
			insertSetting.ColumnName = columnName;
			insertSetting.ParameterName = Utility.PrefixParameter("ins_" + columnName, this.provider);
			insertSetting.Value = columnValue;
			insertSetting.IsExpression = isExpression;
			insertSetting.DataType = dbType;
			this.Inserts.Add(insertSetting);
		}

		/// <summary>
		/// Values the specified column.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <param name="columnValue">The column value.</param>
		/// <returns></returns>
		// Token: 0x06000665 RID: 1637 RVA: 0x0001E4B4 File Offset: 0x0001C6B4
		public Insert Value(TableSchema.TableColumn column, object columnValue)
		{
			this.AddInsertSetting(column.ColumnName, columnValue, column.DataType, false);
			this.SelectColumnList.Add(column.ColumnName);
			return this;
		}

		/// <summary>
		/// Valueses the specified values.
		/// </summary>
		/// <param name="values">The values.</param>
		/// <returns></returns>
		// Token: 0x06000666 RID: 1638 RVA: 0x0001E4DC File Offset: 0x0001C6DC
		public Insert Values(params object[] values)
		{
			return this.AddValues(false, values);
		}

		/// <summary>
		/// Values the expression.
		/// </summary>
		/// <param name="values">The values.</param>
		/// <returns></returns>
		// Token: 0x06000667 RID: 1639 RVA: 0x0001E4E6 File Offset: 0x0001C6E6
		public Insert ValueExpression(params object[] values)
		{
			return this.AddValues(true, values);
		}

		/// <summary>
		/// Selects the specified select results.
		/// </summary>
		/// <param name="selectResults">The select results.</param>
		/// <returns></returns>
		// Token: 0x06000668 RID: 1640 RVA: 0x0001E4F0 File Offset: 0x0001C6F0
		public Insert Select(SqlQuery selectResults)
		{
			if (selectResults.SelectColumnList.Length == 0)
			{
				bool autoIncrement = selectResults.FromTables[0].PrimaryKey.AutoIncrement;
				string delimitedColumnList = selectResults.FromTables[0].GetDelimitedColumnList(",", false, autoIncrement);
				selectResults.SelectColumnList = delimitedColumnList.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
			}
			this.SelectValues = selectResults;
			return this;
		}

		/// <summary>
		/// Builds the SQL statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000669 RID: 1641 RVA: 0x0001E55C File Offset: 0x0001C75C
		public string BuildSqlStatement()
		{
			SqlQuery sqlQuery = new SqlQuery();
			ISqlGenerator generator = sqlQuery.GetGenerator();
			generator.SetInsertQuery(this);
			return generator.BuildInsertStatement();
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x0600066A RID: 1642 RVA: 0x0001E585 File Offset: 0x0001C785
		public override string ToString()
		{
			return this.BuildSqlStatement();
		}

		/// <summary>
		/// Executes this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600066B RID: 1643 RVA: 0x0001E590 File Offset: 0x0001C790
		public int Execute()
		{
			string sql = this.BuildSqlStatement();
			QueryCommand queryCommand;
			if (this.provider != null)
			{
				queryCommand = new QueryCommand(sql, this.provider.Name);
			}
			else
			{
				queryCommand = new QueryCommand(sql, DataService.Provider.Name);
			}
			foreach (InsertSetting insertSetting in this.Inserts)
			{
				queryCommand.Parameters.Add(insertSetting.ParameterName, insertSetting.Value, insertSetting.DataType);
			}
			if (this.Inserts.Count == 0 && this.SelectValues != null)
			{
				SqlQuery.SetConstraintParams(this.SelectValues, queryCommand);
			}
			int result;
			try
			{
				result = DataService.ExecuteQuery(queryCommand);
			}
			catch (Exception ex)
			{
				SqlQueryException ex2 = new SqlQueryException(ex.Message);
				throw ex2;
			}
			return result;
		}

		// Token: 0x040002F4 RID: 756
		private List<InsertSetting> _inserts = new List<InsertSetting>();

		// Token: 0x040002F5 RID: 757
		private SqlQuery _selectValues;

		// Token: 0x040002F6 RID: 758
		private TableSchema.Table _table;

		// Token: 0x040002F7 RID: 759
		private DataProvider provider;

		// Token: 0x040002F8 RID: 760
		internal List<string> SelectColumnList = new List<string>();
	}
}
