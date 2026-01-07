using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Text;
using MySql.Data.MySqlClient;

namespace SubSonic
{
	/// <summary>
	/// A Data Provider for MySQL. You can thank Larry Beall for his work here.
	/// </summary>
	// Token: 0x02000004 RID: 4
	public class MySqlDataProvider : DataProvider
	{
		/// <summary>
		/// Gets the type of the named provider.
		/// </summary>
		/// <value>The type of the named provider.</value>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003AB4 File Offset: 0x00001CB4
		public override string NamedProviderType
		{
			get
			{
				return "MySqlDataProvider";
			}
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000A8 RID: 168 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override DbConnection CreateConnection()
		{
			return this.CreateConnection(base.DefaultConnectionString);
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <param name="newConnectionString">The new connection string.</param>
		/// <returns></returns>
		// Token: 0x060000A9 RID: 169 RVA: 0x00003ACC File Offset: 0x00001CCC
		public override DbConnection CreateConnection(string newConnectionString)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(newConnectionString);
			mySqlConnection.Open();
			return mySqlConnection;
		}

		/// <summary>
		/// Reloads the cached schema
		/// </summary>
		// Token: 0x060000AA RID: 170 RVA: 0x00003AE7 File Offset: 0x00001CE7
		public override void ReloadSchema()
		{
		}

		/// <summary>
		/// Adds the params.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <param name="qry">The qry.</param>
		// Token: 0x060000AB RID: 171 RVA: 0x00003AEC File Offset: 0x00001CEC
		private static void AddParams(MySqlCommand cmd, QueryCommand qry)
		{
			if (qry.Parameters != null)
			{
				foreach (QueryParameter queryParameter in qry.Parameters)
				{
					MySqlParameter mySqlParameter = new MySqlParameter();
					mySqlParameter.DbType = queryParameter.DataType;
					mySqlParameter.ParameterName = queryParameter.ParameterName.Replace('@', '?');
					mySqlParameter.Value = queryParameter.ParameterValue;
					if (qry.CommandType == CommandType.StoredProcedure)
					{
						switch (queryParameter.Mode)
						{
						case ParameterDirection.Input:
							mySqlParameter.Direction = ParameterDirection.Input;
							break;
						case ParameterDirection.Output:
							mySqlParameter.Direction = ParameterDirection.Output;
							break;
						case ParameterDirection.InputOutput:
							mySqlParameter.Direction = ParameterDirection.InputOutput;
							break;
						case ParameterDirection.ReturnValue:
							mySqlParameter.Direction = ParameterDirection.ReturnValue;
							break;
						}
					}
					cmd.Parameters.Add(mySqlParameter);
				}
			}
		}

		/// <summary>
		/// Checkouts the output params.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <param name="qry">The qry.</param>
		// Token: 0x060000AC RID: 172 RVA: 0x00003BE0 File Offset: 0x00001DE0
		private static void CheckoutOutputParams(MySqlCommand cmd, QueryCommand qry)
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
		/// Sets the parameter.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="parameter">The parameter.</param>
		// Token: 0x060000AD RID: 173 RVA: 0x00003C84 File Offset: 0x00001E84
		public override void SetParameter(IDataReader dataReader, StoredProcedure.Parameter parameter)
		{
			parameter.DBType = this.GetDbType(dataReader[1].ToString());
			parameter.Name = dataReader[0].ToString();
			ParameterDirection parameterDirection = (ParameterDirection)Enum.Parse(typeof(ParameterDirection), dataReader[2].ToString());
			if (parameterDirection == ParameterDirection.InputOutput)
			{
				parameter.Mode = ParameterDirection.InputOutput;
			}
		}

		/// <summary>
		/// Gets the parameter prefix.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000AE RID: 174 RVA: 0x00003CE7 File Offset: 0x00001EE7
		public override string GetParameterPrefix()
		{
			return "?";
		}

		/// <summary>
		/// Delimits the name of the db.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060000AF RID: 175 RVA: 0x00003CEE File Offset: 0x00001EEE
		public override string DelimitDbName(string columnName)
		{
			if (!string.IsNullOrEmpty(columnName))
			{
				return "`" + columnName + "`";
			}
			return string.Empty;
		}

		/// <summary>
		/// Gets the command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060000B0 RID: 176 RVA: 0x00003D10 File Offset: 0x00001F10
		public override IDbCommand GetCommand(QueryCommand qry)
		{
			MySqlCommand mySqlCommand = new MySqlCommand(qry.CommandSql);
			MySqlDataProvider.AddParams(mySqlCommand, qry);
			return mySqlCommand;
		}

		/// <summary>
		/// Gets the reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060000B1 RID: 177 RVA: 0x00003D34 File Offset: 0x00001F34
		public override IDataReader GetReader(QueryCommand qry)
		{
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			MySqlCommand mySqlCommand = new MySqlCommand(qry.CommandSql);
			mySqlCommand.CommandType = qry.CommandType;
			mySqlCommand.CommandTimeout = qry.CommandTimeout;
			MySqlDataProvider.AddParams(mySqlCommand, qry);
			mySqlCommand.Connection = (MySqlConnection)automaticConnectionScope.Connection;
			IDataReader result;
			try
			{
				result = mySqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
			}
			catch (MySqlException ex)
			{
				automaticConnectionScope.Dispose();
				throw ex;
			}
			MySqlDataProvider.CheckoutOutputParams(mySqlCommand, qry);
			return result;
		}

		/// <summary>
		/// Gets the single record reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060000B2 RID: 178 RVA: 0x00003DB0 File Offset: 0x00001FB0
		public override IDataReader GetSingleRecordReader(QueryCommand qry)
		{
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			MySqlCommand mySqlCommand = new MySqlCommand(qry.CommandSql);
			mySqlCommand.CommandType = qry.CommandType;
			mySqlCommand.CommandTimeout = qry.CommandTimeout;
			MySqlDataProvider.AddParams(mySqlCommand, qry);
			mySqlCommand.Connection = (MySqlConnection)automaticConnectionScope.Connection;
			IDataReader result;
			if (automaticConnectionScope.IsUsingSharedConnection)
			{
				result = mySqlCommand.ExecuteReader();
			}
			else
			{
				result = mySqlCommand.ExecuteReader(CommandBehavior.SingleResult | CommandBehavior.SingleRow | CommandBehavior.CloseConnection);
			}
			return result;
		}

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060000B3 RID: 179 RVA: 0x00003E1C File Offset: 0x0000201C
		public override DataSet GetDataSet(QueryCommand qry)
		{
			DataSet dataSet = new DataSet();
			MySqlCommand mySqlCommand = new MySqlCommand(qry.CommandSql);
			mySqlCommand.CommandType = qry.CommandType;
			mySqlCommand.CommandTimeout = qry.CommandTimeout;
			MySqlDataProvider.AddParams(mySqlCommand, qry);
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
			DataSet result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				mySqlCommand.Connection = (MySqlConnection)automaticConnectionScope.Connection;
				mySqlDataAdapter.Fill(dataSet);
				mySqlCommand.Dispose();
				mySqlDataAdapter.Dispose();
				result = dataSet;
			}
			return result;
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060000B4 RID: 180 RVA: 0x00003EB0 File Offset: 0x000020B0
		public override object ExecuteScalar(QueryCommand qry)
		{
			object result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				MySqlCommand mySqlCommand = new MySqlCommand(qry.CommandSql);
				mySqlCommand.CommandType = qry.CommandType;
				mySqlCommand.CommandTimeout = qry.CommandTimeout;
				MySqlDataProvider.AddParams(mySqlCommand, qry);
				mySqlCommand.Connection = (MySqlConnection)automaticConnectionScope.Connection;
				object obj = mySqlCommand.ExecuteScalar();
				MySqlDataProvider.CheckoutOutputParams(mySqlCommand, qry);
				result = obj;
			}
			return result;
		}

