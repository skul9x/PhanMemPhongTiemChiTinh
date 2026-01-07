using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Text;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// A Data Provider for SQLite. 
	///
	/// Loosely based on the MySQL data provider (by Larry Beall) with
	/// lots of consultation of the SqlDataProvider (no name attributed).
	///
	/// Started on 07/2007 - CodeForNothing
	///
	/// Release of Version 0.1 - 18/07/2007 - CodeForNothing
	/// Code complete (v0.3) - 23/07/2007 - CodeForNothing
	/// </summary>
	// Token: 0x02000078 RID: 120
	public class SQLiteDataProvider : DataProvider
	{
		/// <summary>
		/// Gets the type of the named provider.
		/// </summary>
		/// <value>The type of the named provider.</value>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x00020D5A File Offset: 0x0001EF5A
		public override string NamedProviderType
		{
			get
			{
				return "SQLiteDataProvider";
			}
		}

		/// <summary>
		/// Catalog of the current database. main by default.
		/// </summary>
		/// <value>The catalog.</value>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00020D61 File Offset: 0x0001EF61
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00020D69 File Offset: 0x0001EF69
		public string Catalog
		{
			get
			{
				return this._catalog;
			}
			set
			{
				this._catalog = value;
			}
		}

		/// <summary>
		/// Load and cache all foreign keys
		/// </summary>
		/// <value>All foreign keys.</value>
		/// <returns></returns>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00020D74 File Offset: 0x0001EF74
		private DataTable AllForeignKeys
		{
			get
			{
				using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
				{
					this._foreignkeys = sqliteConnection.GetSchema("FOREIGNKEYS");
				}
				return this._foreignkeys;
			}
		}

		/// <summary>
		/// Gets all columns.
		/// </summary>
		/// <value>All columns.</value>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00020DC0 File Offset: 0x0001EFC0
		private DataTable AllColumns
		{
			get
			{
				using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
				{
					this._columns = sqliteConnection.GetSchema("COLUMNS");
				}
				return this._columns;
			}
		}

		/// <summary>
		/// Force-reloads a provider's schema
		/// </summary>
		// Token: 0x060006AE RID: 1710 RVA: 0x00020E0C File Offset: 0x0001F00C
		public override void ReloadSchema()
		{
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060006AF RID: 1711 RVA: 0x00020E0E File Offset: 0x0001F00E
		public override DbConnection CreateConnection()
		{
			return this.CreateConnection(base.DefaultConnectionString);
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <param name="newConnectionString">The new connection string.</param>
		/// <returns></returns>
		// Token: 0x060006B0 RID: 1712 RVA: 0x00020E1C File Offset: 0x0001F01C
		public override DbConnection CreateConnection(string newConnectionString)
		{
			if (this._conn == null)
			{
				this._conn = new SQLiteConnection(newConnectionString);
			}
			if (this._conn.State != ConnectionState.Open)
			{
				this._conn.Open();
			}
			return this._conn;
		}

		/// <summary>
		/// Add the Query parameters to a SQLiteCommand command
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <param name="cmd">The CMD.</param>
		// Token: 0x060006B1 RID: 1713 RVA: 0x00020E54 File Offset: 0x0001F054
		private static void AddParams(QueryCommand qry, SQLiteCommand cmd)
		{
			if (qry.Parameters != null)
			{
				foreach (QueryParameter queryParameter in qry.Parameters)
				{
					SQLiteParameter sqliteParameter = new SQLiteParameter();
					sqliteParameter.DbType = queryParameter.DataType;
					sqliteParameter.ParameterName = queryParameter.ParameterName;
					sqliteParameter.Value = queryParameter.ParameterValue;
					cmd.Parameters.Add(sqliteParameter);
				}
			}
		}

		/// <summary>
		/// SQLite does not support Stored Procedures.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="parameter">The parameter.</param>
		// Token: 0x060006B2 RID: 1714 RVA: 0x00020EE0 File Offset: 0x0001F0E0
		public override void SetParameter(IDataReader dataReader, StoredProcedure.Parameter parameter)
		{
		}

		/// <summary>
		/// This is a simple question mark for SQLite.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060006B3 RID: 1715 RVA: 0x00020EE2 File Offset: 0x0001F0E2
		public override string GetParameterPrefix()
		{
			return "@";
		}

		/// <summary>
		/// The delimiters are the single quote
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060006B4 RID: 1716 RVA: 0x00020EE9 File Offset: 0x0001F0E9
		public override string DelimitDbName(string columnName)
		{
			if (!string.IsNullOrEmpty(columnName))
			{
				return "`" + columnName + "`";
			}
			return string.Empty;
		}

		/// <summary>
		/// Return a command from a Query.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060006B5 RID: 1717 RVA: 0x00020F0C File Offset: 0x0001F10C
		public override IDbCommand GetCommand(QueryCommand qry)
		{
			SQLiteCommand sqliteCommand = new SQLiteCommand(qry.CommandSql);
			SQLiteDataProvider.AddParams(qry, sqliteCommand);
			return sqliteCommand;
		}

		/// <summary>
		/// Return a IDataReader from a Query.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060006B6 RID: 1718 RVA: 0x00020F30 File Offset: 0x0001F130
		public override IDataReader GetReader(QueryCommand qry)
		{
			SQLiteConnection connection = (SQLiteConnection)this.CreateConnection();
			SQLiteCommand sqliteCommand = new SQLiteCommand(qry.CommandSql);
			sqliteCommand.CommandType = qry.CommandType;
			sqliteCommand.CommandTimeout = qry.CommandTimeout;
			SQLiteDataProvider.AddParams(qry, sqliteCommand);
			sqliteCommand.Connection = connection;
			return sqliteCommand.ExecuteReader();
		}

		/// <summary>
		/// Gets the single record reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060006B7 RID: 1719 RVA: 0x00020F81 File Offset: 0x0001F181
		public override IDataReader GetSingleRecordReader(QueryCommand qry)
		{
			return this.GetReader(qry);
		}

		/// <summary>
		/// Return a Dataset from a Query.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060006B8 RID: 1720 RVA: 0x00020F8C File Offset: 0x0001F18C
		public override DataSet GetDataSet(QueryCommand qry)
		{
			DataSet dataSet = new DataSet();
			SQLiteCommand sqliteCommand = new SQLiteCommand(qry.CommandSql);
			sqliteCommand.CommandType = qry.CommandType;
			sqliteCommand.CommandTimeout = qry.CommandTimeout;
			SQLiteDataProvider.AddParams(qry, sqliteCommand);
			SQLiteDataAdapter sqliteDataAdapter = new SQLiteDataAdapter(sqliteCommand);
			DataSet result;
			using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
			{
				sqliteCommand.Connection = sqliteConnection;
				sqliteDataAdapter.Fill(dataSet);
				sqliteCommand.Dispose();
				sqliteDataAdapter.Dispose();
				result = dataSet;
			}
			return result;
		}

		/// <summary>
		/// Return a scalar from a Query.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060006B9 RID: 1721 RVA: 0x0002101C File Offset: 0x0001F21C
		public override object ExecuteScalar(QueryCommand qry)
		{
			object result;
			using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
			{
				SQLiteCommand sqliteCommand = new SQLiteCommand(qry.CommandSql);
				sqliteCommand.CommandType = qry.CommandType;
				sqliteCommand.CommandTimeout = qry.CommandTimeout;
				SQLiteDataProvider.AddParams(qry, sqliteCommand);
				sqliteCommand.Connection = sqliteConnection;
				object obj = sqliteCommand.ExecuteScalar();
				result = obj;
			}
			return result;
		}

		/// <summary>
		/// Runs a Query and returns the number of rows affected.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060006BA RID: 1722 RVA: 0x00021090 File Offset: 0x0001F290
		public override int ExecuteQuery(QueryCommand qry)
		{
			int result;
			using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
			{
				SQLiteCommand sqliteCommand = new SQLiteCommand(qry.CommandSql);
				sqliteCommand.CommandType = qry.CommandType;
				sqliteCommand.CommandTimeout = qry.CommandTimeout;
				SQLiteDataProvider.AddParams(qry, sqliteCommand);
				sqliteCommand.Connection = sqliteConnection;
				int num = sqliteCommand.ExecuteNonQuery();
				result = num;
			}
			return result;
		}

		/// <summary>
		/// Returns the complete schemma of a table.
		/// In this version it assumes that a primary key of type integer is autoincrementable.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="tableType">Type of the table.</param>
		/// <returns></returns>
		// Token: 0x060006BB RID: 1723 RVA: 0x00021104 File Offset: 0x0001F304
		public override TableSchema.Table GetTableSchema(string tableName, TableType tableType)
		{
			TableSchema.Table table = new TableSchema.Table(tableName, tableType, this);
			table.Name = tableName;
			table.Columns = new TableSchema.TableColumnCollection();
			table.ForeignKeys = new TableSchema.ForeignKeyTableCollection();
			table.SchemaName = this.Catalog;
			DataTable allColumns = this.AllColumns;
			DataTable allForeignKeys = this.AllForeignKeys;
			foreach (DataRow dataRow in allColumns.Select(string.Format("TABLE_NAME = '{0}'", tableName)))
			{
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = dataRow["COLUMN_NAME"].ToString();
				tableColumn.IsPrimaryKey = Convert.ToBoolean(dataRow["PRIMARY_KEY"]);
				tableColumn.IsForeignKey = (allForeignKeys.Select(string.Format("TABLE_NAME = '{0}' AND FKEY_FROM_COLUMN = '{1}'", tableName, tableColumn.ColumnName)).Length > 0);
				tableColumn.DataType = this.GetDbType(dataRow["DATA_TYPE"].ToString());
				if (tableColumn.DataType == DbType.Guid || tableColumn.DataType == DbType.DateTime)
				{
					tableColumn.MaxLength = ((tableColumn.DataType == DbType.Guid) ? 64 : 48);
				}
				else
				{
					tableColumn.MaxLength = Convert.ToInt32(dataRow["CHARACTER_MAXIMUM_LENGTH"]);
				}
				tableColumn.AutoIncrement = (Convert.ToBoolean(dataRow["PRIMARY_KEY"]) && this.GetDbType(dataRow["DATA_TYPE"].ToString()) == DbType.Int64);
				tableColumn.IsNullable = Convert.ToBoolean(dataRow["IS_NULLABLE"]);
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
			}
			foreach (DataRow dataRow2 in allForeignKeys.Select(string.Format("FKEY_TO_TABLE = '{0}'", tableName)))
			{
				TableSchema.TableColumn column = table.Columns.GetColumn(dataRow2["FKEY_TO_COLUMN"].ToString());
				if (!column.IsForeignKey)
				{
					TableSchema.PrimaryKeyTable primaryKeyTable = new TableSchema.PrimaryKeyTable(this);
					primaryKeyTable.ColumnName = dataRow2["FKEY_FROM_COLUMN"].ToString();
					primaryKeyTable.TableName = dataRow2["TABLE_NAME"].ToString();
					table.PrimaryKeyTables.Add(primaryKeyTable);
				}
			}
			foreach (DataRow dataRow3 in allForeignKeys.Select(string.Format("TABLE_NAME = '{0}'", tableName)))
			{
				TableSchema.ForeignKeyTable foreignKeyTable = new TableSchema.ForeignKeyTable(this);
				foreignKeyTable.ColumnName = dataRow3["FKEY_FROM_COLUMN"].ToString();
				foreignKeyTable.TableName = dataRow3["FKEY_TO_TABLE"].ToString();
				table.ForeignKeys.Add(foreignKeyTable);
			}
			if (table.Columns.Count > 0)
			{
				return table;
			}
			return null;
		}

		/// <summary>
		/// Simple type conversion.
		/// </summary>
		/// <param name="sqliteType">Type of the sqlite.</param>
		/// <returns></returns>
		// Token: 0x060006BC RID: 1724 RVA: 0x000213C4 File Offset: 0x0001F5C4
		public override DbType GetDbType(string sqliteType)
		{
			string key;
			switch (key = sqliteType.ToLowerInvariant())
			{
			case "text":
			case "char":
			case "nchar":
			case "varchar":
			case "nvarchar":
				return DbType.String;
			case "boolean":
			case "bit":
				return DbType.Boolean;
			case "bigint":
			case "int":
			case "integer":
				return DbType.Int64;
			case "real":
			case "numeric":
			case "double":
			case "single":
			case "float":
				return DbType.Single;
			case "smallint":
				return DbType.Int16;
			case "date":
			case "time":
			case "datetime":
			case "smalldatetime":
			case "timestamp":
				return DbType.DateTime;
			case "binary":
			case "blob":
			case "image":
				return DbType.Binary;
			case "guid":
				return DbType.Guid;
			}
			return DbType.String;
		}

		/// <summary>
		/// Type conversion to .NET types.
		/// </summary>
		/// <param name="sqliteType">Type of the sqlite.</param>
		/// <returns></returns>
		// Token: 0x060006BD RID: 1725 RVA: 0x000215CC File Offset: 0x0001F7CC
		public Type GetType(string sqliteType)
		{
			if (this._types == null)
			{
				using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
				{
					this._types = sqliteConnection.GetSchema("DATATYPES");
				}
			}
			DataRow[] array = this._types.Select(string.Format("Typename = '{0}'", sqliteType));
			if (array.Length == 1)
			{
				return Type.GetType(array[0][5].ToString());
			}
			throw new ArgumentOutOfRangeException("sqliteType", sqliteType, "Invalid SQLite type.");
		}

		/// <summary>
		/// Returns an empty array as SQLite does not support stored procedures.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060006BE RID: 1726 RVA: 0x0002165C File Offset: 0x0001F85C
		public override string[] GetSPList()
		{
			return new string[0];
		}

		/// <summary>
		/// Returns null as SQLite does not support stored procedures.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		/// <returns></returns>
		// Token: 0x060006BF RID: 1727 RVA: 0x00021664 File Offset: 0x0001F864
		public override IDataReader GetSPParams(string spName)
		{
			return null;
		}

		/// <summary>
		/// Returns a sorted array with all the table names in the database.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060006C0 RID: 1728 RVA: 0x00021668 File Offset: 0x0001F868
		public override string[] GetTableNameList()
		{
			string[] result;
			using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
			{
				using (SQLiteCommand sqliteCommand = new SQLiteCommand("select tbl_name from SQLITE_MASTER where type = 'table' ORDER BY tbl_name", sqliteConnection))
				{
					using (IDataReader dataReader = sqliteCommand.ExecuteReader())
					{
						List<string> list = new List<string>();
						while (dataReader.Read())
						{
							list.Add(dataReader[0].ToString());
						}
						result = list.ToArray();
					}
				}
			}
			return result;
		}

		/// <summary>
		/// Return a list with all the primary keys of the table and the tables that reference it.
		/// For example, and using the pubs database:
		/// GetPrimaryKeyTableNames("authors") returns:
		/// TableName   ColumnName
		/// -----------------------
		/// titleauthor	au_id
		/// GetPrimaryKeyTableNames("publishers") returns:
		/// TableName   ColumnName
		/// -----------------------
		/// pub_info	pub_id
		/// titles	    pub_id
		/// employee	pub_id
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060006C1 RID: 1729 RVA: 0x00021708 File Offset: 0x0001F908
		public override ArrayList GetPrimaryKeyTableNames(string tableName)
		{
			ArrayList arrayList = new ArrayList();
			DataTable allForeignKeys = this.AllForeignKeys;
			DataRow[] array = allForeignKeys.Select(string.Format("FKEY_TO_TABLE = '{0}'", tableName));
			foreach (DataRow dataRow in array)
			{
				arrayList.Add(new string[]
				{
					dataRow[5].ToString(),
					dataRow[9].ToString()
				});
			}
			return arrayList;
		}

		/// <summary>
		/// Return a list with all the primary keys of the table and the tables that reference it.
		/// See the other overload for a detailed explanation.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060006C2 RID: 1730 RVA: 0x00021784 File Offset: 0x0001F984
		public override TableSchema.Table[] GetPrimaryKeyTables(string tableName)
		{
			ArrayList primaryKeyTableNames = this.GetPrimaryKeyTableNames(tableName);
			if (primaryKeyTableNames.Count > 0)
			{
				TableSchema.Table[] array = new TableSchema.Table[primaryKeyTableNames.Count];
				for (int i = 0; i < primaryKeyTableNames.Count; i++)
				{
					string[] array2 = (string[])primaryKeyTableNames[i];
					array[i] = DataService.GetSchema(array2[0], this.Name, TableType.Table);
				}
				return array;
			}
			return null;
		}

		/// <summary>
		/// Return the name of the referenced table of fkColumnName in table tableName.
		/// Example using the pubs database:
		/// fkColumnName = au_id
		/// tableName = titleauthor
		/// returns: authors
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060006C3 RID: 1731 RVA: 0x000217E4 File Offset: 0x0001F9E4
		public override string GetForeignKeyTableName(string fkColumnName, string tableName)
		{
			DataTable allForeignKeys = this.AllForeignKeys;
			DataRow[] array = allForeignKeys.Select(string.Format("TABLE_NAME = '{0}' AND FKEY_FROM_COLUMN = '{1}'", tableName, fkColumnName));
			if (array.Length == 0)
			{
				return string.Empty;
			}
			return array[0][13].ToString();
		}

		/// <summary>
		/// Returns the first table that contains a primary key called fkColumnName.
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <returns></returns>
		// Token: 0x060006C4 RID: 1732 RVA: 0x00021828 File Offset: 0x0001FA28
		public override string GetForeignKeyTableName(string fkColumnName)
		{
			DataTable allColumns = this.AllColumns;
			DataRow[] array = allColumns.Select(string.Format("COLUMN_NAME = '{0}' AND PRIMARY_KEY = True", fkColumnName));
			if (array.Length == 0)
			{
				return string.Empty;
			}
			return array[0][2].ToString();
		}

		/// <summary>
		/// Execute all commands within a single transaction.
		/// </summary>
		/// <param name="commands">The commands.</param>
		// Token: 0x060006C5 RID: 1733 RVA: 0x00021868 File Offset: 0x0001FA68
		public override void ExecuteTransaction(QueryCommandCollection commands)
		{
			if (commands.Count > 0)
			{
				SQLiteCommand sqliteCommand = null;
				using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
				{
					SQLiteTransaction sqliteTransaction = sqliteConnection.BeginTransaction();
					foreach (QueryCommand queryCommand in commands)
					{
						sqliteCommand = new SQLiteCommand(queryCommand.CommandSql, sqliteConnection);
						sqliteCommand.CommandType = queryCommand.CommandType;
						try
						{
							SQLiteDataProvider.AddParams(queryCommand, sqliteCommand);
							sqliteCommand.ExecuteNonQuery();
						}
						catch (SQLiteException)
						{
							sqliteTransaction.Rollback();
							sqliteCommand.Dispose();
							throw;
						}
					}
					sqliteTransaction.Commit();
					if (sqliteCommand != null)
					{
						sqliteCommand.Dispose();
					}
					return;
				}
			}
			throw new Exception("No commands present");
		}

		/// <summary>
		/// This is a copy and adaptation from the SQL Server provider and it
		/// needs more work as it does NOT support auto incrementing columns.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060006C6 RID: 1734 RVA: 0x00021948 File Offset: 0x0001FB48
		public override string ScriptData(string tableName, string providerName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (CodeService.ShouldGenerate(tableName, providerName))
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				StringBuilder stringBuilder3 = new StringBuilder();
				StringBuilder stringBuilder4 = new StringBuilder();
				stringBuilder3.Append("INSERT INTO [" + tableName + "] ");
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
				IDataReader dataReader = new Query(table).ExecuteReader();
				while (dataReader.Read())
				{
					StringBuilder stringBuilder5 = new StringBuilder();
					stringBuilder5.Append(stringBuilder3);
					stringBuilder5.Append("VALUES(");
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
									stringBuilder5.Append(flag ? "1" : " 0");
								}
								else if (tableColumn2.DataType == DbType.Byte)
								{
									stringBuilder5.Append(obj);
								}
								else if (tableColumn2.DataType == DbType.Binary)
								{
									stringBuilder5.Append("0x");
									stringBuilder5.Append(Utility.ByteArrayToString((byte[])obj).ToUpper());
								}
								else if (tableColumn2.IsNumeric)
								{
									stringBuilder5.Append(obj);
								}
								else if (tableColumn2.IsDateTime)
								{
									DateTime dateTime = DateTime.Parse(obj.ToString());
									stringBuilder5.Append("'");
									stringBuilder5.Append(dateTime.ToString("yyyy-MM-dd HH:mm:ss"));
									stringBuilder5.Append("'");
								}
								else
								{
									stringBuilder5.Append("'");
									stringBuilder5.Append(obj.ToString().Replace("'", "''"));
									stringBuilder5.Append("'");
								}
							}
							else
							{
								stringBuilder5.Append("NULL");
							}
							if (!Utility.IsMatch(tableColumn2.ColumnName, columnName))
							{
								stringBuilder5.Append(", ");
							}
						}
					}
					stringBuilder5.AppendLine(");");
					stringBuilder4.Append(stringBuilder5);
				}
				dataReader.Close();
				stringBuilder.AppendLine("-- Begin inserting data in " + tableName);
				stringBuilder.Append(stringBuilder4);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Gets the db command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060006C7 RID: 1735 RVA: 0x00021CA4 File Offset: 0x0001FEA4
		public override DbCommand GetDbCommand(QueryCommand qry)
		{
			SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection();
			DbCommand dbCommand = sqliteConnection.CreateCommand();
			dbCommand.CommandText = qry.CommandSql;
			dbCommand.CommandType = qry.CommandType;
			foreach (QueryParameter queryParameter in qry.Parameters)
			{
				int index = dbCommand.Parameters.Add(new SQLiteParameter(queryParameter.ParameterName));
				dbCommand.Parameters[index].Direction = queryParameter.Mode;
				dbCommand.Parameters[index].Size = queryParameter.Size;
				dbCommand.Parameters[index].Value = queryParameter.ParameterValue;
			}
			return dbCommand;
		}

		/// <summary>
		/// Returns the names of all the views in the database sorted by name.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060006C8 RID: 1736 RVA: 0x00021D7C File Offset: 0x0001FF7C
		public override string[] GetViewNameList()
		{
			DataTable schema;
			using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
			{
				schema = sqliteConnection.GetSchema("VIEWS");
			}
			string[] array = new string[schema.Rows.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = schema.Rows[i]["TABLE_NAME"].ToString();
			}
			Array.Sort<string>(array);
			return array;
		}

		/// <summary>
		/// Return a dataset for a query
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060006C9 RID: 1737 RVA: 0x00021E04 File Offset: 0x00020004
		public override T GetDataSet<T>(QueryCommand qry)
		{
			T t = Activator.CreateInstance<T>();
			SQLiteCommand sqliteCommand = new SQLiteCommand(qry.CommandSql);
			sqliteCommand.CommandType = qry.CommandType;
			sqliteCommand.CommandTimeout = qry.CommandTimeout;
			SQLiteDataAdapter sqliteDataAdapter = new SQLiteDataAdapter(sqliteCommand);
			DataProvider.AddTableMappings(sqliteDataAdapter, t);
			T result;
			using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
			{
				sqliteCommand.Connection = sqliteConnection;
				SQLiteDataProvider.AddParams(qry, sqliteCommand);
				sqliteDataAdapter.Fill(t);
				sqliteCommand.Dispose();
				sqliteDataAdapter.Dispose();
				result = t;
			}
			return result;
		}

		/// <summary>
		/// Private helper to create a parameter table for returning
		/// from the GetSPParams method.
		/// There is no standard way to get parameters from MySQL
		/// stored procedures.  We have to do a string level parse to
		/// hack out the parameters.  Unfortunately this does not give
		/// us an IDataReader interface to return from teh GetSPParams
		/// method.  Inorder to provide this interface return we build
		/// a datatable with the SP Params and returna DataTableReader.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060006CA RID: 1738 RVA: 0x00021EA4 File Offset: 0x000200A4
		internal static DataTable CreateParameterTable()
		{
			DataTable dataTable = new DataTable("parameters");
			DataColumn column = new DataColumn("Name", typeof(string));
			dataTable.Columns.Add(column);
			column = new DataColumn("DataType", typeof(string));
			dataTable.Columns.Add(column);
			column = new DataColumn("Mode", typeof(string));
			dataTable.Columns.Add(column);
			dataTable.AcceptChanges();
			return dataTable;
		}

		/// <summary>
		/// Return the tables that have a key referencing this table.
		/// For example:
		/// tableName = employee
		/// returns: { "publishers", "jobs" }
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060006CB RID: 1739 RVA: 0x00021F28 File Offset: 0x00020128
		public override string[] GetForeignKeyTables(string tableName)
		{
			DataTable allForeignKeys = this.AllForeignKeys;
			DataRow[] array = allForeignKeys.Select(string.Format("TABLE_NAME = '{0}'", tableName));
			if (array.Length == 0)
			{
				return new string[]
				{
					string.Empty
				};
			}
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = array[i][13].ToString();
			}
			return array2;
		}

		/// <summary>
		/// Returns the first table with a primary key column named pkName
		/// </summary>
		/// <param name="pkName">Name of the pk.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060006CC RID: 1740 RVA: 0x00021F94 File Offset: 0x00020194
		public override string GetTableNameByPrimaryKey(string pkName, string providerName)
		{
			DataTable schema;
			DataTable schema2;
			using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
			{
				schema = sqliteConnection.GetSchema("INDEXCOLUMNS");
				schema2 = sqliteConnection.GetSchema("INDEXES");
			}
			DataRow[] array = schema.Select(string.Format("COLUMN_NAME = '{0}'", pkName));
			if (array.Length == 0)
			{
				return string.Empty;
			}
			DataRow[] array2 = schema2.Select(string.Format("PRIMARY_KEY = True AND INDEX_NAME = '{0}'", array[0][8]));
			if (array2.Length == 0)
			{
				return string.Empty;
			}
			return array2[0][2].ToString();
		}

		/// <summary>
		/// Gets the database version.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060006CD RID: 1741 RVA: 0x00022034 File Offset: 0x00020234
		protected override string GetDatabaseVersion(string providerName)
		{
			string result;
			using (SQLiteConnection sqliteConnection = (SQLiteConnection)this.CreateConnection())
			{
				try
				{
					result = sqliteConnection.ServerVersion;
				}
				catch
				{
					result = "UNKNOWN";
				}
			}
			return result;
		}

		/// <summary>
		/// Helper method to build out the limit string of a given query.
		/// </summary>
		/// <param name="qry">Query to build the limit string from.</param>
		/// <returns></returns>
		// Token: 0x060006CE RID: 1742 RVA: 0x00022088 File Offset: 0x00020288
		private string GetLimit(Query qry)
		{
			string text = string.Empty;
			if (qry.PageIndex == -1)
			{
				if (qry.Top == "100 PERCENT" || string.IsNullOrEmpty(qry.Top))
				{
					return text;
				}
				if (qry.Top.Contains("%") || qry.Top.ToLower().Contains("percent"))
				{
					text = qry.Top.ToLower().Replace("%", string.Empty).Replace("percent", string.Empty).Trim();
					try
					{
						decimal d = Convert.ToDecimal(text) / 100m;
						int recordCount = this.GetRecordCount(qry);
						return " LIMIT " + Convert.ToString((int)(recordCount * d));
					}
					catch
					{
						return string.Empty;
					}
				}
				text = " LIMIT " + qry.Top;
			}
			else
			{
				int num = (qry.PageIndex - 1) * qry.PageSize;
				text = string.Format(" LIMIT {0},{1} ", num, qry.PageSize);
			}
			return text;
		}

		/// <summary>
		/// Creates a SELECT statement based on the Query object settings
		/// </summary>
		/// <returns></returns>
		// Token: 0x060006CF RID: 1743 RVA: 0x000221B8 File Offset: 0x000203B8
		public override string GetSelectSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			string str = "SELECT ";
			str += (qry.IsDistinct ? "DISTINCT " : string.Empty);
			string text = string.Empty;
			str += qry.SelectList;
			str += string.Format(" FROM {0}.`{1}`", this.Catalog, schema.Name);
			string str2 = SQLiteDataProvider.BuildWhereSQLite(qry);
			if (qry.OrderByCollection.Count > 0)
			{
				text += " ORDER BY ";
				for (int i = 0; i < qry.OrderByCollection.Count; i++)
				{
					string orderString = qry.OrderByCollection[i].OrderString;
					if (!string.IsNullOrEmpty(orderString))
					{
						text += orderString;
						if (i + 1 != qry.OrderByCollection.Count)
						{
							text += ", ";
						}
					}
				}
				text = text.Replace("[", string.Empty);
				text = text.Replace("]", string.Empty);
			}
			string limit = this.GetLimit(qry);
			string str3 = str + str2 + text + limit;
			return str3 + ";";
		}

		/// <summary>
		/// This method is a copy of the static BuildWhere. I am not using BuildWhere because
		/// SQLite apparently does not support named parameters (as in ?AU_NAME), only positional
		/// parameters.
		/// </summary>
		/// <param name="qry"></param>
		/// <returns></returns>
		// Token: 0x060006D0 RID: 1744 RVA: 0x000222E4 File Offset: 0x000204E4
		private static string BuildWhereSQLite(Query qry)
		{
			string text = string.Empty;
			string str = " WHERE ";
			bool flag = true;
			foreach (Where where in qry.Wheres)
			{
				str = (flag ? " WHERE " : (" " + Enum.GetName(typeof(Where.WhereCondition), where.Condition) + " "));
				text = text + str + Utility.QualifyColumnName(where.TableName, where.ColumnName, qry.Provider) + Where.GetComparisonOperator(where.Comparison);
				if (where.ParameterValue != DBNull.Value && where.ParameterValue != null)
				{
					text += "?";
				}
				else
				{
					text += " NULL";
				}
				flag = false;
			}
			foreach (BetweenAnd betweenAnd in qry.Betweens)
			{
				if (qry.Wheres.Count == 0 && flag)
				{
					str = " WHERE ";
				}
				else
				{
					str = (flag ? " WHERE " : (" " + Enum.GetName(typeof(Where.WhereCondition), betweenAnd.Condition) + " "));
				}
				text = text + str + Utility.QualifyColumnName(betweenAnd.TableName, betweenAnd.ColumnName, qry.Provider) + " BETWEEN  ?  AND  ? ";
				flag = false;
			}
			for (int i = qry.Wheres.Count - 1; i >= 0; i--)
			{
				if (qry.Wheres[i].ParameterValue == DBNull.Value)
				{
					qry.Wheres.RemoveAt(i);
				}
			}
			if (qry.InList != null && qry.InList.Length > 0)
			{
				if (flag)
				{
					text += str;
				}
				else
				{
					text += " AND ";
				}
				text = text + qry.Provider.DelimitDbName(qry.InColumn) + " IN (";
				bool flag2 = true;
				for (int j = 1; j <= qry.InList.Length; j++)
				{
					if (!flag2)
					{
						text += ", ";
					}
					flag2 = false;
					text += "?";
				}
				text += ")";
			}
			return text;
		}

		/// <summary>
		/// Loops the TableColums[] array for the object, creating a SQL string
		/// for use as an INSERT statement
		/// </summary>
		/// <returns></returns>
		// Token: 0x060006D1 RID: 1745 RVA: 0x00022560 File Offset: 0x00020760
		public override string GetInsertSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			string text = "INSERT INTO `" + schema.Name + "`";
			string text2 = string.Empty;
			string text3 = string.Empty;
			foreach (TableSchema.TableColumn tableColumn in schema.Columns)
			{
				if (!tableColumn.AutoIncrement && !tableColumn.IsReadOnly)
				{
					text2 = text2 + tableColumn.ColumnName + ",";
					text3 += "?,";
				}
			}
			text2 = text2.Remove(text2.Length - 1, 1);
			text3 = text3.Remove(text3.Length - 1, 1);
			text = text + "(" + text2 + ") ";
			text = text + "VALUES(" + text3 + ");";
			text += " SELECT LAST_INSERT_ROWID() as newID";
			return text;
		}

		/// <summary>
		/// This method is a copy of the static GetDeleteSql that uses BuildWhereSQLite.
		/// </summary>
		/// <param name="qry"></param>
		/// <returns></returns>
		// Token: 0x060006D2 RID: 1746 RVA: 0x0002265C File Offset: 0x0002085C
		public static string GetDeleteSqlite(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			string text = "DELETE FROM " + schema.QualifiedName;
			if (qry.Wheres.Count == 0)
			{
				TableSchema.TableColumn[] primaryKeys = schema.PrimaryKeys;
				for (int i = 0; i < primaryKeys.Length; i++)
				{
					text = text + " WHERE " + Utility.MakeParameterAssignment(primaryKeys[i].ColumnName, primaryKeys[i].ColumnName, qry.Provider);
					if (i + 1 != primaryKeys.Length)
					{
						text += " AND ";
					}
				}
			}
			else
			{
				text += SQLiteDataProvider.BuildWhereSQLite(qry);
			}
			return text;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000226EE File Offset: 0x000208EE
		public override ISqlGenerator GetSqlGenerator(SqlQuery sqlQuery)
		{
			return new SqlLiteGenerator(sqlQuery);
		}

		// Token: 0x04000302 RID: 770
		private string _catalog = "main";

		// Token: 0x04000303 RID: 771
		private DataTable _columns;

		// Token: 0x04000304 RID: 772
		private SQLiteConnection _conn;

		// Token: 0x04000305 RID: 773
		private DataTable _foreignkeys;

		// Token: 0x04000306 RID: 774
		private DataTable _types;
	}
}
