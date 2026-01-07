using System;
using System.Collections.Generic;
using System.Data;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000069 RID: 105
	public class Update : SqlQuery
	{
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001ACF6 File Offset: 0x00018EF6
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0001ACFE File Offset: 0x00018EFE
		public List<Setting> SetStatements
		{
			get
			{
				return this._setStatements;
			}
			internal set
			{
				this._setStatements = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Update" /> class.
		/// </summary>
		/// <param name="tbl">The TBL.</param>
		// Token: 0x06000585 RID: 1413 RVA: 0x0001AD07 File Offset: 0x00018F07
		public Update(TableSchema.Table tbl)
		{
			this.Init(tbl);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Update" /> class.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		// Token: 0x06000586 RID: 1414 RVA: 0x0001AD24 File Offset: 0x00018F24
		public Update(string tableName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, "");
			this.Init(schema);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Update" /> class.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x06000587 RID: 1415 RVA: 0x0001AD58 File Offset: 0x00018F58
		public Update(string tableName, string providerName)
		{
			TableSchema.Table schema = DataService.GetSchema(tableName, providerName);
			this.Init(schema);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001AD85 File Offset: 0x00018F85
		private void Init(TableSchema.Table tbl)
		{
			if (tbl == null)
			{
				throw new SqlQueryException("Can't find the table schema - please specify the provider if there is more than one, or check the spelling");
			}
			base.Provider = tbl.Provider;
			base.FromTables.Add(tbl);
			this.QueryCommandType = SqlQuery.QueryType.Update;
		}

		/// <summary>
		/// Sets the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000589 RID: 1417 RVA: 0x0001ADB4 File Offset: 0x00018FB4
		public Setting Set(string columnName)
		{
			TableSchema.TableColumn column = base.FromTables[0].GetColumn(columnName);
			if (column != null)
			{
				return this.CreateSetting(column.ColumnName, column.DataType, false);
			}
			return this.CreateSetting(columnName, DbType.AnsiString, false);
		}

		/// <summary>
		/// Sets the specified col.
		/// </summary>
		/// <param name="col">The col.</param>
		/// <returns></returns>
		// Token: 0x0600058A RID: 1418 RVA: 0x0001ADF4 File Offset: 0x00018FF4
		public Setting Set(TableSchema.TableColumn col)
		{
			return this.CreateSetting(col.ColumnName, col.DataType, false);
		}

		/// <summary>
		/// Sets the expression.
		/// </summary>
		/// <param name="column">The column.</param>
		/// <returns></returns>
		// Token: 0x0600058B RID: 1419 RVA: 0x0001AE09 File Offset: 0x00019009
		public Setting SetExpression(string column)
		{
			return this.CreateSetting(column, DbType.AnsiString, true);
		}

		/// <summary>
		/// Sets the expression.
		/// </summary>
		/// <param name="col">The col.</param>
		/// <returns></returns>
		// Token: 0x0600058C RID: 1420 RVA: 0x0001AE14 File Offset: 0x00019014
		public Setting SetExpression(TableSchema.TableColumn col)
		{
			return this.CreateSetting(col.ColumnName, col.DataType, true);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001AE2C File Offset: 0x0001902C
		private Setting CreateSetting(string columnName, DbType dbType, bool isExpression)
		{
			return new Setting
			{
				query = this,
				ColumnName = columnName,
				ParameterName = Utility.PrefixParameter("up_" + Utility.StripNonAlphaNumeric(columnName), base.Provider),
				IsExpression = isExpression,
				DataType = dbType
			};
		}

		/// <summary>
		/// Executes this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600058E RID: 1422 RVA: 0x0001AE80 File Offset: 0x00019080
		public override int Execute()
		{
			ISqlGenerator generator = base.GetGenerator();
			string sql = generator.BuildUpdateStatement();
			QueryCommand queryCommand;
			if (base.Provider != null)
			{
				queryCommand = new QueryCommand(sql, base.Provider.Name);
			}
			else
			{
				queryCommand = new QueryCommand(sql);
			}
			foreach (Setting setting in this.SetStatements)
			{
				queryCommand.Parameters.Add(setting.ParameterName, setting.Value, setting.DataType);
			}
			base.SetConstraintParams(queryCommand);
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

		// Token: 0x040002D9 RID: 729
		private List<Setting> _setStatements = new List<Setting>();
	}
}