		/// <summary>
		/// Executes the query.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060000B5 RID: 181 RVA: 0x00003F30 File Offset: 0x00002130
		public override int ExecuteQuery(QueryCommand qry)
		{
			int result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				MySqlCommand mySqlCommand = new MySqlCommand(qry.CommandSql);
				mySqlCommand.CommandType = qry.CommandType;
				mySqlCommand.CommandTimeout = qry.CommandTimeout;
				MySqlDataProvider.AddParams(mySqlCommand, qry);
				mySqlCommand.Connection = (MySqlConnection)automaticConnectionScope.Connection;
				int num = mySqlCommand.ExecuteNonQuery();
				MySqlDataProvider.CheckoutOutputParams(mySqlCommand, qry);
				result = num;
			}
			return result;
		}

		/// <summary>
		/// Gets the table schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="tableType">Type of the table.</param>
		/// <returns></returns>
		// Token: 0x060000B6 RID: 182 RVA: 0x00003FB0 File Offset: 0x000021B0
		public override TableSchema.Table GetTableSchema(string tableName, TableType tableType)
		{
			TableSchema.TableColumnCollection tableColumnCollection = new TableSchema.TableColumnCollection();
			TableSchema.Table table = new TableSchema.Table(tableName, tableType, this);
			table.Name = tableName;
			string cmdText = " DESCRIBE `" + tableName + "`";
			using (MySqlCommand mySqlCommand = new MySqlCommand(cmdText))
			{
				MySqlConnection mySqlConnection = new MySqlConnection(base.DefaultConnectionString);
				mySqlCommand.Connection = mySqlConnection;
				mySqlConnection.Open();
				try
				{
					using (IDataReader dataReader = mySqlCommand.ExecuteReader(CommandBehavior.CloseConnection))
					{
						while (dataReader.Read())
						{
							TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
							tableColumn.IsPrimaryKey = (dataReader["Key"].ToString() == "PRI");
							tableColumn.IsForeignKey = (dataReader["Key"].ToString() == "MUL");
							tableColumn.ColumnName = dataReader["Field"].ToString();
							string text = dataReader["Type"].ToString();
							string s;
							if (text.IndexOf("(") > 0)
							{
								s = text.Substring(text.IndexOf("("), text.Length - text.IndexOf("(")).Replace(")", string.Empty).Replace("(", string.Empty);
								text = text.Substring(0, text.IndexOf("("));
							}
							else
							{
								s = "0";
							}
							int maxLength;
							int.TryParse(s, out maxLength);
							tableColumn.MaxLength = maxLength;
							tableColumn.DataType = this.GetDbType(text);
							tableColumn.AutoIncrement = (dataReader["Extra"].ToString() == "auto_increment");
							tableColumn.IsNullable = (dataReader["Null"].ToString().ToLower() == "yes");
							tableColumn.IsReadOnly = false;
							tableColumnCollection.Add(tableColumn);
						}
						dataReader.Close();
					}
					if (mySqlConnection.State != ConnectionState.Closed)
					{
						mySqlConnection.Close();
					}
				}
				catch
				{
				}
			}
			if (tableColumnCollection.Count > 0)
			{
				table.Columns = tableColumnCollection;
				return table;
			}
			return null;
		}

