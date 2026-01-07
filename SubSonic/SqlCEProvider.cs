using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlServerCe;
using System.Text;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the SqlCEProvider class
	/// </summary>
	// Token: 0x02000054 RID: 84
	public class SqlCEProvider : DataProvider
	{
		/// <summary>
		/// Gets the type of the named provider.
		/// </summary>
		/// <value>The type of the named provider.</value>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0001106B File Offset: 0x0000F26B
		public override string NamedProviderType
		{
			get
			{
				return "SqlCEProvider";
			}
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000417 RID: 1047 RVA: 0x00011072 File Offset: 0x0000F272
		public override DbConnection CreateConnection()
		{
			return this.CreateConnection(base.DefaultConnectionString);
		}

		/// <summary>
		/// Reloads the cached schema
		/// </summary>
		// Token: 0x06000418 RID: 1048 RVA: 0x00011080 File Offset: 0x0000F280
		public override void ReloadSchema()
		{
			SqlCEProvider.dsColumns.Tables.Clear();
			SqlCEProvider.dsExtendedProperties.Tables.Clear();
			SqlCEProvider.dsFK.Tables.Clear();
			SqlCEProvider.dsIndex.Tables.Clear();
			SqlCEProvider.dsManyToManyCheck.Tables.Clear();
			SqlCEProvider.dsManyToManyMap.Tables.Clear();
			SqlCEProvider.dsPK.Tables.Clear();
			if (this.dtParamSql != null)
			{
				this.dtParamSql.Clear();
			}
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <param name="newConnectionString">The new connection string.</param>
		/// <returns></returns>
		// Token: 0x06000419 RID: 1049 RVA: 0x0001110C File Offset: 0x0000F30C
		public override DbConnection CreateConnection(string newConnectionString)
		{
			SqlCeConnection sqlCeConnection = new SqlCeConnection(newConnectionString);
			sqlCeConnection.Open();
			return sqlCeConnection;
		}

		/// <summary>
		/// Adds the params.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <param name="qry">The qry.</param>
		// Token: 0x0600041A RID: 1050 RVA: 0x00011128 File Offset: 0x0000F328
		private static void AddParams(SqlCeCommand cmd, QueryCommand qry)
		{
			if (qry.Parameters != null)
			{
				foreach (QueryParameter queryParameter in qry.Parameters)
				{
					SqlCeParameter sqlCeParameter = new SqlCeParameter(queryParameter.ParameterName, Utility.GetSqlDBType(queryParameter.DataType));
					sqlCeParameter.Direction = queryParameter.Mode;
					if (sqlCeParameter.Direction == ParameterDirection.Output || sqlCeParameter.Direction == ParameterDirection.InputOutput)
					{
						sqlCeParameter.Size = queryParameter.Size;
					}
					if (queryParameter.Scale != null)
					{
						sqlCeParameter.Scale = Convert.ToByte(queryParameter.Scale);
					}
					if (queryParameter.Precision != null)
					{
						sqlCeParameter.Precision = Convert.ToByte(queryParameter.Precision);
					}
					if (queryParameter.ParameterValue == null || Utility.IsMatch(queryParameter.ParameterValue.ToString(), "null"))
					{
						sqlCeParameter.Value = DBNull.Value;
					}
					else if (queryParameter.DataType == DbType.Guid)
					{
						string text = queryParameter.ParameterValue.ToString();
						if (!string.IsNullOrEmpty(text))
						{
							if (!Utility.IsMatch(text, "DEFAULT"))
							{
								sqlCeParameter.Value = new Guid(queryParameter.ParameterValue.ToString());
							}
						}
						else
						{
							sqlCeParameter.Value = DBNull.Value;
						}
					}
					else
					{
						sqlCeParameter.Value = queryParameter.ParameterValue;
					}
					cmd.Parameters.Add(sqlCeParameter);
				}
			}
		}

		/// <summary>
		/// Checkouts the output params.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <param name="qry">The qry.</param>
		// Token: 0x0600041B RID: 1051 RVA: 0x000112BC File Offset: 0x0000F4BC
		private static void CheckoutOutputParams(SqlCeCommand cmd, QueryCommand qry)
		{
			if (qry.CommandType == CommandType.StoredProcedure && qry.HasOutputParams())
			{
				foreach (QueryParameter queryParameter in qry.Parameters)
				{
					if (queryParameter.Mode == ParameterDirection.InputOutput || queryParameter.Mode == ParameterDirection.Output)
					{
						object value = cmd.Parameters[queryParameter.ParameterName].Value;
						qry.OutputValues.Add(value);
					}
				}
			}
		}

		/// <summary>
		/// Gets the reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600041C RID: 1052 RVA: 0x00011350 File Offset: 0x0000F550
		public override IDataReader GetReader(QueryCommand qry)
		{
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			SqlCeCommand sqlCeCommand = new SqlCeCommand(qry.CommandSql);
			sqlCeCommand.CommandType = qry.CommandType;
			sqlCeCommand.CommandTimeout = 0;
			SqlCEProvider.AddParams(sqlCeCommand, qry);
			sqlCeCommand.Connection = automaticConnectionScope.GetConnection<SqlCeConnection>();
			IDataReader result;
			try
			{
				result = (automaticConnectionScope.IsUsingSharedConnection ? sqlCeCommand.ExecuteReader() : sqlCeCommand.ExecuteReader(CommandBehavior.CloseConnection));
			}
			catch (SqlCeException)
			{
				automaticConnectionScope.Dispose();
				throw;
			}
			SqlCEProvider.CheckoutOutputParams(sqlCeCommand, qry);
			return result;
		}

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600041D RID: 1053 RVA: 0x000113D4 File Offset: 0x0000F5D4
		public override T GetDataSet<T>(QueryCommand qry)
		{
			T t = Activator.CreateInstance<T>();
			if (qry.CommandType == CommandType.Text)
			{
				qry.CommandSql = "/* GetDataSet() */ " + qry.CommandSql;
			}
			SqlCeCommand sqlCeCommand = new SqlCeCommand(qry.CommandSql);
			sqlCeCommand.CommandType = qry.CommandType;
			sqlCeCommand.CommandTimeout = 0;
			SqlCeDataAdapter sqlCeDataAdapter = new SqlCeDataAdapter(sqlCeCommand);
			DataProvider.AddTableMappings(sqlCeDataAdapter, t);
			T result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				sqlCeCommand.Connection = automaticConnectionScope.GetConnection<SqlCeConnection>();
				SqlCEProvider.AddParams(sqlCeCommand, qry);
				sqlCeDataAdapter.Fill(t);
				SqlCEProvider.CheckoutOutputParams(sqlCeCommand, qry);
				result = t;
			}
			return result;
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600041E RID: 1054 RVA: 0x00011488 File Offset: 0x0000F688
		public override object ExecuteScalar(QueryCommand qry)
		{
			object result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				SqlCeCommand sqlCeCommand = new SqlCeCommand(qry.CommandSql);
				sqlCeCommand.CommandType = qry.CommandType;
				sqlCeCommand.CommandTimeout = 0;
				SqlCEProvider.AddParams(sqlCeCommand, qry);
				sqlCeCommand.Connection = automaticConnectionScope.GetConnection<SqlCeConnection>();
				object obj;
				if (qry.CommandSql.ToLower().Contains("insert"))
				{
					sqlCeCommand.ExecuteScalar();
					obj = new SqlCeCommand("SELECT  @@IDENTITY  AS newID;")
					{
						CommandType = CommandType.Text,
						Connection = automaticConnectionScope.GetConnection<SqlCeConnection>()
					}.ExecuteScalar();
				}
				else
				{
					obj = sqlCeCommand.ExecuteScalar();
				}
				SqlCEProvider.CheckoutOutputParams(sqlCeCommand, qry);
				result = obj;
			}
			return result;
		}

		/// <summary>
		/// Executes the query.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600041F RID: 1055 RVA: 0x00011544 File Offset: 0x0000F744
		public override int ExecuteQuery(QueryCommand qry)
		{
			int result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				SqlCeCommand sqlCeCommand = new SqlCeCommand(qry.CommandSql);
				sqlCeCommand.CommandType = qry.CommandType;
				sqlCeCommand.CommandTimeout = 0;
				SqlCEProvider.AddParams(sqlCeCommand, qry);
				sqlCeCommand.Connection = automaticConnectionScope.GetConnection<SqlCeConnection>();
				Console.WriteLine(sqlCeCommand.CommandText);
				int num = sqlCeCommand.ExecuteNonQuery();
				SqlCEProvider.CheckoutOutputParams(sqlCeCommand, qry);
				result = num;
			}
			return result;
		}

		/// <summary>
		/// Loads the extended property data set.
		/// </summary>
		// Token: 0x06000420 RID: 1056 RVA: 0x000115C4 File Offset: 0x0000F7C4
		private void LoadExtendedPropertyDataSet()
		{
			if (SqlCEProvider.dsExtendedProperties.Tables[this.Name] == null)
			{
				QueryCommand cmd = new QueryCommand("SELECT \r\n    t.name AS [TABLE_NAME], \r\n    c.name AS [COLUMN_NAME], \r\n    ep.name AS [EXTENDED_NAME],\r\n    value AS [EXTENDED_VALUE]\r\nFROM sys.extended_properties AS ep\r\nINNER JOIN sys.tables AS t ON ep.major_id = t.object_id \r\nLEFT JOIN sys.columns AS c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id\r\nWHERE class = 1 OR class = 3", this.Name);
				DataTable dataTable = new DataTable(this.Name);
				dataTable.Load(this.GetReader(cmd));
				SqlCEProvider.dsExtendedProperties.Tables.Add(dataTable);
			}
		}

		/// <summary>
		/// Sets the extended table properties.
		/// </summary>
		/// <param name="tblSchema">The TBL schema.</param>
		// Token: 0x06000421 RID: 1057 RVA: 0x00011624 File Offset: 0x0000F824
		private void SetExtendedTableProperties(TableSchema.AbstractTableSchema tblSchema)
		{
			if (base.UseExtendedProperties)
			{
				DataRow[] array = null;
				if (Utility.IsSql2005(this))
				{
					this.LoadExtendedPropertyDataSet();
					array = SqlCEProvider.dsExtendedProperties.Tables[this.Name].Select("TABLE_NAME ='" + tblSchema.TableName + "' AND COLUMN_NAME IS NULL");
				}
				else if (Utility.IsSql2000(this))
				{
					string sql = string.Format("SELECT \r\n    objname AS TABLE_NAME,\r\n    [name] AS EXTENDED_NAME,\r\n    [value] AS EXTENDED_VALUE\r\nFROM fn_listextendedproperty (NULL, 'SCHEMA', '{0}', 'TABLE', default, NULL, NULL);", tblSchema.SchemaName);
					QueryCommand cmd = new QueryCommand(sql, this.Name);
					DataTable dataTable = new DataTable(this.Name);
					dataTable.Load(this.GetReader(cmd));
					array = dataTable.Select("TABLE_NAME ='" + tblSchema.TableName + "'");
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
		// Token: 0x06000422 RID: 1058 RVA: 0x0001172C File Offset: 0x0000F92C
		private void SetExtendedColumnProperties(TableSchema.AbstractTableSchema tableSchema, TableSchema.TableColumn tableColumn)
		{
			if (base.UseExtendedProperties && Utility.IsSql2005(this))
			{
				DataRow[] array = null;
				if (Utility.IsSql2005(this))
				{
					this.LoadExtendedPropertyDataSet();
					array = SqlCEProvider.dsExtendedProperties.Tables[this.Name].Select(string.Concat(new string[]
					{
						"TABLE_NAME ='",
						tableSchema.TableName,
						"' AND COLUMN_NAME = '",
						tableColumn.ColumnName,
						"'"
					}));
				}
				else if (Utility.IsSql2000(this))
				{
					string sql = string.Format("SELECT \r\n    objname AS COLUMN_NAME,\r\n    [name] AS EXTENDED_NAME,\r\n    [value] AS EXTENDED_VALUE\r\nFROM fn_listextendedproperty (NULL, 'SCHEMA', '{0}', 'TABLE', '{1}', 'COLUMN', DEFAULT);", tableSchema.SchemaName, tableSchema.TableName);
					QueryCommand cmd = new QueryCommand(sql, this.Name);
					DataTable dataTable = new DataTable(this.Name);
					dataTable.Load(this.GetReader(cmd));
					array = dataTable.Select("COLUMN_NAME ='" + tableColumn.ColumnName + "'");
				}
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						tableColumn.ExtendedProperties.Add(new TableSchema.ExtendedProperty(array[i]["EXTENDED_NAME"].ToString(), array[i]["EXTENDED_VALUE"].ToString()));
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
		// Token: 0x06000423 RID: 1059 RVA: 0x0001186C File Offset: 0x0000FA6C
		public override TableSchema.Table GetTableSchema(string tableName, TableType tableType)
		{
			if (SqlCEProvider.dsColumns.Tables[this.Name] == null)
			{
				QueryCommand queryCommand = new QueryCommand("SELECT\r\n    TABLE_NAME AS TableName, \r\n    COLUMN_NAME AS ColumnName,\r\n \r\n    DATA_TYPE AS DataType,     IS_NULLABLE AS IsNullable,\r\n    case when CHARACTER_MAXIMUM_LENGTH is null then 0  else CHARACTER_MAXIMUM_LENGTH end AS MaxLength,\r\n    case when AUTOINC_SEED is null then 0 else 1 end as IsIdentity\r\n\r\n    FROM  INFORMATION_SCHEMA.COLUMNS", this.Name);
				queryCommand.CommandTimeout = 0;
				DataTable dataTable = new DataTable(this.Name);
				dataTable.Load(this.GetReader(queryCommand));
				SqlCEProvider.dsColumns.Tables.Add(dataTable);
			}
			DataRow[] array = SqlCEProvider.dsColumns.Tables[this.Name].Select("TableName ='" + tableName + "'");
			if (array.Length == 0)
			{
				return null;
			}
			TableSchema.TableColumnCollection tableColumnCollection = new TableSchema.TableColumnCollection();
			TableSchema.Table table = new TableSchema.Table(tableName, tableType, this);
			table.ForeignKeys = new TableSchema.ForeignKeyTableCollection();
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i]["DataType"].ToString().ToLower();
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = array[i]["ColumnName"].ToString();
				tableColumn.DataType = this.GetDbType(text);
				tableColumn.AutoIncrement = Convert.ToBoolean(array[i]["IsIdentity"]);
				int maxLength;
				int.TryParse(array[i]["MaxLength"].ToString(), out maxLength);
				tableColumn.MaxLength = maxLength;
				tableColumn.IsNullable = (array[i]["IsNullable"].ToString() == "YES");
				tableColumn.IsReadOnly = (text == "timestamp");
				tableColumnCollection.Add(tableColumn);
				this.SetExtendedColumnProperties(table, tableColumn);
			}
			if (SqlCEProvider.dsIndex.Tables[this.Name] == null)
			{
				QueryCommand queryCommand2 = new QueryCommand("SELECT\r\n    KCU.TABLE_NAME as TableName,\r\n    KCU.COLUMN_NAME as ColumnName, \r\n    TC.CONSTRAINT_TYPE as ConstraintType \r\nFROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\nJOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\nON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME", this.Name);
				queryCommand2.CommandTimeout = 0;
				DataTable dataTable2 = new DataTable(this.Name);
				dataTable2.Load(this.GetReader(queryCommand2));
				SqlCEProvider.dsIndex.Tables.Add(dataTable2);
			}
			DataRow[] array2 = SqlCEProvider.dsIndex.Tables[this.Name].Select("TableName ='" + tableName + "'");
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
			if (SqlCEProvider.dsPK.Tables[this.Name] == null)
			{
				QueryCommand queryCommand3 = new QueryCommand("SELECT \r\n    TC.TABLE_NAME AS PK_TABLE,\r\n    KCU.TABLE_NAME AS FK_TABLE,\r\n    KCU.COLUMN_NAME AS FK_COLUMN\r\nFROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\nJOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\nJOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME", this.Name);
				queryCommand3.CommandTimeout = 0;
				DataTable dataTable3 = new DataTable(this.Name);
				dataTable3.Load(this.GetReader(queryCommand3));
				SqlCEProvider.dsPK.Tables.Add(dataTable3);
			}
			DataRow[] array3 = SqlCEProvider.dsPK.Tables[this.Name].Select("PK_Table ='" + tableName + "'");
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
			if (SqlCEProvider.dsFK.Tables[this.Name] == null)
			{
				QueryCommand cmd = new QueryCommand("select c.CONSTRAINT_NAME as Constraint_Name, c.COLUMN_NAME as PK_Column, cr.COLUMN_NAME as FK_Column, cr.TABLE_NAME as FK_Table\r\nfrom INFORMATION_SCHEMA.TABLE_CONSTRAINTS fk \r\njoin INFORMATION_SCHEMA.KEY_COLUMN_USAGE c on c.CONSTRAINT_NAME = fk.CONSTRAINT_NAME\r\njoin INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS rc on rc.CONSTRAINT_NAME = fk.CONSTRAINT_NAME\r\njoin INFORMATION_SCHEMA.KEY_COLUMN_USAGE cr on cr.CONSTRAINT_NAME = rc.UNIQUE_CONSTRAINT_NAME \r\n\tand cr.ORDINAL_POSITION = c.ORDINAL_POSITION\r\nwhere fk.CONSTRAINT_TYPE = 'FOREIGN KEY'\r\norder by c.CONSTRAINT_NAME, c.ORDINAL_POSITION", this.Name);
				DataTable dataTable4 = new DataTable(this.Name);
				dataTable4.Load(this.GetReader(cmd));
				SqlCEProvider.dsFK.Tables.Add(dataTable4);
			}
			DataRow[] array4 = SqlCEProvider.dsFK.Tables[this.Name].Select("FK_Table ='" + tableName + "'");
			ArrayList arrayList = new ArrayList();
			for (int l = 0; l < array4.Length; l++)
			{
				string text2 = array4[l]["Constraint_Name"].ToString();
				if (!arrayList.Contains(text2))
				{
					arrayList.Add(text2);
					string columnName3 = array4[l]["FK_Column"].ToString();
					string text3 = array4[l]["PK_Table"].ToString();
					tableColumnCollection.GetColumn(columnName3).ForeignKeyTableName = text3;
					TableSchema.ForeignKeyTable foreignKeyTable = new TableSchema.ForeignKeyTable(this);
					foreignKeyTable.ColumnName = columnName3;
					foreignKeyTable.TableName = text3;
					this.SetExtendedTableProperties(foreignKeyTable);
					table.ForeignKeys.Add(foreignKeyTable);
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
		// Token: 0x06000424 RID: 1060 RVA: 0x00011D64 File Offset: 0x0000FF64
		public override IDataReader GetSPParams(string spName)
		{
			if (this.dtParamSql == null)
			{
				QueryCommand cmd = new QueryCommand("SELECT SPECIFIC_NAME AS SPName, ORDINAL_POSITION AS OrdinalPosition, \r\n                                                PARAMETER_MODE AS ParamType, IS_RESULT AS IsResult, PARAMETER_NAME AS Name, \r\n                                                DATA_TYPE AS DataType, CHARACTER_MAXIMUM_LENGTH AS DataLength, REPLACE(PARAMETER_NAME, '@', '') \r\n                                                AS CleanName, PARAMETER_MODE as [mode], NUMERIC_PRECISION as NumericPrecision, NUMERIC_SCALE as NumericScale\r\n                                                FROM INFORMATION_SCHEMA.PARAMETERS", this.Name);
				this.dtParamSql = new DataTable();
				this.dtParamSql.Load(this.GetReader(cmd));
			}
			DataTable dataTable = new DataView(this.dtParamSql)
			{
				RowFilter = "SPName = '" + spName + "'",
				Sort = "OrdinalPosition"
			}.ToTable();
			return dataTable.CreateDataReader();
		}

		/// <summary>
		/// Gets the SP list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000425 RID: 1061 RVA: 0x00011DE4 File Offset: 0x0000FFE4
		public override string[] GetSPList()
		{
			QueryCommand cmd = new QueryCommand("/* GetSPList() */ SELECT SPECIFIC_NAME AS SPName, ROUTINE_DEFINITION AS SQL, CREATED AS CreatedOn, LAST_ALTERED AS ModifiedOn \r\n                                    FROM INFORMATION_SCHEMA.ROUTINES\r\n                                    WHERE ROUTINE_TYPE='PROCEDURE' AND SPECIFIC_NAME NOT LIKE 'sp_%diagram%'\r\n                                    ORDER BY SPName ASC", this.Name);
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
		// Token: 0x06000426 RID: 1062 RVA: 0x00011E74 File Offset: 0x00010074
		public override string[] GetViewNameList()
		{
			if (base.ViewNames == null || !base.CurrentConnectionStringIsDefault)
			{
				QueryCommand cmd = new QueryCommand("/* GetViewNameList() */ SELECT TABLE_CATALOG AS [Database], TABLE_SCHEMA AS Owner, TABLE_NAME AS Name, TABLE_TYPE\r\n                                        FROM INFORMATION_SCHEMA.TABLES\r\n                                        WHERE (TABLE_TYPE = 'VIEW') AND (TABLE_NAME <> N'sysdiagrams')", this.Name);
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
		// Token: 0x06000427 RID: 1063 RVA: 0x00011F70 File Offset: 0x00010170
		public override string[] GetTableNameList()
		{
			if (base.TableNames == null || !base.CurrentConnectionStringIsDefault)
			{
				QueryCommand queryCommand = new QueryCommand("select TABLE_NAME from INFORMATION_SCHEMA.TABLES where TABLE_TYPE = 'TABLE'", this.Name);
				queryCommand.CommandTimeout = 0;
				StringBuilder stringBuilder = new StringBuilder();
				using (IDataReader reader = this.GetReader(queryCommand))
				{
					while (reader.Read())
					{
						stringBuilder.Append(reader[0]);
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
				if (!base.CurrentConnectionStringIsDefault)
				{
					return array;
				}
				base.TableNames = array;
			}
			return base.TableNames;
		}

		/// <summary>
		/// Gets the primary key table names.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000428 RID: 1064 RVA: 0x00012040 File Offset: 0x00010240
		public override ArrayList GetPrimaryKeyTableNames(string tableName)
		{
			QueryCommand queryCommand = new QueryCommand("/* GetPrimaryKeyTableNames(" + tableName + ") */ SELECT KCU.TABLE_NAME AS TableName, KCU.COLUMN_NAME AS ColumnName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE TC.TABLE_NAME = @tblName", this.Name);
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
		// Token: 0x06000429 RID: 1065 RVA: 0x000120E8 File Offset: 0x000102E8
		public override TableSchema.Table[] GetPrimaryKeyTables(string tableName)
		{
			QueryCommand queryCommand = new QueryCommand("/* GetPrimaryKeyTables(" + tableName + ") */ SELECT KCU.TABLE_NAME AS TableName, KCU.COLUMN_NAME AS ColumnName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE TC.TABLE_NAME = @tblName", this.Name);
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
		// Token: 0x0600042A RID: 1066 RVA: 0x000121BC File Offset: 0x000103BC
		public override string GetForeignKeyTableName(string fkColumnName, string tableName)
		{
			QueryCommand queryCommand = new QueryCommand(string.Concat(new string[]
			{
				"/* GetForeignKeyTableName(",
				fkColumnName,
				",",
				tableName,
				") */ SELECT TC.TABLE_NAME AS TableName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC  ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE KCU.COLUMN_NAME=@columnName AND KCU.TABLE_NAME = @tblName"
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
		// Token: 0x0600042B RID: 1067 RVA: 0x00012230 File Offset: 0x00010430
		public override string GetForeignKeyTableName(string fkColumnName)
		{
			QueryCommand queryCommand = new QueryCommand("/* GetForeignKeyTableName(" + fkColumnName + ") */ SELECT KCU.TABLE_NAME as TableName\r\n                                            FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                            JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\n                                            ON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                            WHERE KCU.COLUMN_NAME=@columnName AND TC.CONSTRAINT_TYPE='PRIMARY KEY'", this.Name);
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
		// Token: 0x0600042C RID: 1068 RVA: 0x0001227C File Offset: 0x0001047C
		public override string[] GetForeignKeyTables(string tableName)
		{
			QueryCommand queryCommand = new QueryCommand("/* GetForeignKeyTables(" + tableName + ") */ SELECT KCU.COLUMN_NAME,TC.TABLE_NAME\r\n                    FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                    JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                    JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC  ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                    WHERE KCU.TABLE_NAME=@tblName", this.Name);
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
		// Token: 0x0600042D RID: 1069 RVA: 0x00012328 File Offset: 0x00010528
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
				return DbType.Decimal;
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
				return DbType.Byte;
			case "tinyint":
				return DbType.Int16;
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
		// Token: 0x0600042E RID: 1070 RVA: 0x00012564 File Offset: 0x00010764
		public override IDbCommand GetCommand(QueryCommand qry)
		{
			SqlCeCommand sqlCeCommand = new SqlCeCommand(qry.CommandSql);
			SqlCEProvider.AddParams(sqlCeCommand, qry);
			return sqlCeCommand;
		}

		/// <summary>
		/// Executes a transaction using the passed-commands
		/// </summary>
		/// <param name="commands">The commands.</param>
		// Token: 0x0600042F RID: 1071 RVA: 0x00012588 File Offset: 0x00010788
		public override void ExecuteTransaction(QueryCommandCollection commands)
		{
			if (commands.Count > 0)
			{
				using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
				{
					if (automaticConnectionScope.GetConnection<SqlCeConnection>().State == ConnectionState.Closed)
					{
						automaticConnectionScope.GetConnection<SqlCeConnection>().Open();
					}
					SqlCeTransaction sqlCeTransaction = automaticConnectionScope.GetConnection<SqlCeConnection>().BeginTransaction();
					foreach (QueryCommand queryCommand in commands)
					{
						if (queryCommand.CommandType == CommandType.Text)
						{
							queryCommand.CommandSql = "/* ExecuteTransaction() */ " + queryCommand.CommandSql;
						}
						SqlCeCommand sqlCeCommand = new SqlCeCommand(queryCommand.CommandSql, automaticConnectionScope.GetConnection<SqlCeConnection>(), sqlCeTransaction);
						sqlCeCommand.CommandType = queryCommand.CommandType;
						foreach (QueryParameter queryParameter in queryCommand.Parameters)
						{
							SqlCeParameter sqlCeParameter = new SqlCeParameter();
							sqlCeParameter.Value = queryParameter.ParameterValue;
							sqlCeParameter.ParameterName = queryParameter.ParameterName;
							sqlCeParameter.DbType = queryParameter.DataType;
							sqlCeCommand.Transaction = sqlCeTransaction;
							sqlCeCommand.Parameters.Add(sqlCeParameter);
						}
						try
						{
							sqlCeCommand.ExecuteNonQuery();
						}
						catch (SqlCeException ex)
						{
							sqlCeTransaction.Rollback();
							throw new Exception(ex.Message);
						}
					}
					sqlCeTransaction.Commit();
					return;
				}
			}
			throw new Exception("No commands present");
		}

		/// <summary>
		/// Gets the table name by primary key.
		/// </summary>
		/// <param name="pkName">Name of the pk.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000430 RID: 1072 RVA: 0x00012754 File Offset: 0x00010954
		public override string GetTableNameByPrimaryKey(string pkName, string providerName)
		{
			object obj = DataService.ExecuteScalar(new QueryCommand("/* GetTableNameByPrimaryKey(" + pkName + ") */ SELECT TC.TABLE_NAME as tableName \r\n                        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                        JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\n                        ON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME \r\n                        WHERE column_name=@columnName\r\n                        AND CONSTRAINT_TYPE='PRIMARY KEY'\r\n                        AND TC.TABLE_NAME NOT LIKE '%'+@mapSuffix\r\n                        AND KCU.ORDINAL_POSITION=1", providerName)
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
		// Token: 0x06000431 RID: 1073 RVA: 0x000127B9 File Offset: 0x000109B9
		protected override string GetDatabaseVersion(string providerName)
		{
			return "3.5";
		}

		/// <summary>
		/// Sets the parameter.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="parameter">The parameter.</param>
		// Token: 0x06000432 RID: 1074 RVA: 0x000127C0 File Offset: 0x000109C0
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
		// Token: 0x06000433 RID: 1075 RVA: 0x00012874 File Offset: 0x00010A74
		public override string GetParameterPrefix()
		{
			return "@";
		}

		/// <summary>
		/// Delimits the name of the db.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000434 RID: 1076 RVA: 0x0001287B File Offset: 0x00010A7B
		public override string DelimitDbName(string columnName)
		{
			if (!string.IsNullOrEmpty(columnName) && !columnName.StartsWith("[") && !columnName.EndsWith("]"))
			{
				return "[" + columnName + "]";
			}
			return string.Empty;
		}

		/// <summary>
		/// Gets the single record reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000435 RID: 1077 RVA: 0x000128B8 File Offset: 0x00010AB8
		public override IDataReader GetSingleRecordReader(QueryCommand qry)
		{
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			SqlCeCommand sqlCeCommand = new SqlCeCommand(qry.CommandSql);
			sqlCeCommand.CommandType = qry.CommandType;
			sqlCeCommand.CommandTimeout = 0;
			SqlCEProvider.AddParams(sqlCeCommand, qry);
			sqlCeCommand.Connection = (SqlCeConnection)automaticConnectionScope.Connection;
			if (automaticConnectionScope.IsUsingSharedConnection)
			{
				return sqlCeCommand.ExecuteReader();
			}
			return sqlCeCommand.ExecuteReader(CommandBehavior.SingleRow | CommandBehavior.CloseConnection);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001291A File Offset: 0x00010B1A
		public override ISqlGenerator GetSqlGenerator(SqlQuery sqlQuery)
		{
			return new SqlLiteGenerator(sqlQuery);
		}

		/// <summary>
		/// Creates a SELECT statement based on the Query object settings
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000437 RID: 1079 RVA: 0x00012924 File Offset: 0x00010B24
		public override string GetSelectSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			string value = "/* GetSelectSql(" + schema.Name + ") */ SELECT  ";
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			string text;
			if (qry.SelectList != null && qry.SelectList.Trim().Length >= 2)
			{
				text = qry.SelectList;
			}
			else
			{
				text = SqlCEProvider.GetQualifiedSelect(schema);
			}
			string text2 = DataProvider.BuildWhere(qry);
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
			else if (schema.PrimaryKey != null && (!qry.IsDistinct || text.Contains(schema.PrimaryKey.ColumnName)))
			{
				stringBuilder.Append(" ORDER BY " + OrderBy.Asc(schema.PrimaryKey.ColumnName).OrderString);
			}
			if (qry.PageIndex < 0)
			{
				stringBuilder2.Append(value);
				stringBuilder2.Append(text);
				stringBuilder2.Append(" FROM ");
				stringBuilder2.Append(schema.QualifiedName);
				stringBuilder2.Append(text2);
				stringBuilder2.Append(stringBuilder);
				stringBuilder2.Append(";");
			}
			else if (schema.PrimaryKey != null)
			{
				stringBuilder2.Append(string.Format("\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {5}\r\n\t\t\t\t\tSET @PageSize = {6}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n\t\t\t\t\t-- create a temp table to hold order ids\r\n\t\t\t\t\tDECLARE @TempTable TABLE (IndexId int identity, _keyID {7})\r\n\r\n\t\t\t\t\t-- insert the table ids and row numbers into the memory table\r\n\t\t\t\t\tINSERT INTO @TempTable\r\n\t\t\t\t\t(\r\n\t\t\t\t\t  _keyID\r\n\t\t\t\t\t)\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t\t{0}\r\n\t\t\t\t\tFROM\r\n\t\t\t\t\t\t[{1}]\r\n\t\t\t\t\t{3}\r\n\t\t\t\t\t{4}\r\n\r\n\t\t\t\t\t-- select only those rows belonging to the proper page\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t{2}\r\n\t\t\t\t\tFROM {1}\r\n\t\t\t\t\tINNER JOIN @TempTable t ON [{1}].[{0}] = t.[_keyID]\r\n\t\t\t\t\tWHERE t.IndexId BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)", new object[]
				{
					schema.PrimaryKey.ColumnName,
					schema.Name,
					text,
					text2,
					stringBuilder,
					qry.PageIndex,
					qry.PageSize,
					Utility.GetSqlDBType(schema.PrimaryKey.DataType)
				}));
				stringBuilder2.Append(";");
			}
			else
			{
				stringBuilder2.Append(string.Format("\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {4}\r\n\t\t\t\t\tSET @PageSize = {5}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n                    SELECT _indexID = IDENTITY(int, 1, 1), {1} INTO #temp FROM {0} WHERE 1 = 0\r\n                    INSERT INTO #temp ({1}) SELECT {1} FROM {0} {2} {3}\r\n\r\n                    SELECT * FROM #temp\r\n                    WHERE _indexID BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)\r\n\t\t\t\t\t\r\n                    --clean up\r\n                    DROP TABLE #temp\r\n                    ", new object[]
				{
					Utility.QualifyColumnName(schema.SchemaName, schema.Name, qry.Provider),
					SqlCEProvider.GetQualifiedSelect(schema),
					text2,
					stringBuilder,
					qry.PageIndex,
					qry.PageSize
				}));
				stringBuilder2.Append(";");
			}
			return stringBuilder2.ToString();
		}

		/// <summary>
		/// Gets the qualified select.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <returns></returns>
		// Token: 0x06000438 RID: 1080 RVA: 0x00012BB8 File Offset: 0x00010DB8
		protected static string GetQualifiedSelect(TableSchema.Table table)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (TableSchema.TableColumn tableColumn in table.Columns)
			{
				stringBuilder.AppendFormat(",[{0}].[{1}]", table.Name, tableColumn.ColumnName);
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
		// Token: 0x06000439 RID: 1081 RVA: 0x00012C40 File Offset: 0x00010E40
		public override string GetInsertSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			string text = "/* GetInsertSql(" + schema.Name + ") */ INSERT INTO " + schema.QualifiedName;
			string text2 = string.Empty;
			string text3 = string.Empty;
			bool flag = true;
			foreach (TableSchema.TableColumn tableColumn in schema.Columns)
			{
				string columnName = tableColumn.ColumnName;
				if (tableColumn.DataType != DbType.Guid || tableColumn.DefaultSetting == null || !(tableColumn.DefaultSetting == "DEFAULT"))
				{
					if (!tableColumn.AutoIncrement && !tableColumn.IsReadOnly)
					{
						if (!flag)
						{
							text2 += ",";
							text3 += ",";
						}
						flag = false;
						text2 += this.DelimitDbName(columnName);
						text3 += Utility.PrefixParameter(columnName, this);
					}
					if (tableColumn.IsPrimaryKey)
					{
						DbType dataType = tableColumn.DataType;
					}
				}
			}
			text = text + "(" + text2 + ") ";
			text = text + "VALUES(" + text3 + ");";
			return text;
		}

		/// <summary>
		/// Scripts the data.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600043A RID: 1082 RVA: 0x00012D80 File Offset: 0x00010F80
		public override string ScriptData(string tableName, string providerName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			StringBuilder stringBuilder5 = new StringBuilder();
			stringBuilder5.AppendLine("ALTER TABLE [" + tableName + "] NOCHECK CONSTRAINT ALL");
			stringBuilder5.AppendLine("GO");
			StringBuilder stringBuilder6 = new StringBuilder();
			stringBuilder6.AppendLine("ALTER TABLE [" + tableName + "] CHECK CONSTRAINT ALL");
			stringBuilder6.AppendLine("GO");
			stringBuilder2.Append("INSERT INTO [" + tableName + "] ");
			TableSchema.Table table = Query.BuildTableSchema(tableName, providerName);
			string columnName = table.Columns[table.Columns.Count - 1].ColumnName;
			foreach (TableSchema.TableColumn tableColumn in table.Columns)
			{
				stringBuilder.Append("[");
				stringBuilder.Append(tableColumn.ColumnName);
				stringBuilder.Append("]");
				if (!Utility.IsMatch(tableColumn.ColumnName, columnName))
				{
					stringBuilder.Append(", ");
				}
			}
			stringBuilder2.Append("(");
			stringBuilder2.Append(stringBuilder);
			stringBuilder2.AppendLine(")");
			IDataReader dataReader = new Query(table).ExecuteReader();
			while (dataReader.Read())
			{
				StringBuilder stringBuilder7 = new StringBuilder();
				stringBuilder7.Append(stringBuilder2);
				stringBuilder7.Append("VALUES(");
				foreach (TableSchema.TableColumn tableColumn2 in table.Columns)
				{
					object obj = dataReader[tableColumn2.ColumnName];
					if (obj != null && obj != DBNull.Value)
					{
						if (tableColumn2.DataType == DbType.Boolean)
						{
							bool flag = Convert.ToBoolean(obj);
							stringBuilder7.Append(flag ? "1" : " 0");
						}
						else if (tableColumn2.DataType == DbType.Byte || tableColumn2.DataType == DbType.Binary)
						{
							stringBuilder7.Append("0x");
							stringBuilder7.Append(Utility.ByteArrayToString((byte[])obj).ToUpper());
						}
						else if (tableColumn2.IsNumeric)
						{
							stringBuilder7.Append(obj);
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
				stringBuilder7.AppendLine(")");
				stringBuilder3.Append(stringBuilder7);
			}
			dataReader.Close();
			stringBuilder4.AppendLine(stringBuilder5.ToString());
			if (table.PrimaryKey != null && table.PrimaryKey.AutoIncrement)
			{
				stringBuilder4.AppendLine("SET IDENTITY_INSERT [" + tableName + "] ON ");
			}
			stringBuilder4.AppendLine("PRINT 'Begin inserting data in " + tableName + "'");
			stringBuilder4.Append(stringBuilder3);
			if (table.PrimaryKey != null && table.PrimaryKey.AutoIncrement)
			{
				stringBuilder4.AppendLine("SET IDENTITY_INSERT [" + tableName + "] OFF ");
			}
			stringBuilder4.AppendLine(stringBuilder6.ToString());
			return stringBuilder4.ToString();
		}

		// Token: 0x0400024B RID: 587
		private const string EXTENDED_PROPERTIES_ALL = "SELECT \r\n    t.name AS [TABLE_NAME], \r\n    c.name AS [COLUMN_NAME], \r\n    ep.name AS [EXTENDED_NAME],\r\n    value AS [EXTENDED_VALUE]\r\nFROM sys.extended_properties AS ep\r\nINNER JOIN sys.tables AS t ON ep.major_id = t.object_id \r\nLEFT JOIN sys.columns AS c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id\r\nWHERE class = 1 OR class = 3";

		// Token: 0x0400024C RID: 588
		private const string EXTENDED_PROPERTIES_COLUMNS_2000 = "SELECT \r\n    objname AS COLUMN_NAME,\r\n    [name] AS EXTENDED_NAME,\r\n    [value] AS EXTENDED_VALUE\r\nFROM fn_listextendedproperty (NULL, 'SCHEMA', '{0}', 'TABLE', '{1}', 'COLUMN', DEFAULT);";

		// Token: 0x0400024D RID: 589
		private const string EXTENDED_PROPERTIES_TABLES_2000 = "SELECT \r\n    objname AS TABLE_NAME,\r\n    [name] AS EXTENDED_NAME,\r\n    [value] AS EXTENDED_VALUE\r\nFROM fn_listextendedproperty (NULL, 'SCHEMA', '{0}', 'TABLE', default, NULL, NULL);";

		// Token: 0x0400024E RID: 590
		private const string FOREIGN_TABLE_LIST_ALL = "select c.CONSTRAINT_NAME as Constraint_Name, c.COLUMN_NAME as PK_Column, cr.COLUMN_NAME as FK_Column, cr.TABLE_NAME as FK_Table\r\nfrom INFORMATION_SCHEMA.TABLE_CONSTRAINTS fk \r\njoin INFORMATION_SCHEMA.KEY_COLUMN_USAGE c on c.CONSTRAINT_NAME = fk.CONSTRAINT_NAME\r\njoin INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS rc on rc.CONSTRAINT_NAME = fk.CONSTRAINT_NAME\r\njoin INFORMATION_SCHEMA.KEY_COLUMN_USAGE cr on cr.CONSTRAINT_NAME = rc.UNIQUE_CONSTRAINT_NAME \r\n\tand cr.ORDINAL_POSITION = c.ORDINAL_POSITION\r\nwhere fk.CONSTRAINT_TYPE = 'FOREIGN KEY'\r\norder by c.CONSTRAINT_NAME, c.ORDINAL_POSITION";

		// Token: 0x0400024F RID: 591
		private const string INDEX_SQL_ALL = "SELECT\r\n    KCU.TABLE_NAME as TableName,\r\n    KCU.COLUMN_NAME as ColumnName, \r\n    TC.CONSTRAINT_TYPE as ConstraintType \r\nFROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\nJOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\nON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME";

		// Token: 0x04000250 RID: 592
		private const string MANY_TO_MANY_CHECK_ALL = "SELECT \r\n    FK_Table = FK.TABLE_NAME, \r\n    FK_Column = CU.COLUMN_NAME, \r\n    PK_Table  = PK.TABLE_NAME, \r\n    PK_Column = PT.COLUMN_NAME, \r\n    Constraint_Name = C.CONSTRAINT_NAME\r\nFROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME\r\nINNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME\r\nINNER JOIN    \r\n(    \r\n    SELECT i1.TABLE_NAME, i2.COLUMN_NAME\r\n    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1\r\n    INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME\r\n    WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n)\r\nPT ON PT.TABLE_NAME = PK.TABLE_NAME\r\n\r\nWHERE FK.TABLE_NAME IN\r\n    (\r\n        SELECT tc.table_Name FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc\r\n        JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu ON tc.Constraint_name = kcu.Constraint_Name\r\n        JOIN \r\n        (\r\n            SELECT tc.Table_Name, kcu.Column_Name AS Column_Name FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc\r\n            JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu ON tc.Constraint_name = kcu.Constraint_Name\r\n            WHERE Constraint_Type = 'FOREIGN KEY'\r\n        ) \r\n        AS t ON t.Table_Name = tc.table_Name AND t.Column_Name = kcu.Column_Name\r\n        WHERE Constraint_Type = 'PRIMARY KEY'\r\n        GROUP BY tc.Constraint_Name, tc.Table_Name HAVING COUNT(*) > 1   \r\n    )";

		// Token: 0x04000251 RID: 593
		private const string MANY_TO_MANY_FOREIGN_MAP_ALL = "SELECT \r\n    FK_Table  = FK.TABLE_NAME,\r\n    FK_Column = CU.COLUMN_NAME,\r\n    PK_Table  = PK.TABLE_NAME,\r\n    PK_Column = PT.COLUMN_NAME, Constraint_Name = C.CONSTRAINT_NAME\r\nFROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C\r\nINNER JOIN \tINFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME\r\nINNER JOIN  INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME\r\nINNER JOIN  INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME\r\nINNER JOIN\t\r\n    (\r\n        SELECT i1.TABLE_NAME, i2.COLUMN_NAME\r\n        FROM  INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1\r\n        INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME\r\n        WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n    ) \r\nPT ON PT.TABLE_NAME = PK.TABLE_NAME";

		// Token: 0x04000252 RID: 594
		private const string PRIMARY_TABLE_LIST_ALL = "SELECT \r\n    TC.TABLE_NAME AS PK_TABLE,\r\n    KCU.TABLE_NAME AS FK_TABLE,\r\n    KCU.COLUMN_NAME AS FK_COLUMN\r\nFROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\nJOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\nJOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME";

		// Token: 0x04000253 RID: 595
		private const string SP_PARAM_SQL_ALL = "SELECT SPECIFIC_NAME AS SPName, ORDINAL_POSITION AS OrdinalPosition, \r\n                                                PARAMETER_MODE AS ParamType, IS_RESULT AS IsResult, PARAMETER_NAME AS Name, \r\n                                                DATA_TYPE AS DataType, CHARACTER_MAXIMUM_LENGTH AS DataLength, REPLACE(PARAMETER_NAME, '@', '') \r\n                                                AS CleanName, PARAMETER_MODE as [mode], NUMERIC_PRECISION as NumericPrecision, NUMERIC_SCALE as NumericScale\r\n                                                FROM INFORMATION_SCHEMA.PARAMETERS";

		// Token: 0x04000254 RID: 596
		private const string TABLE_COLUMN_SQL_ALL = "SELECT \r\n    'DataBase' AS [Database],\r\n    'dbo' AS Owner, \r\n    TABLE_NAME AS TableName, \r\n    COLUMN_NAME AS ColumnName, \r\n    ORDINAL_POSITION AS OrdinalPosition, \r\n    COLUMN_DEFAULT AS DefaultSetting, \r\n    IS_NULLABLE AS IsNullable, DATA_TYPE AS DataType, \r\n    CHARACTER_MAXIMUM_LENGTH AS MaxLength, \r\n    DATETIME_PRECISION AS DatePrecision,\r\n\tcase when AUTOINC_SEED is not null then 1 else 0 end AS IsIdentity,\r\n\t0 as IsComputed\r\nFROM  INFORMATION_SCHEMA.COLUMNS";

		// Token: 0x04000255 RID: 597
		private const string FOREIGN_TABLE_LIST = "SELECT KCU.COLUMN_NAME,TC.TABLE_NAME\r\n                    FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                    JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                    JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC  ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                    WHERE KCU.TABLE_NAME=@tblName";

		// Token: 0x04000256 RID: 598
		private const string GET_FOREIGN_KEY_SQL = "SELECT TC.TABLE_NAME AS TableName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC  ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE KCU.COLUMN_NAME=@columnName AND KCU.TABLE_NAME = @tblName";

		// Token: 0x04000257 RID: 599
		private const string GET_PRIMARY_KEY_SQL = "SELECT KCU.TABLE_NAME AS TableName, KCU.COLUMN_NAME AS ColumnName\r\n                                           FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                           JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS RC ON KCU.CONSTRAINT_NAME=RC.CONSTRAINT_NAME\r\n                                           JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC ON RC.UNIQUE_CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                           WHERE TC.TABLE_NAME = @tblName";

		// Token: 0x04000258 RID: 600
		private const string GET_TABLE_SQL = "SELECT KCU.TABLE_NAME as TableName\r\n                                            FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                                            JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\n                                            ON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME\r\n                                            WHERE KCU.COLUMN_NAME=@columnName AND TC.CONSTRAINT_TYPE='PRIMARY KEY'";

		// Token: 0x04000259 RID: 601
		private const string PAGING_SQL = "\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {5}\r\n\t\t\t\t\tSET @PageSize = {6}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n\t\t\t\t\t-- create a temp table to hold order ids\r\n\t\t\t\t\tDECLARE @TempTable TABLE (IndexId int identity, _keyID {7})\r\n\r\n\t\t\t\t\t-- insert the table ids and row numbers into the memory table\r\n\t\t\t\t\tINSERT INTO @TempTable\r\n\t\t\t\t\t(\r\n\t\t\t\t\t  _keyID\r\n\t\t\t\t\t)\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t\t{0}\r\n\t\t\t\t\tFROM\r\n\t\t\t\t\t\t[{1}]\r\n\t\t\t\t\t{3}\r\n\t\t\t\t\t{4}\r\n\r\n\t\t\t\t\t-- select only those rows belonging to the proper page\r\n\t\t\t\t\tSELECT \r\n\t\t\t\t\t{2}\r\n\t\t\t\t\tFROM {1}\r\n\t\t\t\t\tINNER JOIN @TempTable t ON [{1}].[{0}] = t.[_keyID]\r\n\t\t\t\t\tWHERE t.IndexId BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)";

		// Token: 0x0400025A RID: 602
		private const string PAGING_VIEW_SQL = "\t\t\t\t\t\r\n\t\t\t\t\tDECLARE @Page int\r\n\t\t\t\t\tDECLARE @PageSize int\r\n\r\n\t\t\t\t\tSET @Page = {4}\r\n\t\t\t\t\tSET @PageSize = {5}\r\n\r\n\t\t\t\t\tSET NOCOUNT ON\r\n\r\n                    SELECT _indexID = IDENTITY(int, 1, 1), {1} INTO #temp FROM {0} WHERE 1 = 0\r\n                    INSERT INTO #temp ({1}) SELECT {1} FROM {0} {2} {3}\r\n\r\n                    SELECT * FROM #temp\r\n                    WHERE _indexID BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)\r\n\t\t\t\t\t\r\n                    --clean up\r\n                    DROP TABLE #temp\r\n                    ";

		// Token: 0x0400025B RID: 603
		private const string SP_SQL = "SELECT SPECIFIC_NAME AS SPName, ROUTINE_DEFINITION AS SQL, CREATED AS CreatedOn, LAST_ALTERED AS ModifiedOn \r\n                                    FROM INFORMATION_SCHEMA.ROUTINES\r\n                                    WHERE ROUTINE_TYPE='PROCEDURE' AND SPECIFIC_NAME NOT LIKE 'sp_%diagram%'\r\n                                    ORDER BY SPName ASC";

		// Token: 0x0400025C RID: 604
		private const string TABLE_BY_PK = "SELECT TC.TABLE_NAME as tableName \r\n                        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KCU\r\n                        JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS TC\r\n                        ON KCU.CONSTRAINT_NAME=TC.CONSTRAINT_NAME \r\n                        WHERE column_name=@columnName\r\n                        AND CONSTRAINT_TYPE='PRIMARY KEY'\r\n                        AND TC.TABLE_NAME NOT LIKE '%'+@mapSuffix\r\n                        AND KCU.ORDINAL_POSITION=1";

		// Token: 0x0400025D RID: 605
		private const string TABLE_SQL = "SELECT TABLE_CATALOG AS [Database], TABLE_SCHEMA AS Owner, TABLE_NAME AS Name, TABLE_TYPE \r\n                                        FROM INFORMATION_SCHEMA.TABLES\r\n                                        WHERE (TABLE_TYPE = 'BASE TABLE') AND (TABLE_NAME <> N'sysdiagrams') AND (TABLE_NAME <> N'dtproperties')";

		// Token: 0x0400025E RID: 606
		private const string VIEW_SQL = "SELECT TABLE_CATALOG AS [Database], TABLE_SCHEMA AS Owner, TABLE_NAME AS Name, TABLE_TYPE\r\n                                        FROM INFORMATION_SCHEMA.TABLES\r\n                                        WHERE (TABLE_TYPE = 'VIEW') AND (TABLE_NAME <> N'sysdiagrams')";

		// Token: 0x0400025F RID: 607
		private static readonly DataSet dsColumns = new DataSet();

		// Token: 0x04000260 RID: 608
		private static readonly DataSet dsExtendedProperties = new DataSet();

		// Token: 0x04000261 RID: 609
		private static readonly DataSet dsFK = new DataSet();

		// Token: 0x04000262 RID: 610
		private static readonly DataSet dsIndex = new DataSet();

		// Token: 0x04000263 RID: 611
		private static readonly DataSet dsManyToManyCheck = new DataSet();

		// Token: 0x04000264 RID: 612
		private static readonly DataSet dsManyToManyMap = new DataSet();

		// Token: 0x04000265 RID: 613
		private static readonly DataSet dsPK = new DataSet();

		// Token: 0x04000266 RID: 614
		private DataTable dtParamSql;
	}
}
