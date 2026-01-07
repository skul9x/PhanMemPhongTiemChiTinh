using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the SqlDataProvider class
	/// </summary>
	// Token: 0x0200005D RID: 93
	public class SqlDataProvider : DataProvider
	{
		/// <summary>
		/// Gets the type of the named provider.
		/// </summary>
		/// <value>The type of the named provider.</value>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00015BAA File Offset: 0x00013DAA
		public override string NamedProviderType
		{
			get
			{
				return "SqlDataProvider";
			}
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060004D1 RID: 1233 RVA: 0x00015BB1 File Offset: 0x00013DB1
		public override DbConnection CreateConnection()
		{
			return this.CreateConnection(base.DefaultConnectionString);
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <param name="newConnectionString">The new connection string.</param>
		/// <returns></returns>
		// Token: 0x060004D2 RID: 1234 RVA: 0x00015BC0 File Offset: 0x00013DC0
		public override DbConnection CreateConnection(string newConnectionString)
		{
			SqlConnection sqlConnection = new SqlConnection(newConnectionString);
			sqlConnection.Open();
			return sqlConnection;
		}

		/// <summary>
		/// Adds the params.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <param name="qry">The qry.</param>
		// Token: 0x060004D3 RID: 1235 RVA: 0x00015BDC File Offset: 0x00013DDC
		private static void AddParams(SqlCommand cmd, QueryCommand qry)
		{
			if (qry.Parameters != null)
			{
				foreach (QueryParameter queryParameter in qry.Parameters)
				{
					SqlParameter sqlParameter = new SqlParameter(queryParameter.ParameterName, Utility.GetSqlDBType(queryParameter.DataType));
					sqlParameter.Direction = queryParameter.Mode;
					if (sqlParameter.Direction == ParameterDirection.Output || sqlParameter.Direction == ParameterDirection.InputOutput)
					{
						sqlParameter.Size = queryParameter.Size;
					}
					if (queryParameter.Scale != null)
					{
						sqlParameter.Scale = Convert.ToByte(queryParameter.Scale);
					}
					if (queryParameter.Precision != null)
					{
						sqlParameter.Precision = Convert.ToByte(queryParameter.Precision);
					}
					if (queryParameter.ParameterValue == null)
					{
						sqlParameter.Value = DBNull.Value;
					}
					else if (queryParameter.DataType == DbType.Guid)
					{
						string text = queryParameter.ParameterValue.ToString();
						if (!string.IsNullOrEmpty(text))
						{
							if (!Utility.IsMatch(text, "DEFAULT"))
							{
								sqlParameter.Value = new Guid(queryParameter.ParameterValue.ToString());
							}
						}
						else
						{
							sqlParameter.Value = DBNull.Value;
						}
					}
					else
					{
						sqlParameter.Value = queryParameter.ParameterValue;
					}
					cmd.Parameters.Add(sqlParameter);
				}
			}
		}

		/// <summary>
		/// Checkouts the output params.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <param name="qry">The qry.</param>
		// Token: 0x060004D4 RID: 1236 RVA: 0x00015D58 File Offset: 0x00013F58
		private static void CheckoutOutputParams(SqlCommand cmd, QueryCommand qry)
		{
			if (qry.CommandType == CommandType.StoredProcedure && qry.HasOutputParams())
			{
				foreach (QueryParameter queryParameter in qry.Parameters)
				{
					if (queryParameter.Mode == ParameterDirection.InputOutput || queryParameter.Mode == ParameterDirection.Output || queryParameter.Mode == ParameterDirection.ReturnValue)
					{
						object value = cmd.Parameters[queryParameter.ParameterName].Value;
						queryParameter.ParameterValue = value;
						qry.OutputValues.Add(value);
					}
				}
			}
		}

		/// <summary>
		/// Force-reloads a provider's schema
		/// </summary>
		// Token: 0x060004D5 RID: 1237 RVA: 0x00015DFC File Offset: 0x00013FFC
		public override void ReloadSchema()
		{
			SqlDataProvider.dsColumns.Tables.Clear();
			SqlDataProvider.dsExtendedProperties.Tables.Clear();
			SqlDataProvider.dsFK.Tables.Clear();
			SqlDataProvider.dsIndex.Tables.Clear();
			SqlDataProvider.dsManyToManyCheck.Tables.Clear();
			SqlDataProvider.dsManyToManyMap.Tables.Clear();
			SqlDataProvider.dsPK.Tables.Clear();
			if (this.dtParamSql != null)
			{
				this.dtParamSql.Clear();
			}
		}

		/// <summary>
		/// Sets the parameter.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="parameter">The parameter.</param>
		// Token: 0x060004D6 RID: 1238 RVA: 0x00015E88 File Offset: 0x00014088
		public override void SetParameter(IDataReader dataReader, StoredProcedure.Parameter parameter)
		{
			parameter.DBType = this.GetDbType(dataReader["DataType"].ToString());
			string a = dataReader["mode"].ToString();
			if (a == "INOUT")
			{
				parameter.Mode = ParameterDirection.InputOutput;
			}
			parameter.Name = dataReader["Name"].ToString();
			object obj = dataReader["NumericPrecision"];
			if (obj != null && obj != DBNull.Value)
			{
				parameter.Precision = new int?(Convert.ToInt32(obj));
			}
			object obj2 = dataReader["NumericScale"];
			if (obj2 != null && obj2 != DBNull.Value)
			{
				parameter.Scale = new int?(Convert.ToInt32(obj2));
			}
		}

		/// <summary>
		/// Gets the parameter prefix.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060004D7 RID: 1239 RVA: 0x00015F3C File Offset: 0x0001413C
		public override string GetParameterPrefix()
		{
			return "@";
		}

		/// <summary>
		/// Delimits the name of the db.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060004D8 RID: 1240 RVA: 0x00015F43 File Offset: 0x00014143
		public override string DelimitDbName(string columnName)
		{
			if (!string.IsNullOrEmpty(columnName) && !columnName.StartsWith("[") && !columnName.EndsWith("]"))
			{
				return "[" + columnName + "]";
			}
			return string.Empty;
		}

		/// <summary>
		/// Gets the reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004D9 RID: 1241 RVA: 0x00015F80 File Offset: 0x00014180
		public override IDataReader GetReader(QueryCommand qry)
		{
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			SqlCommand sqlCommand = new SqlCommand(qry.CommandSql);
			sqlCommand.CommandType = qry.CommandType;
			sqlCommand.CommandTimeout = qry.CommandTimeout;
			SqlDataProvider.AddParams(sqlCommand, qry);
			sqlCommand.Connection = (SqlConnection)automaticConnectionScope.Connection;
			IDataReader result;
			try
			{
				result = (automaticConnectionScope.IsUsingSharedConnection ? sqlCommand.ExecuteReader() : sqlCommand.ExecuteReader(CommandBehavior.CloseConnection));
			}
			catch (SqlException)
			{
				automaticConnectionScope.Dispose();
				throw;
			}
			SqlDataProvider.CheckoutOutputParams(sqlCommand, qry);
			return result;
		}

		/// <summary>
		/// Gets the single record reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004DA RID: 1242 RVA: 0x0001600C File Offset: 0x0001420C
		public override IDataReader GetSingleRecordReader(QueryCommand qry)
		{
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			SqlCommand sqlCommand = new SqlCommand(qry.CommandSql);
			sqlCommand.CommandType = qry.CommandType;
			sqlCommand.CommandTimeout = qry.CommandTimeout;
			SqlDataProvider.AddParams(sqlCommand, qry);
			sqlCommand.Connection = (SqlConnection)automaticConnectionScope.Connection;
			if (!automaticConnectionScope.IsUsingSharedConnection)
			{
				return sqlCommand.ExecuteReader(CommandBehavior.SingleRow | CommandBehavior.CloseConnection);
			}
			return sqlCommand.ExecuteReader();
		}

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004DB RID: 1243 RVA: 0x00016074 File Offset: 0x00014274
		public override T GetDataSet<T>(QueryCommand qry)
		{
			T t = Activator.CreateInstance<T>();
			if (qry.CommandType == CommandType.Text)
			{
				qry.CommandSql = "/* GetDataSet() */ " + qry.CommandSql;
			}
			SqlCommand sqlCommand = new SqlCommand(qry.CommandSql);
			sqlCommand.CommandType = qry.CommandType;
			sqlCommand.CommandTimeout = qry.CommandTimeout;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			DataProvider.AddTableMappings(sqlDataAdapter, t);
			T result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				sqlCommand.Connection = (SqlConnection)automaticConnectionScope.Connection;
				SqlDataProvider.AddParams(sqlCommand, qry);
				sqlDataAdapter.Fill(t);
				SqlDataProvider.CheckoutOutputParams(sqlCommand, qry);
				result = t;
			}
			return result;
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004DC RID: 1244 RVA: 0x00016134 File Offset: 0x00014334
		public override object ExecuteScalar(QueryCommand qry)
		{
			object result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				SqlCommand sqlCommand = new SqlCommand(qry.CommandSql);
				sqlCommand.CommandType = qry.CommandType;
				sqlCommand.CommandTimeout = qry.CommandTimeout;
				SqlDataProvider.AddParams(sqlCommand, qry);
				sqlCommand.Connection = (SqlConnection)automaticConnectionScope.Connection;
				object obj = sqlCommand.ExecuteScalar();
				SqlDataProvider.CheckoutOutputParams(sqlCommand, qry);
				result = obj;
			}
			return result;
		}

		/// <summary>
		/// Executes the query.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004DD RID: 1245 RVA: 0x000161B4 File Offset: 0x000143B4
		public override int ExecuteQuery(QueryCommand qry)
		{
			int result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				SqlCommand sqlCommand = new SqlCommand(qry.CommandSql);
				sqlCommand.CommandType = qry.CommandType;
				sqlCommand.CommandTimeout = qry.CommandTimeout;
				SqlDataProvider.AddParams(sqlCommand, qry);
				sqlCommand.Connection = (SqlConnection)automaticConnectionScope.Connection;
				int num = sqlCommand.ExecuteNonQuery();
				SqlDataProvider.CheckoutOutputParams(sqlCommand, qry);
				result = num;
			}
			return result;
		}

		/// <summary>
		/// Loads the extended property data set.
		/// </summary>
		// Token: 0x060004DE RID: 1246 RVA: 0x00016234 File Offset: 0x00014434
		private void LoadExtendedPropertyDataSet()
		{
			if (SqlDataProvider.dsExtendedProperties.Tables[this.Name] == null)
			{
				lock (SqlDataProvider._lockExtendedProperties)
				{
					if (SqlDataProvider.dsExtendedProperties.Tables[this.Name] == null)
					{
						QueryCommand cmd = new QueryCommand("SELECT \r\n    t.name AS [TABLE_NAME], \r\n    c.name AS [COLUMN_NAME], \r\n    ep.name AS [EXTENDED_NAME],\r\n    value AS [EXTENDED_VALUE]\r\nFROM sys.extended_properties AS ep\r\nINNER JOIN sys.tables AS t ON ep.major_id = t.object_id \r\nLEFT JOIN sys.columns AS c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id\r\nWHERE class = 1 OR class = 3", this.Name);
						DataTable dataTable = new DataTable(this.Name);
						dataTable.Load(this.GetReader(cmd));
						SqlDataProvider.dsExtendedProperties.Tables.Add(dataTable);
					}
				}
			}
		}

		/// <summary>
		/// Sets the extended table properties.
		/// </summary>
		/// <param name="tblSchema">The TBL schema.</param>
		// Token: 0x060004DF RID: 1247 RVA: 0x000162D0 File Offset: 0x000144D0
		private void SetExtendedTableProperties(TableSchema.AbstractTableSchema tblSchema)
		{
			if (base.UseExtendedProperties)
			{
				DataRow[] array = null;
				if (Utility.IsSql2005(this))
				{
					this.LoadExtendedPropertyDataSet();
					array = SqlDataProvider.dsExtendedProperties.Tables[this.Name].Select(string.Format("TABLE_NAME ='{0}' AND COLUMN_NAME IS NULL", tblSchema.TableName));
				}
				else if (Utility.IsSql2000(this))
				{
					string sql = string.Format("SELECT \r\n    objname AS TABLE_NAME,\r\n    [name] AS EXTENDED_NAME,\r\n    [value] AS EXTENDED_VALUE\r\nFROM ::fn_listextendedproperty (NULL, 'user', '{0}', 'TABLE', default, NULL, NULL);", tblSchema.SchemaName);
					QueryCommand cmd = new QueryCommand(sql, this.Name);
					DataTable dataTable = new DataTable(this.Name);
					dataTable.Load(this.GetReader(cmd));
					array = dataTable.Select(string.Format("TABLE_NAME ='{0}'", tblSchema.TableName));
				}
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						tblSchema.ExtendedProperties.Add(new TableSchema.ExtendedProperty(array[i]["EXTENDED_NAME"].ToString(), array[i]["EXTENDED_VALUE"].ToString()));
					}
					tblSchema.ApplyExtendedProperties();
				}
			}
		}

		/// <summary>
		/// Sets the extended column properties.
		/// </summary>
		/// <param name="tableSchema">The table schema.</param>
		/// <param name="tableColumn">The table column.</param>
		// Token: 0x060004E0 RID: 1248 RVA: 0x000163CC File Offset: 0x000145CC
		private void SetExtendedColumnProperties(TableSchema.AbstractTableSchema tableSchema, TableSchema.TableColumn tableColumn)
		{
			if (base.UseExtendedProperties)
			{
				DataRow[] array = null;
				if (Utility.IsSql2005(this))
				{
					this.LoadExtendedPropertyDataSet();
					array = SqlDataProvider.dsExtendedProperties.Tables[this.Name].Select(string.Format("TABLE_NAME ='{0}' AND COLUMN_NAME = '{1}'", tableSchema.TableName, tableColumn.ColumnName));
				}
				else if (Utility.IsSql2000(this))
				{
					string sql = string.Format("SELECT \r\n    objname AS COLUMN_NAME,\r\n    [name] AS EXTENDED_NAME,\r\n    [value] AS EXTENDED_VALUE\r\nFROM ::fn_listextendedproperty (NULL, 'user', '{0}', 'TABLE', '{1}', 'COLUMN', DEFAULT);", tableSchema.SchemaName, tableSchema.TableName);
					QueryCommand cmd = new QueryCommand(sql, this.Name);
					DataTable dataTable = new DataTable(this.Name);
					dataTable.Load(this.GetReader(cmd));
					array = dataTable.Select(string.Format("COLUMN_NAME ='{0}'", tableColumn.ColumnName));
				}
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						string text = array[i]["EXTENDED_NAME"].ToString();
						if (!tableColumn.ExtendedProperties.Contains(text))
						{
							tableColumn.ExtendedProperties.Add(new TableSchema.ExtendedProperty(text, array[i]["EXTENDED_VALUE"].ToString()));
						}
						tableColumn.ApplyExtendedProperties();
					}
				}
			}
		}

		/// <summary>
		/// Gets the table schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="tableType">Type of the table.</param>
		/// <returns></returns>
		// Token: 0x060004E1 RID: 1249 RVA: 0x000164E8 File Offset: 0x000146E8
		public override TableSchema.Table GetTableSchema(string tableName, TableType tableType)
		{
			TableSchema.TableColumnCollection tableColumnCollection = new TableSchema.TableColumnCollection();
			if (SqlDataProvider.dsColumns.Tables[this.Name] == null)
			{
				lock (SqlDataProvider._lockColumns)
				{
					if (SqlDataProvider.dsColumns.Tables[this.Name] == null)
					{
						QueryCommand cmd = new QueryCommand("SELECT \r\n    TABLE_CATALOG AS [Database],\r\n    TABLE_SCHEMA AS Owner, \r\n    TABLE_NAME AS TableName, \r\n    COLUMN_NAME AS ColumnName, \r\n    ORDINAL_POSITION AS OrdinalPosition, \r\n    COLUMN_DEFAULT AS DefaultSetting, \r\n    IS_NULLABLE AS IsNullable, DATA_TYPE AS DataType, \r\n    CHARACTER_MAXIMUM_LENGTH AS MaxLength, \r\n    DATETIME_PRECISION AS DatePrecision,\r\n    COLUMNPROPERTY(object_id('[' + TABLE_SCHEMA + '].[' + TABLE_NAME + ']'), COLUMN_NAME, 'IsIdentity') AS IsIdentity,\r\n    COLUMNPROPERTY(object_id('[' + TABLE_SCHEMA + '].[' + TABLE_NAME + ']'), COLUMN_NAME, 'IsComputed') as IsComputed\r\nFROM  INFORMATION_SCHEMA.COLUMNS\r\nORDER BY OrdinalPosition ASC", this.Name);
						DataTable dataTable = new DataTable(this.Name);
						dataTable.Load(this.GetReader(cmd));
						SqlDataProvider.dsColumns.Tables.Add(dataTable);
					}
				}
			}
			DataRow[] array = SqlDataProvider.dsColumns.Tables[this.Name].Select(string.Format("TableName ='{0}'", tableName), "OrdinalPosition ASC");
			if (array.Length == 0)
			{
				return null;
			}
			TableSchema.Table table = new TableSchema.Table(tableName, tableType, this);
			this.SetExtendedTableProperties(table);
			table.ForeignKeys = new TableSchema.ForeignKeyTableCollection();
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i]["DataType"].ToString().ToLower();
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = array[i]["ColumnName"].ToString();
				tableColumn.DataType = this.GetDbType(text);
				if (array[i]["DefaultSetting"] != DBNull.Value)
				{
					string text2 = array[i]["DefaultSetting"].ToString().Trim();
					tableColumn.DefaultSetting = ((text2.ToLower().IndexOf("newsequentialid()") > -1) ? "DEFAULT" : text2);
				}
				tableColumn.AutoIncrement = Convert.ToBoolean(array[i]["IsIdentity"]);
				int maxLength;
				int.TryParse(array[i]["MaxLength"].ToString(), out maxLength);
				tableColumn.MaxLength = maxLength;
				tableColumn.IsNullable = (array[i]["IsNullable"].ToString() == "YES");
				bool flag = array[i]["IsComputed"].ToString() == "1";
				tableColumn.IsReadOnly = (text == "timestamp" || flag);
				tableColumnCollection.Add(tableColumn);
				table.SchemaName = array[i]["Owner"].ToString();
				this.SetExtendedColumnProperties(table, tableColumn);
			}
			if (SqlDataProvider.dsIndex.Tables[this.Name] == null)
			{
				lock (SqlDataProvider._lockIndex)
				{
					if (SqlDataProvider.dsIndex.Tables[this.Name] == null)
					{
						QueryCommand cmd2 = new QueryCommand("SELECT\r\n    KCU.TABLE_NAME as TableName,\r\n    KCU.TABLE_SCHEMA as Owner,\r\n    KCU.COLUMN_NAME as ColumnName, \r\n    TC.CONSTRAINT_TYPE as ConstraintType \r\nFROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\nJOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\nON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME", this.Name);
						DataTable dataTable2 = new DataTable(this.Name);
						dataTable2.Load(this.GetReader(cmd2));
						SqlDataProvider.dsIndex.Tables.Add(dataTable2);
					}
				}
			}
			DataRow[] array2 = SqlDataProvider.dsIndex.Tables[this.Name].Select(string.Format("TableName ='{0}'", tableName));
			for (int j = 0; j < array2.Length; j++)
			{
				string columnName = array2[j]["ColumnName"].ToString();
				string stringA = array2[j]["constraintType"].ToString();
				TableSchema.TableColumn column = tableColumnCollection.GetColumn(columnName);
				if (Utility.IsMatch(stringA, "PRIMARY KEY"))
				{
					column.IsPrimaryKey = true;
				}
				else if (Utility.IsMatch(stringA, "FOREIGN KEY"))
				{
					column.IsForeignKey = true;
				}
				column.ColumnName = column.ColumnName;
				this.SetExtendedColumnProperties(table, column);
			}
			if (SqlDataProvider.dsPK.Tables[this.Name] == null)
			{
				lock (SqlDataProvider._lockPK)
				{
					if (SqlDataProvider.dsPK.Tables[this.Name] == null)
					{
						QueryCommand cmd3 = new QueryCommand("SELECT \r\n    TC.TABLE_NAME AS PK_TABLE,\r\n    KCU.TABLE_NAME AS FK_TABLE,\r\n    KCU.COLUMN_NAME AS FK_COLUMN\r\nFROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\nJOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\nJOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME", this.Name);
						DataTable dataTable3 = new DataTable(this.Name);
						dataTable3.Load(this.GetReader(cmd3));
						SqlDataProvider.dsPK.Tables.Add(dataTable3);
					}
				}
			}
			DataRow[] array3 = SqlDataProvider.dsPK.Tables[this.Name].Select(string.Format("PK_Table ='{0}'", tableName));
			for (int k = 0; k < array3.Length; k++)
			{
				string columnName2 = array3[k]["FK_Column"].ToString();
				string tableName2 = array3[k]["FK_Table"].ToString();
				TableSchema.PrimaryKeyTable primaryKeyTable = new TableSchema.PrimaryKeyTable(this);
				primaryKeyTable.ColumnName = columnName2;
				primaryKeyTable.TableName = tableName2;
				this.SetExtendedTableProperties(primaryKeyTable);
				table.PrimaryKeyTables.Add(primaryKeyTable);
			}
			if (SqlDataProvider.dsFK.Tables[this.Name] == null)
			{
				lock (SqlDataProvider._lockFK)
				{
					if (SqlDataProvider.dsFK.Tables[this.Name] == null)
					{
						QueryCommand cmd4 = new QueryCommand("SELECT\r\n    FK_Table  = FK.TABLE_NAME,\r\n    FK_Column = CU.COLUMN_NAME,\r\n    PK_Table  = PK.TABLE_NAME,\r\n    PK_Column = PT.COLUMN_NAME, \r\n    Constraint_Name = C.CONSTRAINT_NAME,\r\n    Owner = FK.TABLE_SCHEMA\r\nFROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME\r\nINNER JOIN\r\n    (\t\r\n        SELECT i1.TABLE_NAME, i2.COLUMN_NAME\r\n        FROM  INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1\r\n        INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME\r\n        WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n    ) \r\nPT ON PT.TABLE_NAME = PK.TABLE_NAME", this.Name);
						DataTable dataTable4 = new DataTable(this.Name);
						dataTable4.Load(this.GetReader(cmd4));
						SqlDataProvider.dsFK.Tables.Add(dataTable4);
					}
				}
			}
			DataRow[] array4 = SqlDataProvider.dsFK.Tables[this.Name].Select(string.Format("FK_Table ='{0}'", tableName));
			ArrayList arrayList = new ArrayList();
			for (int l = 0; l < array4.Length; l++)
			{
				string text3 = array4[l]["Constraint_Name"].ToString();
				if (!arrayList.Contains(text3))
				{
					arrayList.Add(text3);
					string columnName3 = array4[l]["FK_Column"].ToString();
					string text4 = array4[l]["PK_Table"].ToString();
					tableColumnCollection.GetColumn(columnName3).ForeignKeyTableName = text4;
					TableSchema.ForeignKeyTable foreignKeyTable = new TableSchema.ForeignKeyTable(this);
					foreignKeyTable.ColumnName = columnName3;
					foreignKeyTable.TableName = text4;
					foreignKeyTable.PrimaryColumnName = array4[l]["PK_Column"].ToString();
					foreignKeyTable.ForeignColumnName = array4[l]["FK_Column"].ToString();
					this.SetExtendedTableProperties(foreignKeyTable);
					table.ForeignKeys.Add(foreignKeyTable);
				}
			}
			if (SqlDataProvider.dsManyToManyCheck.Tables[this.Name] == null)
			{
				lock (SqlDataProvider._lockManyToManyCheck)
				{
					if (SqlDataProvider.dsManyToManyCheck.Tables[this.Name] == null)
					{
						QueryCommand cmd5 = new QueryCommand("SELECT \r\n    FK_Table = FK.TABLE_NAME, \r\n    FK_Column = CU.COLUMN_NAME, \r\n    PK_Table  = PK.TABLE_NAME, \r\n    PK_Column = PT.COLUMN_NAME, \r\n    Constraint_Name = C.CONSTRAINT_NAME\r\nFROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME\r\nINNER JOIN    \r\n(    \r\n    SELECT i1.TABLE_NAME, i2.COLUMN_NAME\r\n    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1\r\n    INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME\r\n    WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n)\r\nPT ON PT.TABLE_NAME = PK.TABLE_NAME\r\n\r\nWHERE FK.TABLE_NAME IN\r\n    (\r\n        SELECT tc.TABLE_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc\r\n        JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME\r\n        JOIN \r\n        (\r\n            SELECT tc.TABLE_NAME, kcu.COLUMN_NAME AS COLUMN_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc\r\n            JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME\r\n            WHERE CONSTRAINT_TYPE = 'FOREIGN KEY'\r\n        ) \r\n        AS t ON t.TABLE_NAME = tc.TABLE_NAME AND t.COLUMN_NAME = kcu.COLUMN_NAME\r\n        WHERE CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n        GROUP BY tc.CONSTRAINT_NAME, tc.TABLE_NAME HAVING COUNT(*) > 1  \r\n    )", this.Name);
						DataTable dataTable5 = new DataTable(this.Name);
						dataTable5.Load(this.GetReader(cmd5));
						SqlDataProvider.dsManyToManyCheck.Tables.Add(dataTable5);
					}
				}
			}
			DataRow[] array5 = SqlDataProvider.dsManyToManyCheck.Tables[this.Name].Select(string.Format("PK_Table = '{0}'", tableName));
			if (array5.Length > 0)
			{
				for (int m = 0; m < array5.Length; m++)
				{
					string text5 = array5[m]["FK_Table"].ToString();
					string mapTableLocalTableKeyColumn = array5[m]["FK_Column"].ToString();
					if (SqlDataProvider.dsManyToManyMap.Tables[this.Name] == null)
					{
						lock (SqlDataProvider._lockManyToManyMap)
						{
							if (SqlDataProvider.dsManyToManyMap.Tables[this.Name] == null)
							{
								QueryCommand cmd6 = new QueryCommand("SELECT \r\n    FK_Table  = FK.TABLE_NAME,\r\n    FK_Column = CU.COLUMN_NAME,\r\n    PK_Table  = PK.TABLE_NAME,\r\n    PK_Column = PT.COLUMN_NAME, Constraint_Name = C.CONSTRAINT_NAME\r\nFROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C\r\nINNER JOIN \tINFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME\r\nINNER JOIN  INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME\r\nINNER JOIN  INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME\r\nINNER JOIN\t\r\n    (\r\n        SELECT i1.TABLE_NAME, i2.COLUMN_NAME\r\n        FROM  INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1\r\n        INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME\r\n        WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n    ) \r\nPT ON PT.TABLE_NAME = PK.TABLE_NAME", this.Name);
								DataTable dataTable6 = new DataTable(this.Name);
								dataTable6.Load(this.GetReader(cmd6));
								SqlDataProvider.dsManyToManyMap.Tables.Add(dataTable6);
							}
						}
					}
					DataRow[] array6 = SqlDataProvider.dsManyToManyMap.Tables[this.Name].Select(string.Format("FK_Table = '{0}' AND PK_Table <> '{1}'", text5, tableName));
					for (int n = 0; n < array6.Length; n++)
					{
						TableSchema.ManyToManyRelationship manyToManyRelationship = new TableSchema.ManyToManyRelationship(text5, table.Provider);
						manyToManyRelationship.ForeignTableName = array6[n]["PK_Table"].ToString();
						manyToManyRelationship.ForeignPrimaryKey = array6[n]["PK_Column"].ToString();
						manyToManyRelationship.MapTableLocalTableKeyColumn = mapTableLocalTableKeyColumn;
						manyToManyRelationship.MapTableForeignTableKeyColumn = array6[n]["FK_Column"].ToString();
						table.ManyToManys.Add(manyToManyRelationship);
					}
				}
			}
			table.Columns = tableColumnCollection;
			return table;
		}

		/// <summary>
		/// Gets the SP params.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		/// <returns></returns>
		// Token: 0x060004E2 RID: 1250 RVA: 0x00016DC8 File Offset: 0x00014FC8
		public override IDataReader GetSPParams(string spName)
		{
			if (this.dtParamSql == null)
			{
				QueryCommand cmd = new QueryCommand("SELECT SPECIFIC_SCHEMA AS SPSchema,SPECIFIC_NAME AS SPName, ORDINAL_POSITION AS OrdinalPosition, \r\n                                                PARAMETER_MODE AS ParamType, IS_RESULT AS IsResult, PARAMETER_NAME AS Name, \r\n                                                DATA_TYPE AS DataType, CHARACTER_MAXIMUM_LENGTH AS DataLength, REPLACE(PARAMETER_NAME, '@', '') \r\n                                                AS CleanName, PARAMETER_MODE as [mode], NUMERIC_PRECISION as NumericPrecision, NUMERIC_SCALE as NumericScale\r\n                                                FROM INFORMATION_SCHEMA.PARAMETERS", this.Name);
				this.dtParamSql = new DataTable();
				this.dtParamSql.Load(this.GetReader(cmd));
			}
			DataTable dataTable = new DataView(this.dtParamSql)
			{
				RowFilter = string.Format("SPName = '{0}'", spName),
				Sort = "OrdinalPosition"
			}.ToTable();
			return dataTable.CreateDataReader();
		}

		/// <summary>
		/// Gets the SP list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060004E3 RID: 1251 RVA: 0x00016E40 File Offset: 0x00015040
		public override string[] GetSPList()
		{
			QueryCommand cmd = new QueryCommand("/* GetSPList() */ " + "SELECT SPECIFIC_NAME AS SPName, SPECIFIC_SCHEMA as 'Schema', ROUTINE_DEFINITION AS SQL, CREATED AS CreatedOn, LAST_ALTERED AS ModifiedOn \r\n                                    FROM INFORMATION_SCHEMA.ROUTINES\r\n                                    WHERE ROUTINE_TYPE='PROCEDURE' AND SPECIFIC_NAME NOT LIKE 'sp_%diagram%'\r\n                                    ORDER BY SPName ASC", this.Name);
			StringBuilder stringBuilder = new StringBuilder();
			using (IDataReader reader = this.GetReader(cmd))
			{
				while (reader.Read())
				{
					stringBuilder.Append(reader[0]);
					stringBuilder.Append("|");
				}
				reader.Close();
			}
			string text = stringBuilder.ToString();
			return text.Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
		}

		/// <summary>
		/// Gets the view name list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060004E4 RID: 1252 RVA: 0x00016EDC File Offset: 0x000150DC
		public override string[] GetViewNameList()
		{
			if (base.ViewNames == null || !base.CurrentConnectionStringIsDefault)
			{
				QueryCommand cmd = new QueryCommand("/* GetViewNameList() */ " + "SELECT TABLE_CATALOG AS [Database], TABLE_SCHEMA AS Owner, TABLE_NAME AS Name, TABLE_TYPE\r\n                                        FROM INFORMATION_SCHEMA.TABLES\r\n                                        WHERE (TABLE_TYPE = 'VIEW') AND (TABLE_NAME <> N'sysdiagrams')", this.Name);
				StringBuilder stringBuilder = new StringBuilder();
				using (IDataReader reader = this.GetReader(cmd))
				{
					while (reader.Read())
					{
						string text = reader["Name"].ToString();
						if (string.IsNullOrEmpty(base.ViewStartsWith) || text.StartsWith(base.ViewStartsWith))
						{
							stringBuilder.Append(reader["Name"]);
							stringBuilder.Append("|");
						}
					}
					reader.Close();
				}
				string text2 = stringBuilder.ToString();
				string[] array = text2.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries);
				Array.Sort<string>(array);
				if (!base.CurrentConnectionStringIsDefault)
				{
					return array;
				}
				base.ViewNames = array;
			}
			return base.ViewNames;
		}

		/// <summary>
		/// Gets the table name list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060004E5 RID: 1253 RVA: 0x00016FE0 File Offset: 0x000151E0
		public override string[] GetTableNameList()
		{
			QueryCommand cmd = new QueryCommand("/* GetTableNameList() */ " + "SELECT TABLE_CATALOG AS [Database], TABLE_SCHEMA AS Owner, TABLE_NAME AS Name, TABLE_TYPE \r\n                                        FROM INFORMATION_SCHEMA.TABLES\r\n                                        WHERE (TABLE_TYPE = 'BASE TABLE') AND (TABLE_NAME <> N'sysdiagrams') AND (TABLE_NAME <> N'dtproperties')", this.Name);
			StringBuilder stringBuilder = new StringBuilder();
			using (IDataReader reader = this.GetReader(cmd))
			{
				while (reader.Read())
				{
					stringBuilder.Append(reader["Name"]);
					stringBuilder.Append("|");
				}
				reader.Close();
			}
			string text = stringBuilder.ToString();
			string[] array = text.Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			Array.Sort<string>(array);
			if (base.CurrentConnectionStringIsDefault)
			{
				base.TableNames = array;
				return base.TableNames;
			}
			return array;
		}

		/// <summary>
		/// Gets the primary key table names.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060004E6 RID: 1254 RVA: 0x000170A4 File Offset: 0x000152A4
		public override ArrayList GetPrimaryKeyTableNames(string tableName)
		{
			QueryCommand queryCommand = new QueryCommand("/* GetPrimaryKeyTableNames(" + tableName + ") */ " + "SELECT KCU.TABLE_NAME AS TableName, KCU.COLUMN_NAME AS ColumnName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE TC.TABLE_NAME = @tblName", this.Name);
			queryCommand.AddParameter("tblName", tableName, DbType.AnsiString);
			ArrayList arrayList = new ArrayList();
			using (IDataReader reader = this.GetReader(queryCommand))
			{
				while (reader.Read())
				{
					arrayList.Add(new string[]
					{
						reader["TableName"].ToString(),
						reader["ColumnName"].ToString()
					});
				}
				reader.Close();
			}
			return arrayList;
		}

		/// <summary>
		/// Gets the primary key tables.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060004E7 RID: 1255 RVA: 0x00017150 File Offset: 0x00015350
		public override TableSchema.Table[] GetPrimaryKeyTables(string tableName)
		{
			QueryCommand queryCommand = new QueryCommand("/* GetPrimaryKeyTables(" + tableName + ") */ " + "SELECT KCU.TABLE_NAME AS TableName, KCU.COLUMN_NAME AS ColumnName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE TC.TABLE_NAME = @tblName", this.Name);
			queryCommand.AddParameter("tblName", tableName, DbType.AnsiString);
			ArrayList arrayList = new ArrayList();
			using (IDataReader reader = this.GetReader(queryCommand))
			{
				while (reader.Read())
				{
					arrayList.Add(reader["TableName"].ToString());
				}
				reader.Close();
			}
			if (arrayList.Count > 0)
			{
				TableSchema.Table[] array = new TableSchema.Table[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i++)
				{
					array[i] = DataService.GetSchema((string)arrayList[i], this.Name, TableType.Table);
				}
				return array;
			}
			return null;
		}

		/// <summary>
		/// Gets the name of the foreign key table.
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060004E8 RID: 1256 RVA: 0x00017228 File Offset: 0x00015428
		public override string GetForeignKeyTableName(string fkColumnName, string tableName)
		{
			QueryCommand queryCommand = new QueryCommand(string.Concat(new string[]
			{
				"/* GetForeignKeyTableName(",
				fkColumnName,
				",",
				tableName,
				") */ ",
				"SELECT TC.TABLE_NAME AS TableName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC  ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE KCU.COLUMN_NAME=@columnName AND KCU.TABLE_NAME = @tblName"
			}), this.Name);
			queryCommand.AddParameter("columnName", fkColumnName, DbType.AnsiString);
			queryCommand.AddParameter("tblName", tableName, DbType.AnsiString);
			object obj = this.ExecuteScalar(queryCommand);
			if (obj == null)
			{
				return null;
			}
			return obj.ToString();
		}

		/// <summary>
		/// Gets the name of the foreign key table.
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <returns></returns>
		// Token: 0x060004E9 RID: 1257 RVA: 0x000172A4 File Offset: 0x000154A4
		public override string GetForeignKeyTableName(string fkColumnName)
		{
			QueryCommand queryCommand = new QueryCommand("/* GetForeignKeyTableName(" + fkColumnName + ") */ " + "SELECT KCU.TABLE_NAME as TableName\r\n                                            FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                            JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\n                                            ON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                            WHERE KCU.COLUMN_NAME=@columnName AND TC.CONSTRAINT_TYPE='PRIMARY KEY'", this.Name);
			queryCommand.AddParameter("columnName", fkColumnName, DbType.AnsiString);
			object obj = this.ExecuteScalar(queryCommand);
			if (obj == null)
			{
				return null;
			}
			return obj.ToString();
		}

		/// <summary>
		/// Gets the foreign key tables.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060004EA RID: 1258 RVA: 0x000172F4 File Offset: 0x000154F4
		public override string[] GetForeignKeyTables(string tableName)
		{
			QueryCommand queryCommand = new QueryCommand("/* GetForeignKeyTables(" + tableName + ") */ " + "SELECT KCU.COLUMN_NAME,TC.TABLE_NAME\r\n                    FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                    JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                    JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC  ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                    WHERE KCU.TABLE_NAME=@tblName", this.Name);
			queryCommand.AddParameter("@tblName", tableName, DbType.AnsiString);
			StringBuilder stringBuilder = new StringBuilder();
			using (IDataReader reader = this.GetReader(queryCommand))
			{
				while (reader.Read())
				{
					stringBuilder.Append(reader["TABLE_NAME"]);
					stringBuilder.Append("|");
				}
				reader.Close();
			}
			string text = stringBuilder.ToString();
			return text.Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
		}

		/// <summary>
		/// Gets the type of the db.
		/// </summary>
		/// <param name="sqlType">Type of the SQL.</param>
		/// <returns></returns>
		// Token: 0x060004EB RID: 1259 RVA: 0x000173A8 File Offset: 0x000155A8
		public override DbType GetDbType(string sqlType)
		{
			switch (sqlType)
			{
			case "varchar":
				return DbType.AnsiString;
			case "nvarchar":
				return DbType.String;
			case "int":
				return DbType.Int32;
			case "uniqueidentifier":
				return DbType.Guid;
			case "datetime":
			case "datetime2":
				return DbType.DateTime;
			case "bigint":
				return DbType.Int64;
			case "binary":
				return DbType.Binary;
			case "bit":
				return DbType.Boolean;
			case "char":
				return DbType.AnsiStringFixedLength;
			case "decimal":
				return DbType.Decimal;
			case "float":
				return DbType.Double;
			case "image":
				return DbType.Binary;
			case "money":
				return DbType.Currency;
			case "nchar":
				return DbType.String;
			case "ntext":
				return DbType.String;
			case "numeric":
				return DbType.Decimal;
			case "real":
				return DbType.Single;
			case "smalldatetime":
				return DbType.DateTime;
			case "smallint":
				return DbType.Int16;
			case "smallmoney":
				return DbType.Currency;
			case "sql_variant":
				return DbType.String;
			case "sysname":
				return DbType.String;
			case "text":
				return DbType.AnsiString;
			case "timestamp":
				return DbType.Binary;
			case "tinyint":
				return DbType.Byte;
			case "varbinary":
				return DbType.Binary;
			}
			return DbType.AnsiString;
		}

		/// <summary>
		/// Gets the command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004EC RID: 1260 RVA: 0x000175F8 File Offset: 0x000157F8
		public override IDbCommand GetCommand(QueryCommand qry)
		{
			SqlCommand sqlCommand = new SqlCommand(qry.CommandSql);
			SqlDataProvider.AddParams(sqlCommand, qry);
			return sqlCommand;
		}

		/// <summary>
		/// Executes a transaction using the passed-commands
		/// </summary>
		/// <param name="commands">The commands.</param>
		// Token: 0x060004ED RID: 1261 RVA: 0x0001761C File Offset: 0x0001581C
		public override void ExecuteTransaction(QueryCommandCollection commands)
		{
			if (commands.Count == 0)
			{
				throw new ArgumentOutOfRangeException("commands", "No commands present");
			}
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				if (automaticConnectionScope.Connection.State == ConnectionState.Closed)
				{
					automaticConnectionScope.Connection.Open();
				}
				SqlTransaction sqlTransaction = (SqlTransaction)automaticConnectionScope.Connection.BeginTransaction();
				foreach (QueryCommand queryCommand in commands)
				{
					if (queryCommand.CommandType == CommandType.Text)
					{
						queryCommand.CommandSql = "/* ExecuteTransaction() */ " + queryCommand.CommandSql;
					}
					SqlCommand sqlCommand = new SqlCommand(queryCommand.CommandSql, (SqlConnection)automaticConnectionScope.Connection, sqlTransaction);
					sqlCommand.CommandType = queryCommand.CommandType;
					SqlDataProvider.AddParams(sqlCommand, queryCommand);
					try
					{
						sqlCommand.ExecuteNonQuery();
					}
					catch (SqlException)
					{
						sqlTransaction.Rollback();
						throw;
					}
				}
				sqlTransaction.Commit();
			}
		}

		/// <summary>
		/// Gets the table name by primary key.
		/// </summary>
		/// <param name="pkName">Name of the pk.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060004EE RID: 1262 RVA: 0x00017734 File Offset: 0x00015934
		public override string GetTableNameByPrimaryKey(string pkName, string providerName)
		{
			object obj = DataService.ExecuteScalar(new QueryCommand("/* GetTableNameByPrimaryKey(" + pkName + ") */ " + "SELECT TC.TABLE_NAME as tableName \r\n                        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                        JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\n                        ON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME \r\n                        WHERE COLUMN_NAME=@columnName\r\n                        AND CONSTRAINT_TYPE='PRIMARY KEY'\r\n                        AND TC.TABLE_NAME NOT LIKE '%'+@mapSuffix\r\n                        AND KCU.ORDINAL_POSITION=1", providerName)
			{
				Parameters = 
				{
					{
						"@columnName",
						pkName,
						DbType.AnsiString
					},
					{
						"@mapSuffix",
						base.ManyToManySuffix,
						DbType.AnsiString
					}
				}
			});
			string result = string.Empty;
			if (obj != null)
			{
				result = obj.ToString();
			}
			return result;
		}

		/// <summary>
		/// Gets the database version.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060004EF RID: 1263 RVA: 0x000177A0 File Offset: 0x000159A0
		protected override string GetDatabaseVersion(string providerName)
		{
			QueryCommand cmd = new QueryCommand("/* GetDatabaseVersion */ SELECT @@version", providerName);
			object obj = DataService.ExecuteScalar(cmd);
			if (obj != null)
			{
				return obj.ToString();
			}
			return "Unknown";
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000177CF File Offset: 0x000159CF
		public override ISqlGenerator GetSqlGenerator(SqlQuery sqlQuery)
		{
			if (Utility.IsSql2005(this))
			{
				return new Sql2005Generator(sqlQuery);
			}
			if (Utility.IsSql2008(this))
			{
				return new Sql2008Generator(sqlQuery);
			}
			return new Sql2000Generator(sqlQuery);
		}

		/// <summary>
		/// Creates a SELECT statement based on the Query object settings
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004F1 RID: 1265 RVA: 0x000177F8 File Offset: 0x000159F8
		public override string GetSelectSql(Query qry)
		{
			if (qry.Columns == null || qry.Columns.Count == 0)
			{
				TableSchema.Table schema = qry.Schema;
				string text = qry.IsDistinct ? "DISTINCT " : string.Empty;
				string value = string.Concat(new string[]
				{
					"/* GetSelectSql(",
					schema.Name,
					") */ ",
					"SELECT ",
					text,
					"TOP ",
					qry.Top,
					" "
				});
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				string text2;
				if (qry.SelectList != null && qry.SelectList.Trim().Length >= 2)
				{
					text2 = qry.SelectList;
				}
				else
				{
					text2 = SqlDataProvider.GetQualifiedSelect(schema);
				}
				if (qry.AliasForeignKeys)
				{
					new List<TableSchema.TableColumn>();
					string format = "[{0}].[{1}].[{2}]";
					foreach (TableSchema.TableColumn tableColumn in qry.Schema.Columns)
					{
						if (tableColumn.IsForeignKey)
						{
							TableSchema.Table foreignKeyTable = DataService.GetForeignKeyTable(tableColumn, tableColumn.Table);
							string newValue = string.Concat(new string[]
							{
								"(SELECT [",
								foreignKeyTable.Descriptor.ColumnName,
								"] FROM [",
								tableColumn.ForeignKeyTableName,
								"] WHERE [",
								tableColumn.ForeignKeyTableName,
								"].[",
								foreignKeyTable.PrimaryKey.ColumnName,
								"]=[",
								tableColumn.Table.Name,
								"].[",
								tableColumn.ColumnName,
								"]) as ",
								tableColumn.ColumnName
							});
							string oldValue = string.Format(format, tableColumn.Table.SchemaName, tableColumn.Table.Name, tableColumn.ColumnName);
							text2 = text2.Replace(oldValue, newValue);
						}
					}
				}
				string text3 = DataProvider.BuildWhere(qry);
				if (qry.OrderByCollection.Count > 0)
				{
					stringBuilder.Append(" ORDER BY ");
					for (int i = 0; i < qry.OrderByCollection.Count; i++)
					{
						string orderString = qry.OrderByCollection[i].OrderString;
						if (!string.IsNullOrEmpty(orderString))
						{
							stringBuilder.Append(orderString);
							if (i + 1 != qry.OrderByCollection.Count)
							{
								stringBuilder.Append(", ");
							}
						}
					}
				}
				else if (schema.PrimaryKey != null && schema.PrimaryKeys.Length == 1 && (!qry.IsDistinct || text2.Contains(schema.PrimaryKey.ColumnName)))
				{
					stringBuilder.Append(" ORDER BY " + OrderBy.Asc(schema.PrimaryKey.ColumnName).OrderString);
				}
				if (qry.PageIndex < 0)
				{
					stringBuilder2.Append(value);
					stringBuilder2.Append(text2);
					stringBuilder2.Append(" FROM ");
					stringBuilder2.Append(schema.QualifiedName);
					stringBuilder2.Append(text3);
					stringBuilder2.Append(stringBuilder);
					stringBuilder2.Append(";");
				}
				else if (schema.PrimaryKey != null)
				{
					string text4 = string.Empty;
					if (Utility.IsString(schema.PrimaryKey))
					{
						text4 = "(" + schema.PrimaryKey.MaxLength + ")";
					}
					stringBuilder2.Append(string.Format("\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {5}\r\n\t\t\t\t\tSET @PageSize = {6}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n\t\t\t\t\t-- create a temp table to hold order ids\r\n\t\t\t\t\tDECLARE @TempTable TABLE (IndexId int identity, _keyID {7}{8})\r\n\r\n\t\t\t\t\t-- insert the table ids and row numbers into the memory table\r\n\t\t\t\t\tINSERT INTO @TempTable\r\n\t\t\t\t\t(\r\n\t\t\t\t\t  _keyID\r\n\t\t\t\t\t)\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t\t{0}\r\n\t\t\t\t\tFROM\r\n\t\t\t\t\t\t{1}\r\n\t\t\t\t\t{3}\r\n\t\t\t\t\t{4}\r\n\r\n\t\t\t\t\t-- select only those rows belonging to the proper page\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t{2}\r\n\t\t\t\t\tFROM {1}\r\n\t\t\t\t\tINNER JOIN @TempTable t ON {1}.{0} = t._keyID\r\n\t\t\t\t\tWHERE t.IndexId BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)\r\n                    {4}", new object[]
					{
						schema.PrimaryKey.ColumnName,
						schema.QualifiedName,
						text2,
						text3,
						stringBuilder,
						qry.PageIndex,
						qry.PageSize,
						Utility.GetSqlDBType(schema.PrimaryKey.DataType),
						text4
					}));
					stringBuilder2.Append(";");
				}
				else
				{
					stringBuilder2.Append(string.Format("\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {4}\r\n\t\t\t\t\tSET @PageSize = {5}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n                    SELECT _indexID = IDENTITY(int, 1, 1), {1} INTO #temp FROM {0} WHERE 1 = 0\r\n                    INSERT INTO #temp ({1}) SELECT {1} FROM {0} {2} {3}\r\n\r\n                    SELECT * FROM #temp\r\n                    WHERE _indexID BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)\r\n\t\t\t\t\t\r\n                    --clean up\r\n                    DROP TABLE #temp\r\n                    ", new object[]
					{
						Utility.QualifyColumnName(schema.SchemaName, schema.Name, qry.Provider),
						SqlDataProvider.GetQualifiedSelect(schema),
						text3,
						stringBuilder,
						qry.PageIndex,
						qry.PageSize
					}));
					stringBuilder2.Append(";");
				}
				return stringBuilder2.ToString();
			}
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder("SELECT ");
			string value2 = " FROM " + qry.Schema.QualifiedName;
			List<TableSchema.Table> list = new List<TableSchema.Table>();
			foreach (TableSchema.TableColumn tableColumn2 in qry.Columns)
			{
				if (!list.Contains(tableColumn2.Table))
				{
					list.Add(tableColumn2.Table);
				}
			}
			StringBuilder stringBuilder5 = new StringBuilder(" FROM ");
			for (int j = 0; j < list.Count; j++)
			{
				stringBuilder5.Append(list[j].QualifiedName);
				stringBuilder5.Append(" j");
				stringBuilder5.Append(list[j].ClassName);
				if (j + 1 < list.Count)
				{
					stringBuilder5.Append(", ");
				}
			}
			stringBuilder5.AppendLine();
			for (int k = 0; k < qry.Columns.Count; k++)
			{
				string value3 = " INNER JOIN ";
				StringBuilder stringBuilder6 = new StringBuilder();
				TableSchema.TableColumn tableColumn3 = qry.Columns[k];
				if (qry.Columns[k].IsNullable)
				{
					value3 = " LEFT JOIN ";
				}
				if (qry.Columns[k].Table == qry.Schema)
				{
					stringBuilder6.Append(qry.Columns[k].ColumnName);
				}
				else
				{
					foreach (TableSchema.TableColumn tableColumn4 in qry.Schema.Columns)
					{
						if (tableColumn4.IsForeignKey && !string.IsNullOrEmpty(tableColumn4.ForeignKeyTableName) && tableColumn4.ForeignKeyTableName == tableColumn3.Table.Name)
						{
							string text5 = "J" + k;
							TableSchema.Table table = tableColumn3.Table;
							string columnName = tableColumn3.ColumnName;
							string text6 = Utility.QualifyColumnName(text5, columnName, qry.Schema.Provider);
							stringBuilder6 = new StringBuilder(text6);
							stringBuilder3.Append(value3);
							stringBuilder3.Append(qry.Schema.Provider.DelimitDbName(table.Name));
							stringBuilder3.Append(" ");
							stringBuilder3.Append(text5);
							stringBuilder3.Append(" ON ");
							string qualifiedName = qry.Schema.QualifiedName;
							stringBuilder3.Append(qualifiedName);
							stringBuilder3.Append(" = ");
							string value4 = Utility.QualifyColumnName(text5, table.PrimaryKey.ColumnName, qry.Schema.Provider);
							stringBuilder3.Append(value4);
							if (qry.OrderByCollection.Count <= 0)
							{
								break;
							}
							using (List<OrderBy>.Enumerator enumerator4 = qry.OrderByCollection.GetEnumerator())
							{
								while (enumerator4.MoveNext())
								{
									OrderBy orderBy = enumerator4.Current;
									orderBy.OrderString = orderBy.OrderString.Replace(qualifiedName, text6);
								}
								break;
							}
						}
					}
				}
				if (k + 1 != qry.Columns.Count)
				{
					stringBuilder6.Append(", ");
				}
				stringBuilder4.Append(stringBuilder6);
			}
			StringBuilder stringBuilder7 = new StringBuilder();
			stringBuilder7.Append(stringBuilder4);
			stringBuilder7.Append(value2);
			stringBuilder7.Append(stringBuilder3);
			if (qry.Wheres.Count > 0)
			{
				string value5 = DataProvider.BuildWhere(qry);
				stringBuilder7.Append(value5);
			}
			if (qry.OrderByCollection.Count > 0)
			{
				stringBuilder7.Append(" ORDER BY ");
				for (int l = 0; l < qry.OrderByCollection.Count; l++)
				{
					string orderString2 = qry.OrderByCollection[l].OrderString;
					if (!string.IsNullOrEmpty(orderString2))
					{
						stringBuilder7.Append(orderString2);
						if (l + 1 != qry.OrderByCollection.Count)
						{
							stringBuilder7.Append(", ");
						}
					}
				}
			}
			return stringBuilder7.ToString();
		}

		/// <summary>
		/// Returns a qualified list of columns ([Table].[Column])
		/// </summary>
		/// <param name="table">The table.</param>
		/// <returns></returns>
		// Token: 0x060004F2 RID: 1266 RVA: 0x00018130 File Offset: 0x00016330
		protected static string GetQualifiedSelect(TableSchema.Table table)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (TableSchema.TableColumn tableColumn in table.Columns)
			{
				stringBuilder.AppendFormat(", [{0}].[{1}].[{2}]", table.SchemaName, table.Name, tableColumn.ColumnName);
			}
			string text = stringBuilder.ToString();
			if (text.Length > 1)
			{
				text = stringBuilder.ToString().Substring(1);
			}
			return text;
		}

		/// <summary>
		/// Loops the TableColums[] array for the object, creating a SQL string
		/// for use as an INSERT statement
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004F3 RID: 1267 RVA: 0x000181C0 File Offset: 0x000163C0
		public override string GetInsertSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			string text = string.Concat(new string[]
			{
				"/* GetInsertSql(",
				schema.Name,
				") */ ",
				"INSERT INTO ",
				schema.QualifiedName
			});
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			bool flag = false;
			string str = string.Empty;
			bool flag2 = true;
			foreach (TableSchema.TableColumn tableColumn in schema.Columns)
			{
				string columnName = tableColumn.ColumnName;
				if (tableColumn.DataType != DbType.Guid || tableColumn.DefaultSetting == null || !(tableColumn.DefaultSetting == "DEFAULT"))
				{
					if (!tableColumn.AutoIncrement && !tableColumn.IsReadOnly)
					{
						if (!flag2)
						{
							stringBuilder.Append(",");
							stringBuilder2.Append(",");
						}
						flag2 = false;
						stringBuilder.Append(this.DelimitDbName(columnName));
						stringBuilder2.Append(Utility.PrefixParameter(columnName, this));
					}
					if (tableColumn.IsPrimaryKey && tableColumn.DataType == DbType.Guid)
					{
						str = tableColumn.ColumnName;
						flag = true;
					}
				}
			}
			text = string.Concat(new object[]
			{
				text,
				"(",
				stringBuilder,
				") "
			});
			string str2 = "SELECT " + "SCOPE_IDENTITY()" + " AS " + "newID;";
			if (flag)
			{
				str2 = " SELECT @" + str + " as newID;";
			}
			text = string.Concat(new object[]
			{
				text,
				"VALUES(",
				stringBuilder2,
				");"
			});
			text += str2;
			return text;
		}

		/// <summary>
		/// Scripts the data.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060004F4 RID: 1268 RVA: 0x000183A8 File Offset: 0x000165A8
		public override string ScriptData(string tableName, string providerName)
		{
			StringBuilder stringBuilder = new StringBuilder(1024, int.MaxValue);
			if (CodeService.ShouldGenerate(tableName, providerName))
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				StringBuilder stringBuilder3 = new StringBuilder();
				StringBuilder stringBuilder4 = new StringBuilder();
				StringBuilder stringBuilder5 = new StringBuilder();
				stringBuilder5.AppendFormat("ALTER TABLE [{0}] NOCHECK CONSTRAINT ALL", tableName);
				stringBuilder5.AppendLine();
				stringBuilder5.AppendFormat("GO", new object[0]);
				stringBuilder5.AppendLine();
				stringBuilder5.AppendFormat("ALTER TABLE [{0}] DISABLE TRIGGER ALL", tableName);
				stringBuilder5.AppendLine();
				stringBuilder5.AppendFormat("GO", new object[0]);
				stringBuilder5.AppendLine();
				StringBuilder stringBuilder6 = new StringBuilder();
				stringBuilder6.AppendFormat("ALTER TABLE [{0}] CHECK CONSTRAINT ALL", tableName);
				stringBuilder6.AppendLine();
				stringBuilder6.AppendLine("GO");
				stringBuilder6.AppendLine();
				stringBuilder6.AppendFormat("ALTER TABLE [{0}] ENABLE TRIGGER ALL", tableName);
				stringBuilder6.AppendLine();
				stringBuilder6.AppendLine("GO");
				stringBuilder6.AppendLine();
				stringBuilder3.AppendFormat("INSERT INTO [{0}] ", tableName);
				TableSchema.Table table = Query.BuildTableSchema(tableName, providerName);
				string columnName = table.Columns[table.Columns.Count - 1].ColumnName;
				foreach (TableSchema.TableColumn tableColumn in table.Columns)
				{
					stringBuilder2.Append("[");
					stringBuilder2.Append(tableColumn.ColumnName);
					stringBuilder2.Append("]");
					if (!Utility.IsMatch(tableColumn.ColumnName, columnName))
					{
						stringBuilder2.Append(", ");
					}
				}
				stringBuilder3.Append("(");
				stringBuilder3.Append(stringBuilder2);
				stringBuilder3.AppendLine(")");
				using (IDataReader dataReader = new Query(table).ExecuteReader())
				{
					while (dataReader.Read())
					{
						StringBuilder stringBuilder7 = new StringBuilder();
						stringBuilder7.Append(stringBuilder3);
						stringBuilder7.Append("VALUES(");
						foreach (TableSchema.TableColumn tableColumn2 in table.Columns)
						{
							if (!tableColumn2.IsReadOnly)
							{
								object obj = dataReader[tableColumn2.ColumnName];
								if (obj != null && obj != DBNull.Value)
								{
									if (tableColumn2.DataType == DbType.Boolean)
									{
										bool flag = Convert.ToBoolean(obj);
										stringBuilder7.Append(flag ? "1" : " 0");
									}
									else if (tableColumn2.DataType == DbType.Byte)
									{
										stringBuilder7.Append(obj);
									}
									else if (tableColumn2.DataType == DbType.Binary)
									{
										stringBuilder7.Append("0x");
										stringBuilder7.Append(Utility.ByteArrayToString((byte[])obj).ToUpper());
									}
									else if (tableColumn2.IsNumeric)
									{
										stringBuilder7.Append(obj);
									}
									else if (tableColumn2.IsDateTime)
									{
										DateTime dateTime = DateTime.Parse(obj.ToString());
										stringBuilder7.Append("'");
										stringBuilder7.Append(dateTime.ToString("yyyy-MM-dd HH:mm:ss"));
										stringBuilder7.Append("'");
									}
									else
									{
										stringBuilder7.Append("'");
										stringBuilder7.Append(obj.ToString().Replace("'", "''"));
										stringBuilder7.Append("'");
									}
								}
								else
								{
									stringBuilder7.Append("NULL");
								}
								if (!Utility.IsMatch(tableColumn2.ColumnName, columnName))
								{
									stringBuilder7.Append(", ");
								}
							}
						}
						stringBuilder7.AppendLine(")");
						stringBuilder4.Append(stringBuilder7);
					}
					dataReader.Close();
				}
				stringBuilder.AppendLine(stringBuilder5.ToString());
				if (table.PrimaryKey != null && table.PrimaryKey.AutoIncrement)
				{
					stringBuilder.Append("SET IDENTITY_INSERT [");
					stringBuilder.Append(tableName);
					stringBuilder.AppendLine("] ON ");
				}
				stringBuilder.Append("PRINT 'Begin inserting data in ");
				stringBuilder.Append(tableName);
				stringBuilder.AppendLine("'");
				stringBuilder.Append(stringBuilder4);
				if (table.PrimaryKey != null && table.PrimaryKey.AutoIncrement)
				{
					stringBuilder.Append("SET IDENTITY_INSERT [");
					stringBuilder.Append(tableName);
					stringBuilder.AppendLine("] OFF ");
				}
				stringBuilder.AppendLine(stringBuilder6.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400029A RID: 666
		private const string EXTENDED_PROPERTIES_ALL = "SELECT \r\n    t.name AS [TABLE_NAME], \r\n    c.name AS [COLUMN_NAME], \r\n    ep.name AS [EXTENDED_NAME],\r\n    value AS [EXTENDED_VALUE]\r\nFROM sys.extended_properties AS ep\r\nINNER JOIN sys.tables AS t ON ep.major_id = t.object_id \r\nLEFT JOIN sys.columns AS c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id\r\nWHERE class = 1 OR class = 3";

		// Token: 0x0400029B RID: 667
		private const string EXTENDED_PROPERTIES_COLUMNS_2000 = "SELECT \r\n    objname AS COLUMN_NAME,\r\n    [name] AS EXTENDED_NAME,\r\n    [value] AS EXTENDED_VALUE\r\nFROM ::fn_listextendedproperty (NULL, 'user', '{0}', 'TABLE', '{1}', 'COLUMN', DEFAULT);";

		// Token: 0x0400029C RID: 668
		private const string EXTENDED_PROPERTIES_TABLES_2000 = "SELECT \r\n    objname AS TABLE_NAME,\r\n    [name] AS EXTENDED_NAME,\r\n    [value] AS EXTENDED_VALUE\r\nFROM ::fn_listextendedproperty (NULL, 'user', '{0}', 'TABLE', default, NULL, NULL);";

		// Token: 0x0400029D RID: 669
		private const string FOREIGN_TABLE_LIST_ALL = "SELECT\r\n    FK_Table  = FK.TABLE_NAME,\r\n    FK_Column = CU.COLUMN_NAME,\r\n    PK_Table  = PK.TABLE_NAME,\r\n    PK_Column = PT.COLUMN_NAME, \r\n    Constraint_Name = C.CONSTRAINT_NAME,\r\n    Owner = FK.TABLE_SCHEMA\r\nFROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME\r\nINNER JOIN\r\n    (\t\r\n        SELECT i1.TABLE_NAME, i2.COLUMN_NAME\r\n        FROM  INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1\r\n        INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME\r\n        WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n    ) \r\nPT ON PT.TABLE_NAME = PK.TABLE_NAME";

		// Token: 0x0400029E RID: 670
		private const string INDEX_SQL_ALL = "SELECT\r\n    KCU.TABLE_NAME as TableName,\r\n    KCU.TABLE_SCHEMA as Owner,\r\n    KCU.COLUMN_NAME as ColumnName, \r\n    TC.CONSTRAINT_TYPE as ConstraintType \r\nFROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\nJOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\nON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME";

		// Token: 0x0400029F RID: 671
		private const string MANY_TO_MANY_CHECK_ALL = "SELECT \r\n    FK_Table = FK.TABLE_NAME, \r\n    FK_Column = CU.COLUMN_NAME, \r\n    PK_Table  = PK.TABLE_NAME, \r\n    PK_Column = PT.COLUMN_NAME, \r\n    Constraint_Name = C.CONSTRAINT_NAME\r\nFROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME\r\nINNER JOIN    \r\n(    \r\n    SELECT i1.TABLE_NAME, i2.COLUMN_NAME\r\n    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1\r\n    INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME\r\n    WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n)\r\nPT ON PT.TABLE_NAME = PK.TABLE_NAME\r\n\r\nWHERE FK.TABLE_NAME IN\r\n    (\r\n        SELECT tc.TABLE_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc\r\n        JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME\r\n        JOIN \r\n        (\r\n            SELECT tc.TABLE_NAME, kcu.COLUMN_NAME AS COLUMN_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc\r\n            JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME\r\n            WHERE CONSTRAINT_TYPE = 'FOREIGN KEY'\r\n        ) \r\n        AS t ON t.TABLE_NAME = tc.TABLE_NAME AND t.COLUMN_NAME = kcu.COLUMN_NAME\r\n        WHERE CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n        GROUP BY tc.CONSTRAINT_NAME, tc.TABLE_NAME HAVING COUNT(*) > 1  \r\n    )";

		// Token: 0x040002A0 RID: 672
		private const string MANY_TO_MANY_FOREIGN_MAP_ALL = "SELECT \r\n    FK_Table  = FK.TABLE_NAME,\r\n    FK_Column = CU.COLUMN_NAME,\r\n    PK_Table  = PK.TABLE_NAME,\r\n    PK_Column = PT.COLUMN_NAME, Constraint_Name = C.CONSTRAINT_NAME\r\nFROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C\r\nINNER JOIN \tINFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME\r\nINNER JOIN  INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME\r\nINNER JOIN  INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME\r\nINNER JOIN\t\r\n    (\r\n        SELECT i1.TABLE_NAME, i2.COLUMN_NAME\r\n        FROM  INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1\r\n        INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME\r\n        WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n    ) \r\nPT ON PT.TABLE_NAME = PK.TABLE_NAME";

		// Token: 0x040002A1 RID: 673
		private const string PRIMARY_TABLE_LIST_ALL = "SELECT \r\n    TC.TABLE_NAME AS PK_TABLE,\r\n    KCU.TABLE_NAME AS FK_TABLE,\r\n    KCU.COLUMN_NAME AS FK_COLUMN\r\nFROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\nJOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\nJOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME";

		// Token: 0x040002A2 RID: 674
		private const string SP_PARAM_SQL_ALL = "SELECT SPECIFIC_SCHEMA AS SPSchema,SPECIFIC_NAME AS SPName, ORDINAL_POSITION AS OrdinalPosition, \r\n                                                PARAMETER_MODE AS ParamType, IS_RESULT AS IsResult, PARAMETER_NAME AS Name, \r\n                                                DATA_TYPE AS DataType, CHARACTER_MAXIMUM_LENGTH AS DataLength, REPLACE(PARAMETER_NAME, '@', '') \r\n                                                AS CleanName, PARAMETER_MODE as [mode], NUMERIC_PRECISION as NumericPrecision, NUMERIC_SCALE as NumericScale\r\n                                                FROM INFORMATION_SCHEMA.PARAMETERS";

		// Token: 0x040002A3 RID: 675
		private const string TABLE_COLUMN_SQL_ALL = "SELECT \r\n    TABLE_CATALOG AS [Database],\r\n    TABLE_SCHEMA AS Owner, \r\n    TABLE_NAME AS TableName, \r\n    COLUMN_NAME AS ColumnName, \r\n    ORDINAL_POSITION AS OrdinalPosition, \r\n    COLUMN_DEFAULT AS DefaultSetting, \r\n    IS_NULLABLE AS IsNullable, DATA_TYPE AS DataType, \r\n    CHARACTER_MAXIMUM_LENGTH AS MaxLength, \r\n    DATETIME_PRECISION AS DatePrecision,\r\n    COLUMNPROPERTY(object_id('[' + TABLE_SCHEMA + '].[' + TABLE_NAME + ']'), COLUMN_NAME, 'IsIdentity') AS IsIdentity,\r\n    COLUMNPROPERTY(object_id('[' + TABLE_SCHEMA + '].[' + TABLE_NAME + ']'), COLUMN_NAME, 'IsComputed') as IsComputed\r\nFROM  INFORMATION_SCHEMA.COLUMNS\r\nORDER BY OrdinalPosition ASC";

		// Token: 0x040002A4 RID: 676
		private const string FOREIGN_TABLE_LIST = "SELECT KCU.COLUMN_NAME,TC.TABLE_NAME\r\n                    FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                    JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                    JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC  ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                    WHERE KCU.TABLE_NAME=@tblName";

		// Token: 0x040002A5 RID: 677
		private const string GET_FOREIGN_KEY_SQL = "SELECT TC.TABLE_NAME AS TableName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC  ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE KCU.COLUMN_NAME=@columnName AND KCU.TABLE_NAME = @tblName";

		// Token: 0x040002A6 RID: 678
		private const string GET_PRIMARY_KEY_SQL = "SELECT KCU.TABLE_NAME AS TableName, KCU.COLUMN_NAME AS ColumnName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE TC.TABLE_NAME = @tblName";

		// Token: 0x040002A7 RID: 679
		private const string GET_TABLE_SQL = "SELECT KCU.TABLE_NAME as TableName\r\n                                            FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                            JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\n                                            ON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                            WHERE KCU.COLUMN_NAME=@columnName AND TC.CONSTRAINT_TYPE='PRIMARY KEY'";

		// Token: 0x040002A8 RID: 680
		private const string PAGING_SQL = "\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {5}\r\n\t\t\t\t\tSET @PageSize = {6}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n\t\t\t\t\t-- create a temp table to hold order ids\r\n\t\t\t\t\tDECLARE @TempTable TABLE (IndexId int identity, _keyID {7}{8})\r\n\r\n\t\t\t\t\t-- insert the table ids and row numbers into the memory table\r\n\t\t\t\t\tINSERT INTO @TempTable\r\n\t\t\t\t\t(\r\n\t\t\t\t\t  _keyID\r\n\t\t\t\t\t)\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t\t{0}\r\n\t\t\t\t\tFROM\r\n\t\t\t\t\t\t{1}\r\n\t\t\t\t\t{3}\r\n\t\t\t\t\t{4}\r\n\r\n\t\t\t\t\t-- select only those rows belonging to the proper page\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t{2}\r\n\t\t\t\t\tFROM {1}\r\n\t\t\t\t\tINNER JOIN @TempTable t ON {1}.{0} = t._keyID\r\n\t\t\t\t\tWHERE t.IndexId BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)\r\n                    {4}";

		// Token: 0x040002A9 RID: 681
		private const string PAGING_VIEW_SQL = "\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {4}\r\n\t\t\t\t\tSET @PageSize = {5}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n                    SELECT _indexID = IDENTITY(int, 1, 1), {1} INTO #temp FROM {0} WHERE 1 = 0\r\n                    INSERT INTO #temp ({1}) SELECT {1} FROM {0} {2} {3}\r\n\r\n                    SELECT * FROM #temp\r\n                    WHERE _indexID BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)\r\n\t\t\t\t\t\r\n                    --clean up\r\n                    DROP TABLE #temp\r\n                    ";

		// Token: 0x040002AA RID: 682
		private const string SP_SQL = "SELECT SPECIFIC_NAME AS SPName, SPECIFIC_SCHEMA as 'Schema', ROUTINE_DEFINITION AS SQL, CREATED AS CreatedOn, LAST_ALTERED AS ModifiedOn \r\n                                    FROM INFORMATION_SCHEMA.ROUTINES\r\n                                    WHERE ROUTINE_TYPE='PROCEDURE' AND SPECIFIC_NAME NOT LIKE 'sp_%diagram%'\r\n                                    ORDER BY SPName ASC";

		// Token: 0x040002AB RID: 683
		private const string TABLE_BY_PK = "SELECT TC.TABLE_NAME as tableName \r\n                        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                        JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\n                        ON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME \r\n                        WHERE COLUMN_NAME=@columnName\r\n                        AND CONSTRAINT_TYPE='PRIMARY KEY'\r\n                        AND TC.TABLE_NAME NOT LIKE '%'+@mapSuffix\r\n                        AND KCU.ORDINAL_POSITION=1";

		// Token: 0x040002AC RID: 684
		private const string TABLE_SQL = "SELECT TABLE_CATALOG AS [Database], TABLE_SCHEMA AS Owner, TABLE_NAME AS Name, TABLE_TYPE \r\n                                        FROM INFORMATION_SCHEMA.TABLES\r\n                                        WHERE (TABLE_TYPE = 'BASE TABLE') AND (TABLE_NAME <> N'sysdiagrams') AND (TABLE_NAME <> N'dtproperties')";

		// Token: 0x040002AD RID: 685
		private const string VIEW_SQL = "SELECT TABLE_CATALOG AS [Database], TABLE_SCHEMA AS Owner, TABLE_NAME AS Name, TABLE_TYPE\r\n                                        FROM INFORMATION_SCHEMA.TABLES\r\n                                        WHERE (TABLE_TYPE = 'VIEW') AND (TABLE_NAME <> N'sysdiagrams')";

		// Token: 0x040002AE RID: 686
		private static readonly object _lockColumns = new object();

		// Token: 0x040002AF RID: 687
		private static readonly object _lockExtendedProperties = new object();

		// Token: 0x040002B0 RID: 688
		private static readonly object _lockFK = new object();

		// Token: 0x040002B1 RID: 689
		private static readonly object _lockIndex = new object();

		// Token: 0x040002B2 RID: 690
		private static readonly object _lockManyToManyCheck = new object();

		// Token: 0x040002B3 RID: 691
		private static readonly object _lockManyToManyMap = new object();

		// Token: 0x040002B4 RID: 692
		private static readonly object _lockPK = new object();

		// Token: 0x040002B5 RID: 693
		private static readonly DataSet dsColumns = new DataSet();

		// Token: 0x040002B6 RID: 694
		private static readonly DataSet dsExtendedProperties = new DataSet();

		// Token: 0x040002B7 RID: 695
		private static readonly DataSet dsFK = new DataSet();

		// Token: 0x040002B8 RID: 696
		private static readonly DataSet dsIndex = new DataSet();

		// Token: 0x040002B9 RID: 697
		private static readonly DataSet dsManyToManyCheck = new DataSet();

		// Token: 0x040002BA RID: 698
		private static readonly DataSet dsManyToManyMap = new DataSet();

		// Token: 0x040002BB RID: 699
		private static readonly DataSet dsPK = new DataSet();

		// Token: 0x040002BC RID: 700
		private DataTable dtParamSql;
	}
}