		/// <summary>
		/// Gets the type of the db.
		/// </summary>
		/// <param name="mySqlType">Type of my SQL.</param>
		/// <returns></returns>
		// Token: 0x060000B7 RID: 183 RVA: 0x00004220 File Offset: 0x00002420
		public override DbType GetDbType(string mySqlType)
		{
			string key;
			switch (key = mySqlType.ToLowerInvariant())
			{
			case "longtext":
			case "nchar":
			case "ntext":
			case "text":
			case "sysname":
			case "varchar":
			case "nvarchar":
				return DbType.String;
			case "bit":
			case "tinyint":
				return DbType.Boolean;
			case "decimal":
			case "float":
			case "newdecimal":
			case "numeric":
			case "double":
			case "real":
				return DbType.Decimal;
			case "bigint":
				return DbType.Int64;
			case "int":
			case "int32":
			case "integer":
				return DbType.Int32;
			case "int16":
			case "smallint":
				return DbType.Int16;
			case "date":
			case "time":
			case "datetime":
			case "smalldatetime":
				return DbType.DateTime;
			case "image":
			case "varbinary":
			case "binary":
			case "blob":
			case "longblob":
				return DbType.Binary;
			case "char":
				return DbType.AnsiStringFixedLength;
			case "currency":
			case "money":
			case "smallmoney":
				return DbType.Currency;
			case "timestamp":
				return DbType.DateTime;
			case "uniqueidentifier":
				return DbType.Guid;
			case "uint16":
				return DbType.UInt16;
			case "uint32":
				return DbType.UInt32;
			}
			return DbType.String;
		}

		/// <summary>
		/// Gets the SP list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000B8 RID: 184 RVA: 0x00004514 File Offset: 0x00002714
		public override string[] GetSPList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				if (!MySqlDataProvider.SupportsInformationSchema(this.GetDatabaseVersion(this.Name)))
				{
					automaticConnectionScope.Connection.Close();
					return new string[0];
				}
				MySqlCommand mySqlCommand = new MySqlCommand("SELECT routine_name FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_SCHEMA = ?databaseName", (MySqlConnection)automaticConnectionScope.Connection);
				mySqlCommand.Parameters.AddWithValue("?databaseName", automaticConnectionScope.Connection.Database);
				using (IDataReader dataReader = mySqlCommand.ExecuteReader(CommandBehavior.CloseConnection))
				{
					bool flag = true;
					while (dataReader.Read())
					{
						if (!flag)
						{
							stringBuilder.Append('|');
						}
						flag = false;
						stringBuilder.Append(dataReader[0]);
					}
					dataReader.Close();
				}
			}
			return stringBuilder.ToString().Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
		}

		/// <summary>
		/// Gets the SP params.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		/// <returns></returns>
		// Token: 0x060000B9 RID: 185 RVA: 0x00004618 File Offset: 0x00002818
		public override IDataReader GetSPParams(string spName)
		{
			DataTable dataTable = MySqlDataProvider.CreateParameterTable();
			MySqlCommand mySqlCommand = new MySqlCommand();
			MySqlConnection mySqlConnection = (MySqlConnection)this.CreateConnection();
			mySqlCommand.Connection = mySqlConnection;
			if (!MySqlDataProvider.SupportsInformationSchema(mySqlConnection.ServerVersion))
			{
				mySqlConnection.Close();
				return null;
			}
			mySqlCommand.CommandText = spName;
			mySqlCommand.CommandType = CommandType.StoredProcedure;
			try
			{
				MySqlCommandBuilder.DeriveParameters(mySqlCommand);
			}
			catch
			{
			}
			if (mySqlCommand.Parameters.Count > 0)
			{
				foreach (object obj in mySqlCommand.Parameters)
				{
					MySqlParameter mySqlParameter = (MySqlParameter)obj;
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = mySqlParameter.ParameterName;
					dataRow[1] = mySqlParameter.MySqlDbType.ToString();
					dataRow[2] = mySqlParameter.Direction.ToString();
					dataTable.Rows.Add(dataRow);
				}
			}
			mySqlConnection.Close();
			return dataTable.CreateDataReader();
		}

		/// <summary>
		/// Gets the table name list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000BA RID: 186 RVA: 0x0000473C File Offset: 0x0000293C
		public override string[] GetTableNameList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				using (MySqlCommand mySqlCommand = new MySqlCommand("SHOW TABLES"))
				{
					mySqlCommand.Connection = (MySqlConnection)automaticConnectionScope.Connection;
					if (MySqlDataProvider.SupportsInformationSchema(this.GetDatabaseVersion(this.Name)))
					{
						mySqlCommand.CommandText = "select table_name from information_schema.tables where table_schema = ?databaseName and table_type <> 'VIEW'";
					}
					mySqlCommand.Parameters.Add("?databaseName", MySqlDbType.VarChar, 64).Value = automaticConnectionScope.Connection.Database;
					using (IDataReader dataReader = mySqlCommand.ExecuteReader(CommandBehavior.CloseConnection))
					{
						bool flag = true;
						while (dataReader.Read())
						{
							if (!flag)
							{
								stringBuilder.Append('|');
							}
							flag = false;
							stringBuilder.Append(dataReader[0]);
						}
						dataReader.Close();
					}
				}
			}
			string[] array = stringBuilder.ToString().Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			Array.Sort<string>(array);
			return array;
		}

		/// <summary>
		/// Gets the primary key table names.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060000BB RID: 187 RVA: 0x00004864 File Offset: 0x00002A64
		public override ArrayList GetPrimaryKeyTableNames(string tableName)
		{
			return new ArrayList();
		}

		/// <summary>
		/// Gets the primary key tables.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060000BC RID: 188 RVA: 0x0000486B File Offset: 0x00002A6B
		public override TableSchema.Table[] GetPrimaryKeyTables(string tableName)
		{
			return null;
		}

		/// <summary>
		/// Gets the name of the foreign key table.
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060000BD RID: 189 RVA: 0x0000486E File Offset: 0x00002A6E
		public override string GetForeignKeyTableName(string fkColumnName, string tableName)
		{
			return string.Empty;
		}

		/// <summary>
		/// Gets the name of the foreign key table.
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <returns></returns>
		// Token: 0x060000BE RID: 190 RVA: 0x00004875 File Offset: 0x00002A75
		public override string GetForeignKeyTableName(string fkColumnName)
		{
			return string.Empty;
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="commands">The commands.</param>
		// Token: 0x060000BF RID: 191 RVA: 0x0000487C File Offset: 0x00002A7C
		public override void ExecuteTransaction(QueryCommandCollection commands)
		{
			if (commands.Count > 0)
			{
				using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
				{
					if (automaticConnectionScope.Connection.State == ConnectionState.Closed)
					{
						automaticConnectionScope.Connection.Open();
					}
					MySqlTransaction mySqlTransaction = (MySqlTransaction)automaticConnectionScope.Connection.BeginTransaction();
					foreach (QueryCommand queryCommand in commands)
					{
						MySqlCommand mySqlCommand = new MySqlCommand(queryCommand.CommandSql, (MySqlConnection)automaticConnectionScope.Connection);
						mySqlCommand.CommandType = queryCommand.CommandType;
						try
						{
							MySqlDataProvider.AddParams(mySqlCommand, queryCommand);
							mySqlCommand.ExecuteNonQuery();
						}
						catch (MySqlException ex)
						{
							mySqlTransaction.Rollback();
							throw new Exception(ex.Message);
						}
					}
					mySqlTransaction.Commit();
					return;
				}
			}
			throw new Exception("No commands present");
		}

		/// <summary>
		/// Scripts the data.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060000C0 RID: 192 RVA: 0x00004980 File Offset: 0x00002B80
		public override string ScriptData(string tableName, string providerName)
		{
			return string.Empty;
		}

		/// <summary>
		/// Gets the view name list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000C1 RID: 193 RVA: 0x00004988 File Offset: 0x00002B88
		public override string[] GetViewNameList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (MySqlCommand mySqlCommand = new MySqlCommand())
			{
				MySqlConnection mySqlConnection = new MySqlConnection(base.DefaultConnectionString);
				mySqlCommand.Connection = mySqlConnection;
				mySqlCommand.CommandText = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.VIEWS WHERE TABLE_SCHEMA = ?databaseName";
				mySqlConnection.Open();
				if (!MySqlDataProvider.SupportsInformationSchema(this.GetDatabaseVersion(this.Name)))
				{
					mySqlConnection.Close();
					return new string[0];
				}
				mySqlCommand.Parameters.Add("?databaseName", MySqlDbType.String).Value = mySqlConnection.Database;
				using (IDataReader dataReader = mySqlCommand.ExecuteReader(CommandBehavior.CloseConnection))
				{
					while (dataReader.Read())
					{
						string text = dataReader[0].ToString();
						if (string.IsNullOrEmpty(base.ViewStartsWith) || text.StartsWith(base.ViewStartsWith))
						{
							stringBuilder.Append(dataReader[0]);
							stringBuilder.Append("|");
						}
					}
					dataReader.Close();
				}
				if (mySqlConnection.State != ConnectionState.Closed)
				{
					mySqlConnection.Close();
				}
			}
			string text2 = stringBuilder.ToString();
			string[] array = text2.Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			Array.Sort<string>(array);
			return array;
		}

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060000C2 RID: 194 RVA: 0x00004AD8 File Offset: 0x00002CD8
		public override T GetDataSet<T>(QueryCommand qry)
		{
			T t = Activator.CreateInstance<T>();
			MySqlCommand mySqlCommand = new MySqlCommand(qry.CommandSql);
			mySqlCommand.CommandType = qry.CommandType;
			mySqlCommand.CommandTimeout = qry.CommandTimeout;
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
			DataProvider.AddTableMappings(mySqlDataAdapter, t);
			T result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				mySqlCommand.Connection = automaticConnectionScope.GetConnection<MySqlConnection>();
				MySqlDataProvider.AddParams(mySqlCommand, qry);
				mySqlDataAdapter.Fill(t);
				MySqlDataProvider.CheckoutOutputParams(mySqlCommand, qry);
				mySqlCommand.Dispose();
				mySqlDataAdapter.Dispose();
				result = t;
			}
			return result;
		}

		/// <summary>
		/// Private helper method to check the version of MySQL.
		///
		/// This is important because MySQL versions prior to 5.x
		/// did not support the standard INFORMATION_SCHEMA views.
		/// </summary>
		/// <param name="VersionLine">Version line returned from the server.</param>
		/// <returns></returns>
		// Token: 0x060000C3 RID: 195 RVA: 0x00004B80 File Offset: 0x00002D80
		internal static bool SupportsInformationSchema(string VersionLine)
		{
			int num;
			int.TryParse(VersionLine.Substring(0, 1), out num);
			return num > 4;
		}

		/// <summary>
		/// Private helper to create a parameter table for returning
		/// from the GetSPParams method.
		///
		/// There is no standard way to get parameters from MySQL 
		/// stored procedures.  We have to do a string level parse to
		/// hack out the parameters.  Unfortunately this does not give
		/// us an IDataReader interface to return from teh GetSPParams
		/// method.  Inorder to provide this interface return we build 
		/// a datatable with the SP Params and returna DataTableReader.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000C4 RID: 196 RVA: 0x00004BA4 File Offset: 0x00002DA4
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
		/// Gets the foreign key tables.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060000C5 RID: 197 RVA: 0x00004C28 File Offset: 0x00002E28
		public override string[] GetForeignKeyTables(string tableName)
		{
			return new string[]
			{
				string.Empty
			};
		}

		/// <summary>
		/// Gets the table name by primary key.
		/// </summary>
		/// <param name="pkName">Name of the pk.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060000C6 RID: 198 RVA: 0x00004C45 File Offset: 0x00002E45
		public override string GetTableNameByPrimaryKey(string pkName, string providerName)
		{
			return string.Empty;
		}

		/// <summary>
		/// Gets the database version.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060000C7 RID: 199 RVA: 0x00004C4C File Offset: 0x00002E4C
		protected override string GetDatabaseVersion(string providerName)
		{
			string result = "Unknown";
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			try
			{
				result = automaticConnectionScope.GetConnection<MySqlConnection>().ServerVersion;
			}
			catch
			{
			}
			finally
			{
				if (!automaticConnectionScope.IsUsingSharedConnection)
				{
					automaticConnectionScope.Dispose();
				}
			}
			return result;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004CA8 File Offset: 0x00002EA8
		public override ISqlGenerator GetSqlGenerator(SqlQuery sqlQuery)
		{
			return new MySqlGenerator(sqlQuery);
		}

		/// <summary>
		/// Helper method to build out the limit string of a given query.
		/// </summary>
		/// <param name="qry">Query to build the limit string from.</param>
		/// <returns></returns>
		// Token: 0x060000C9 RID: 201 RVA: 0x00004CB0 File Offset: 0x00002EB0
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
		/// Gets the select SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060000CA RID: 202 RVA: 0x00004DE0 File Offset: 0x00002FE0
		public override string GetSelectSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			string str = "SELECT ";
			str += (qry.IsDistinct ? "DISTINCT " : string.Empty);
			string text = string.Empty;
			str += qry.SelectList;
			str = str + " FROM `" + schema.Name + "`";
			string str2 = DataProvider.BuildWhere(qry);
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
		/// Gets the insert SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060000CB RID: 203 RVA: 0x00004F04 File Offset: 0x00003104
		public override string GetInsertSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			string text = string.Format("INSERT INTO `{0}`", schema.Name);
			string text2 = string.Empty;
			string text3 = string.Empty;
			foreach (TableSchema.TableColumn tableColumn in schema.Columns)
			{
				if (!tableColumn.AutoIncrement && !tableColumn.IsReadOnly)
				{
					text2 = text2 + tableColumn.ColumnName + ",";
					text3 = text3 + "?" + tableColumn.ColumnName + ",";
				}
			}
			text2 = text2.Remove(text2.Length - 1, 1);
			text3 = text3.Remove(text3.Length - 1, 1);
			text = text + "(" + text2 + ") ";
			text = text + "VALUES(" + text3 + ");";
			text += " SELECT LAST_INSERT_ID() as newID;";
			return text;
		}
	}
}
