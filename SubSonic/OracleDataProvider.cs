using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Text;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the OracleDataProvider class
	/// </summary>
	// Token: 0x02000055 RID: 85
	public class OracleDataProvider : DataProvider
	{
		/// <summary>
		/// Gets the type of the named provider.
		/// </summary>
		/// <value>The type of the named provider.</value>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00013197 File Offset: 0x00011397
		public override string NamedProviderType
		{
			get
			{
				return "OracleDataProvider";
			}
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600043E RID: 1086 RVA: 0x0001319E File Offset: 0x0001139E
		public override DbConnection CreateConnection()
		{
			return this.CreateConnection(base.DefaultConnectionString);
		}

		/// <summary>
		/// Creates the connection.
		/// </summary>
		/// <param name="newConnectionString">The new connection string.</param>
		/// <returns></returns>
		// Token: 0x0600043F RID: 1087 RVA: 0x000131AC File Offset: 0x000113AC
		public override DbConnection CreateConnection(string newConnectionString)
		{
			OracleConnection oracleConnection = new OracleConnection(newConnectionString);
			oracleConnection.Open();
			return oracleConnection;
		}

		/// <summary>
		/// Checkouts the output params.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <param name="qry">The qry.</param>
		// Token: 0x06000440 RID: 1088 RVA: 0x000131C8 File Offset: 0x000113C8
		private static void CheckoutOutputParams(OracleCommand cmd, QueryCommand qry)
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
		/// Reloads the cached schema
		/// </summary>
		// Token: 0x06000441 RID: 1089 RVA: 0x0001326C File Offset: 0x0001146C
		public override void ReloadSchema()
		{
		}

		/// <summary>
		/// Adds the params.
		/// </summary>
		/// <param name="cmd">The CMD.</param>
		/// <param name="qry">The qry.</param>
		// Token: 0x06000442 RID: 1090 RVA: 0x00013270 File Offset: 0x00011470
		private static void AddParams(OracleCommand cmd, QueryCommand qry)
		{
			if (qry.Parameters != null)
			{
				foreach (QueryParameter queryParameter in qry.Parameters)
				{
					OracleParameter oracleParameter = new OracleParameter();
					oracleParameter.DbType = queryParameter.DataType;
					oracleParameter.Direction = queryParameter.Mode;
					oracleParameter.OracleType = OracleDataProvider.GetOracleType(queryParameter.DataType);
					oracleParameter.ParameterName = queryParameter.ParameterName;
					oracleParameter.Value = queryParameter.ParameterValue;
					cmd.Parameters.Add(oracleParameter);
				}
			}
		}

		/// <summary>
		/// Gets the type of the oracle.
		/// </summary>
		/// <param name="dbType">Type of the db.</param>
		/// <returns></returns>
		// Token: 0x06000443 RID: 1091 RVA: 0x0001331C File Offset: 0x0001151C
		public static OracleType GetOracleType(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.AnsiString:
				return OracleType.VarChar;
			case DbType.Binary:
				return OracleType.Raw;
			case DbType.Byte:
				return OracleType.Byte;
			case DbType.Boolean:
				return OracleType.Byte;
			case DbType.Currency:
				return OracleType.Number;
			case DbType.Date:
				return OracleType.DateTime;
			case DbType.DateTime:
				return OracleType.DateTime;
			case DbType.Decimal:
				return OracleType.Number;
			case DbType.Double:
				return OracleType.Double;
			case DbType.Guid:
				return OracleType.Raw;
			case DbType.Int16:
				return OracleType.Int16;
			case DbType.Int32:
				return OracleType.Int32;
			case DbType.Int64:
				return OracleType.Number;
			case DbType.Object:
				return OracleType.Blob;
			case DbType.SByte:
				return OracleType.SByte;
			case DbType.Single:
				return OracleType.Float;
			case DbType.String:
				return OracleType.NVarChar;
			case DbType.Time:
				return OracleType.DateTime;
			case DbType.UInt16:
				return OracleType.UInt16;
			case DbType.UInt32:
				return OracleType.UInt32;
			case DbType.UInt64:
				return OracleType.Number;
			case DbType.VarNumeric:
				return OracleType.Number;
			case DbType.AnsiStringFixedLength:
				return OracleType.Char;
			case DbType.StringFixedLength:
				return OracleType.NChar;
			default:
				return OracleType.VarChar;
			}
		}

		/// <summary>
		/// Sets the parameter.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="parameter">The parameter.</param>
		// Token: 0x06000444 RID: 1092 RVA: 0x000133D8 File Offset: 0x000115D8
		public override void SetParameter(IDataReader dataReader, StoredProcedure.Parameter parameter)
		{
			parameter.DBType = this.GetDbType(dataReader["DATA_TYPE"].ToString());
			string a = dataReader["IN_OUT"].ToString();
			if (a == "IN/OUT")
			{
				parameter.Mode = ParameterDirection.InputOutput;
			}
			parameter.Name = dataReader["ARGUMENT_NAME"].ToString();
		}

		/// <summary>
		/// Gets the parameter prefix.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000445 RID: 1093 RVA: 0x0001343C File Offset: 0x0001163C
		public override string GetParameterPrefix()
		{
			return ":";
		}

		/// <summary>
		/// Adjusts the update SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <param name="table">The table.</param>
		/// <param name="updateSql">The update SQL.</param>
		/// <returns></returns>
		// Token: 0x06000446 RID: 1094 RVA: 0x00013443 File Offset: 0x00011643
		protected override string AdjustUpdateSql(Query qry, TableSchema.Table table, string updateSql)
		{
			return updateSql;
		}

		/// <summary>
		/// Gets the reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000447 RID: 1095 RVA: 0x00013448 File Offset: 0x00011648
		public override IDataReader GetReader(QueryCommand qry)
		{
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			OracleCommand oracleCommand = new OracleCommand(qry.CommandSql);
			oracleCommand.CommandType = qry.CommandType;
			oracleCommand.CommandTimeout = qry.CommandTimeout;
			OracleDataProvider.AddParams(oracleCommand, qry);
			oracleCommand.Connection = (OracleConnection)automaticConnectionScope.Connection;
			IDataReader result;
			try
			{
				result = oracleCommand.ExecuteReader(CommandBehavior.CloseConnection);
			}
			catch (OracleException)
			{
				automaticConnectionScope.Dispose();
				throw;
			}
			return result;
		}

		/// <summary>
		/// Gets the single record reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000448 RID: 1096 RVA: 0x000134C0 File Offset: 0x000116C0
		public override IDataReader GetSingleRecordReader(QueryCommand qry)
		{
			AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this);
			OracleCommand oracleCommand = new OracleCommand(qry.CommandSql);
			oracleCommand.CommandType = qry.CommandType;
			oracleCommand.CommandTimeout = qry.CommandTimeout;
			OracleDataProvider.AddParams(oracleCommand, qry);
			oracleCommand.Connection = (OracleConnection)automaticConnectionScope.Connection;
			IDataReader result;
			if (automaticConnectionScope.IsUsingSharedConnection)
			{
				result = oracleCommand.ExecuteReader();
			}
			else
			{
				result = oracleCommand.ExecuteReader(CommandBehavior.SingleResult | CommandBehavior.SingleRow | CommandBehavior.CloseConnection);
			}
			return result;
		}

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000449 RID: 1097 RVA: 0x0001352C File Offset: 0x0001172C
		public override T GetDataSet<T>(QueryCommand qry)
		{
			T t = Activator.CreateInstance<T>();
			OracleCommand oracleCommand = new OracleCommand(qry.CommandSql);
			oracleCommand.CommandType = qry.CommandType;
			oracleCommand.CommandTimeout = qry.CommandTimeout;
			OracleDataAdapter oracleDataAdapter = new OracleDataAdapter(oracleCommand);
			T result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				oracleCommand.Connection = (OracleConnection)automaticConnectionScope.Connection;
				OracleDataProvider.AddParams(oracleCommand, qry);
				oracleDataAdapter.Fill(t);
				oracleCommand.Dispose();
				oracleDataAdapter.Dispose();
				result = t;
			}
			return result;
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600044A RID: 1098 RVA: 0x000135C4 File Offset: 0x000117C4
		public override object ExecuteScalar(QueryCommand qry)
		{
			object result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				OracleCommand oracleCommand = new OracleCommand(qry.CommandSql);
				oracleCommand.CommandType = qry.CommandType;
				oracleCommand.CommandTimeout = qry.CommandTimeout;
				OracleDataProvider.AddParams(oracleCommand, qry);
				oracleCommand.Connection = (OracleConnection)automaticConnectionScope.Connection;
				object obj;
				if (qry.CommandSql.Contains("INTO :lllhhhmmm; COMMIT; END;"))
				{
					OracleParameter oracleParameter = new OracleParameter();
					oracleParameter.Direction = ParameterDirection.Output;
					oracleParameter.ParameterName = ":lllhhhmmm";
					oracleParameter.DbType = DbType.Decimal;
					oracleCommand.Parameters.Add(oracleParameter);
					oracleCommand.ExecuteNonQuery();
					obj = oracleCommand.Parameters[":lllhhhmmm"].Value;
				}
				else
				{
					obj = oracleCommand.ExecuteScalar();
				}
				result = obj;
			}
			return result;
		}

		/// <summary>
		/// Executes the query.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600044B RID: 1099 RVA: 0x0001369C File Offset: 0x0001189C
		public override int ExecuteQuery(QueryCommand qry)
		{
			int result;
			using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
			{
				OracleCommand oracleCommand = new OracleCommand(qry.CommandSql);
				oracleCommand.CommandType = qry.CommandType;
				oracleCommand.CommandTimeout = qry.CommandTimeout;
				OracleDataProvider.AddParams(oracleCommand, qry);
				oracleCommand.Connection = (OracleConnection)automaticConnectionScope.Connection;
				int num = oracleCommand.ExecuteNonQuery();
				OracleDataProvider.CheckoutOutputParams(oracleCommand, qry);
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
		// Token: 0x0600044C RID: 1100 RVA: 0x0001371C File Offset: 0x0001191C
		public override TableSchema.Table GetTableSchema(string tableName, TableType tableType)
		{
			TableSchema.TableColumnCollection tableColumnCollection = new TableSchema.TableColumnCollection();
			TableSchema.Table table = new TableSchema.Table(tableName, tableType, this);
			QueryCommand queryCommand = new QueryCommand("SELECT user, a.table_name, a.column_name, a.column_id, a.data_default,        a.nullable, a.data_type, a.char_length, a.data_precision, a.data_scale   FROM user_tab_columns a  WHERE a.table_name = :tableName", this.Name);
			queryCommand.AddParameter(":tableName", tableName, DbType.AnsiString);
			using (IDataReader reader = DataService.GetReader(queryCommand))
			{
				while (reader.Read())
				{
					table.SchemaName = reader["USER"].ToString();
					TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
					tableColumn.ColumnName = reader["COLUMN_NAME"].ToString();
					string text = reader["DATA_SCALE"].ToString();
					string text2 = reader["DATA_PRECISION"].ToString();
					tableColumn.NumberScale = 0;
					tableColumn.NumberPrecision = 0;
					if (!string.IsNullOrEmpty(text) && text != "0")
					{
						tableColumn.NumberScale = int.Parse(text);
					}
					if (!string.IsNullOrEmpty(text2) && text2 != "0")
					{
						tableColumn.NumberPrecision = int.Parse(text2);
					}
					tableColumn.DataType = OracleDataProvider.GetDbTypeOracle(reader["DATA_TYPE"].ToString().ToLower(), tableColumn.NumberScale, tableColumn.NumberPrecision);
					tableColumn.AutoIncrement = false;
					int maxLength;
					int.TryParse(reader["CHAR_LENGTH"].ToString(), out maxLength);
					tableColumn.MaxLength = maxLength;
					tableColumn.IsNullable = Utility.IsMatch(reader["NULLABLE"].ToString(), "Y");
					tableColumn.IsReadOnly = false;
					tableColumnCollection.Add(tableColumn);
				}
			}
			queryCommand.CommandSql = "SELECT b.table_name, b.column_name,        DECODE (a.constraint_type,                'R', 'FOREIGN KEY',                'P', 'PRIMARY KEY',                'UNKNOWN'               ) constraint_type   FROM user_constraints a, user_cons_columns b  WHERE a.constraint_name = b.constraint_name    AND a.constraint_type IN ('R', 'P')    AND b.table_name = :tableName ";
			using (IDataReader reader2 = DataService.GetReader(queryCommand))
			{
				while (reader2.Read())
				{
					string columnName = reader2["COLUMN_NAME"].ToString();
					string a = reader2["CONSTRAINT_TYPE"].ToString();
					TableSchema.TableColumn tableColumn = tableColumnCollection.GetColumn(columnName);
					if (a == "PRIMARY KEY")
					{
						tableColumn.IsPrimaryKey = true;
					}
					else if (a == "FOREIGN KEY")
					{
						tableColumn.IsForeignKey = true;
					}
					tableColumn.ColumnName = tableColumn.ColumnName;
				}
				reader2.Close();
			}
			if (tableColumnCollection.Count > 0)
			{
				table.Columns = tableColumnCollection;
				return table;
			}
			return null;
		}

		/// <summary>
		/// Gets the SP params.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		/// <returns></returns>
		// Token: 0x0600044D RID: 1101 RVA: 0x00013994 File Offset: 0x00011B94
		public override IDataReader GetSPParams(string spName)
		{
			QueryCommand queryCommand = new QueryCommand("SELECT a.object_name, a.object_type, b.position, b.in_out, \r\n                                    b.argument_name, b.data_type, b.char_length, b.data_precision, b.data_scale \r\n                                    FROM user_objects a, user_arguments b \r\n                                    WHERE a.object_type IN ('PROCEDURE', 'PACKAGE') \r\n                                    AND a.object_id = b.object_id \r\n                                    AND a.object_name = :objectName", this.Name);
			queryCommand.AddParameter(":objectName", spName, DbType.AnsiString);
			return DataService.GetReader(queryCommand);
		}

		/// <summary>
		/// Gets the SP list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600044E RID: 1102 RVA: 0x000139C8 File Offset: 0x00011BC8
		public override string[] GetSPList()
		{
			QueryCommand cmd = new QueryCommand("SELECT a.object_name, a.object_type, a.created, a.last_ddl_time \r\n                                FROM user_objects a \r\n                                WHERE a.object_type IN ('PROCEDURE', 'PACKAGE') \r\n                                ORDER BY a.object_name", this.Name);
			StringBuilder stringBuilder = new StringBuilder();
			string[] result;
			using (IDataReader reader = DataService.GetReader(cmd))
			{
				bool flag = true;
				while (reader.Read())
				{
					if (!flag)
					{
						stringBuilder.Append("|");
					}
					flag = false;
					stringBuilder.Append(reader[0]);
				}
				reader.Close();
				result = stringBuilder.ToString().Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			}
			return result;
		}

		/// <summary>
		/// Gets the view name list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600044F RID: 1103 RVA: 0x00013A5C File Offset: 0x00011C5C
		public override string[] GetViewNameList()
		{
			QueryCommand cmd = new QueryCommand("SELECT a.view_name AS Name FROM user_views a", this.Name);
			StringBuilder stringBuilder = new StringBuilder();
			using (IDataReader reader = DataService.GetReader(cmd))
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
			string[] array = stringBuilder.ToString().Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			Array.Sort<string>(array);
			return array;
		}

		/// <summary>
		/// Gets the table name list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000450 RID: 1104 RVA: 0x00013B20 File Offset: 0x00011D20
		public override string[] GetTableNameList()
		{
			QueryCommand cmd = new QueryCommand("SELECT a.table_name AS Name FROM user_tables a", this.Name);
			StringBuilder stringBuilder = new StringBuilder();
			using (IDataReader reader = DataService.GetReader(cmd))
			{
				bool flag = true;
				while (reader.Read())
				{
					if (!flag)
					{
						stringBuilder.Append("|");
					}
					flag = false;
					stringBuilder.Append(reader["Name"]);
				}
				reader.Close();
			}
			string[] array = stringBuilder.ToString().Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			Array.Sort<string>(array);
			return array;
		}

		/// <summary>
		/// Gets the primary key table names.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000451 RID: 1105 RVA: 0x00013BC0 File Offset: 0x00011DC0
		public override ArrayList GetPrimaryKeyTableNames(string tableName)
		{
			QueryCommand queryCommand = new QueryCommand("SELECT e.table_name AS TableName, c.column_name AS ColumnName   FROM user_cons_columns c, user_cons_columns d, user_constraints e  WHERE d.constraint_name = e.r_constraint_name    AND c.constraint_name = e.constraint_name    AND d.table_name = :tableName ", this.Name);
			queryCommand.AddParameter(":tableName", tableName, DbType.AnsiString);
			ArrayList arrayList = new ArrayList();
			using (IDataReader reader = DataService.GetReader(queryCommand))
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
		// Token: 0x06000452 RID: 1106 RVA: 0x00013C5C File Offset: 0x00011E5C
		public override TableSchema.Table[] GetPrimaryKeyTables(string tableName)
		{
			QueryCommand queryCommand = new QueryCommand("SELECT e.table_name AS TableName, c.column_name AS ColumnName   FROM user_cons_columns c, user_cons_columns d, user_constraints e  WHERE d.constraint_name = e.r_constraint_name    AND c.constraint_name = e.constraint_name    AND d.table_name = :tableName ", this.Name);
			queryCommand.AddParameter(":tableName", tableName, DbType.AnsiString);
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
		// Token: 0x06000453 RID: 1107 RVA: 0x00013D24 File Offset: 0x00011F24
		public override string GetForeignKeyTableName(string fkColumnName, string tableName)
		{
			QueryCommand queryCommand = new QueryCommand("SELECT d.table_name  FROM user_cons_columns c, user_constraints d, user_constraints e  WHERE d.constraint_name = e.r_constraint_name  AND c.constraint_name = e.constraint_name  AND c.column_name = :columnName  AND e.table_name = :tableName ", this.Name);
			queryCommand.AddParameter(":columnName", fkColumnName, DbType.AnsiString);
			queryCommand.AddParameter(":tableName", tableName, DbType.AnsiString);
			object obj = DataService.ExecuteScalar(queryCommand);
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
		// Token: 0x06000454 RID: 1108 RVA: 0x00013D70 File Offset: 0x00011F70
		public override string GetForeignKeyTableName(string fkColumnName)
		{
			QueryCommand queryCommand = new QueryCommand("SELECT b.table_name   FROM user_constraints a, user_cons_columns b  WHERE a.constraint_name = b.constraint_name    AND a.constraint_type IN ('R', 'P')    AND b.column_name = :columnName    AND a.constraint_type = 'P' ", this.Name);
			queryCommand.AddParameter(":columnName", fkColumnName, DbType.AnsiString);
			object obj = DataService.ExecuteScalar(queryCommand);
			if (obj == null)
			{
				return null;
			}
			return obj.ToString();
		}

		/// <summary>
		/// Added to distinguish for ORACLE between float and integer
		/// To be accurate, we should test dataPrecision to determine what kind of int
		/// we deal with 32, 64, while not extactly true cause, for instance 77000 is 5 of dataprecision
		/// and doesn't fit an int16)
		/// 19/03/07 : due to mismatch casting between integer and decimal data type (i.e 
		/// what is the real type returned by the OracleClient assembly which is decimal and
		/// returned type from this function, I decided to return always for number type,
		/// decimal). Works better.
		/// </summary>
		/// <param name="sqlType">Type of the SQL.</param>
		/// <param name="dataScale">The data scale.</param>
		/// <param name="dataPrecision">The data precision.</param>
		/// <returns></returns>
		// Token: 0x06000455 RID: 1109 RVA: 0x00013DB0 File Offset: 0x00011FB0
		public static DbType GetDbTypeOracle(string sqlType, int dataScale, int dataPrecision)
		{
			switch (sqlType)
			{
			case "varchar2":
			case "varchar":
			case "char":
			case "nchar":
			case "nvarchar2":
			case "rowid":
				return DbType.String;
			case "nclob":
			case "clob":
				return DbType.AnsiString;
			case "number":
				return DbType.Decimal;
			case "float":
				return DbType.Double;
			case "raw":
			case "long raw":
			case "blob":
				return DbType.Binary;
			case "date":
			case "timestamp":
				return DbType.DateTime;
			}
			return DbType.String;
		}

		/// <summary>
		/// Gets the type of the db.
		/// </summary>
		/// <param name="sqlType">Type of the SQL.</param>
		/// <returns></returns>
		// Token: 0x06000456 RID: 1110 RVA: 0x00013F00 File Offset: 0x00012100
		public override DbType GetDbType(string sqlType)
		{
			switch (sqlType)
			{
			case "number":
				return DbType.Single;
			case "float":
				return DbType.Double;
			case "varchar2":
			case "varchar":
			case "char":
			case "nchar":
			case "nvarchar2":
			case "rowid":
			case "nclob":
			case "blob":
				return DbType.String;
			case "raw":
			case "long raw":
				return DbType.Binary;
			case "date":
			case "timestamp":
				return DbType.DateTime;
			}
			return DbType.String;
		}

		/// <summary>
		/// Gets the command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000457 RID: 1111 RVA: 0x0001403C File Offset: 0x0001223C
		public override IDbCommand GetCommand(QueryCommand qry)
		{
			OracleCommand oracleCommand = new OracleCommand(qry.CommandSql);
			OracleDataProvider.AddParams(oracleCommand, qry);
			return oracleCommand;
		}

		/// <summary>
		/// Executes the transaction.
		/// </summary>
		/// <param name="commands">The commands.</param>
		// Token: 0x06000458 RID: 1112 RVA: 0x00014060 File Offset: 0x00012260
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
					OracleTransaction oracleTransaction = (OracleTransaction)automaticConnectionScope.Connection.BeginTransaction();
					foreach (QueryCommand queryCommand in commands)
					{
						OracleCommand oracleCommand = new OracleCommand(queryCommand.CommandSql, (OracleConnection)automaticConnectionScope.Connection);
						oracleCommand.CommandType = queryCommand.CommandType;
						OracleDataProvider.AddParams(oracleCommand, queryCommand);
						try
						{
							oracleCommand.ExecuteNonQuery();
						}
						catch (OracleException ex)
						{
							oracleTransaction.Rollback();
							throw new Exception(ex.Message);
						}
					}
					oracleTransaction.Commit();
					return;
				}
			}
			throw new Exception("No commands present");
		}

		/// <summary>
		/// Gets the foreign key tables.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000459 RID: 1113 RVA: 0x00014164 File Offset: 0x00012364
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
		// Token: 0x0600045A RID: 1114 RVA: 0x00014181 File Offset: 0x00012381
		public override string GetTableNameByPrimaryKey(string pkName, string providerName)
		{
			return string.Empty;
		}

		/// <summary>
		/// Gets the database version.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600045B RID: 1115 RVA: 0x00014188 File Offset: 0x00012388
		protected override string GetDatabaseVersion(string providerName)
		{
			return "Unknown";
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001418F File Offset: 0x0001238F
		public override ISqlGenerator GetSqlGenerator(SqlQuery sqlQuery)
		{
			return new OracleGenerator(sqlQuery);
		}

		/// <summary>
		/// Gets the select SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x0600045D RID: 1117 RVA: 0x00014198 File Offset: 0x00012398
		public override string GetSelectSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			string text = "SELECT ";
			text += (qry.IsDistinct ? "DISTINCT " : string.Empty);
			StringBuilder stringBuilder = new StringBuilder();
			string text2;
			if (!string.IsNullOrEmpty(qry.SelectList) && qry.SelectList.Trim().Length >= 2)
			{
				text2 = qry.SelectList;
			}
			else
			{
				text2 = OracleDataProvider.GetQualifiedSelect(schema);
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
			else if (schema.PrimaryKey != null)
			{
				stringBuilder.Append(" ORDER BY " + OrderBy.Asc(schema.PrimaryKey.ColumnName).OrderString);
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder = stringBuilder.Replace("[", string.Empty);
				stringBuilder = stringBuilder.Replace("]", string.Empty);
			}
			string result;
			if (qry.PageIndex < 0)
			{
				result = string.Format("{0} {1} FROM {2}.{3} {4} {5}", new object[]
				{
					text,
					text2,
					schema.SchemaName,
					schema.Name,
					text3,
					stringBuilder
				});
			}
			else
			{
				int num = qry.PageIndex * qry.PageSize;
				int num2 = (qry.PageIndex + 1) * qry.PageSize;
				result = string.Format("WITH pagedtable AS (SELECT {0}, ROW_NUMBER () OVER ({1}) AS rowindex FROM {2}.{3} {4}) SELECT {5}, rowindex FROM pagedtable WHERE rowindex >= {6} AND rowindex < {7} ORDER BY rowindex", new object[]
				{
					text2,
					stringBuilder,
					schema.SchemaName,
					schema.Name,
					text3,
					text2.Replace(schema.Name + ".", string.Empty),
					num,
					num2
				});
			}
			return result;
		}

		/// <summary>
		/// Returns a qualified list of columns ([Table].[Column])
		/// </summary>
		/// <param name="table">The table.</param>
		/// <returns></returns>
		// Token: 0x0600045E RID: 1118 RVA: 0x000143C0 File Offset: 0x000125C0
		protected static string GetQualifiedSelect(TableSchema.Table table)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (TableSchema.TableColumn tableColumn in table.Columns)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				flag = false;
				stringBuilder.AppendFormat("{0}.{1}", table.Name, tableColumn.ColumnName);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Method used to check for a Blob Field in the table
		/// </summary>
		/// <param name="qry"></param>
		/// <returns></returns>
		// Token: 0x0600045F RID: 1119 RVA: 0x0001444F File Offset: 0x0001264F
		public bool containsBinaryField(TableSchema.Table table)
		{
			return table.Columns.Exists((TableSchema.TableColumn column) => column.DataType == DbType.Binary);
		}

		/// <summary>
		/// Loops the TableColums[] array for the object, creating a SQL string
		/// for use as an INSERT statement
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000460 RID: 1120 RVA: 0x0001447C File Offset: 0x0001267C
		public override string GetInsertSql(Query qry)
		{
			TableSchema.Table schema = qry.Schema;
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = qry.Schema.PrimaryKeys.Length == 1 && qry.Schema.PrimaryKey.DataType == DbType.Decimal && !this.containsBinaryField(qry.Schema);
			if (flag)
			{
				stringBuilder.Append("BEGIN ");
			}
			stringBuilder.Append("INSERT INTO ");
			stringBuilder.Append(schema.Name);
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			bool flag2 = true;
			foreach (TableSchema.TableColumn tableColumn in schema.Columns)
			{
				if (!tableColumn.AutoIncrement && !tableColumn.IsReadOnly)
				{
					if (!flag2)
					{
						stringBuilder2.Append(",");
						stringBuilder3.Append(",");
					}
					flag2 = false;
					stringBuilder2.Append(tableColumn.ColumnName);
					stringBuilder3.Append(this.MakeParam(tableColumn.ColumnName));
				}
			}
			stringBuilder.Append("(");
			stringBuilder.Append(stringBuilder2);
			stringBuilder.Append(") ");
			stringBuilder.Append("VALUES(");
			stringBuilder.Append(stringBuilder3);
			stringBuilder.Append(")");
			if (flag)
			{
				stringBuilder.AppendFormat("  RETURNING {0} INTO :lllhhhmmm; COMMIT; END; ", qry.Schema.PrimaryKey.ColumnName);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Scripts the data.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000461 RID: 1121 RVA: 0x00014600 File Offset: 0x00012800
		public override string ScriptData(string tableName, string providerName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (CodeService.ShouldGenerate(tableName, providerName))
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				StringBuilder stringBuilder3 = new StringBuilder();
				StringBuilder stringBuilder4 = new StringBuilder();
				stringBuilder4.Append("INSERT INTO ");
				stringBuilder4.Append(tableName);
				stringBuilder4.Append(" ");
				TableSchema.Table table = Query.BuildTableSchema(tableName, providerName);
				bool flag = true;
				foreach (TableSchema.TableColumn tableColumn in table.Columns)
				{
					if (!flag)
					{
						stringBuilder2.Append(",");
					}
					flag = false;
					stringBuilder2.Append(tableColumn.ColumnName);
				}
				stringBuilder4.Append("(");
				stringBuilder4.Append(stringBuilder2.ToString());
				stringBuilder4.AppendLine(")");
				using (IDataReader dataReader = new Query(table).ExecuteReader())
				{
					while (dataReader.Read())
					{
						StringBuilder stringBuilder5 = new StringBuilder();
						stringBuilder5.Append(stringBuilder4);
						stringBuilder5.Append("VALUES(");
						flag = true;
						foreach (TableSchema.TableColumn tableColumn2 in table.Columns)
						{
							if (!flag)
							{
								stringBuilder5.Append(",");
							}
							flag = false;
							if (Utility.IsNumeric(tableColumn2))
							{
								stringBuilder5.Append(dataReader[tableColumn2.ColumnName]);
							}
							else
							{
								stringBuilder5.Append("'");
								stringBuilder5.Append(dataReader[tableColumn2.ColumnName].ToString().Replace("'", "''"));
							}
						}
						stringBuilder5.AppendLine(")");
						stringBuilder3.Append(stringBuilder5.ToString());
					}
					dataReader.Close();
				}
				stringBuilder.Append("PRINT 'Begin inserting data in ");
				stringBuilder.Append(tableName);
				stringBuilder.AppendLine("'");
				stringBuilder.Append(stringBuilder3.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000267 RID: 615
		private const string COLUMN_NAME_PARAMETER = ":columnName";

		// Token: 0x04000268 RID: 616
		private const string DELIMITER = "|";

		// Token: 0x04000269 RID: 617
		private const string END_PARAMETER = ":end";

		// Token: 0x0400026A RID: 618
		private const string MAP_SUFFIX = ":mapSuffix";

		// Token: 0x0400026B RID: 619
		private const string OBJECT_NAME_PARAMETER = ":objectName";

		// Token: 0x0400026C RID: 620
		private const string START_PARAMETER = ":start";

		// Token: 0x0400026D RID: 621
		private const string TABLE_NAME_PARAMETER = ":tableName";

		// Token: 0x0400026E RID: 622
		private const string GET_FOREIGN_KEY_SQL = "SELECT d.table_name  FROM user_cons_columns c, user_constraints d, user_constraints e  WHERE d.constraint_name = e.r_constraint_name  AND c.constraint_name = e.constraint_name  AND c.column_name = :columnName  AND e.table_name = :tableName ";

		// Token: 0x0400026F RID: 623
		private const string GET_PRIMARY_KEY_SQL = "SELECT e.table_name AS TableName, c.column_name AS ColumnName   FROM user_cons_columns c, user_cons_columns d, user_constraints e  WHERE d.constraint_name = e.r_constraint_name    AND c.constraint_name = e.constraint_name    AND d.table_name = :tableName ";

		// Token: 0x04000270 RID: 624
		private const string GET_TABLE_SQL = "SELECT b.table_name   FROM user_constraints a, user_cons_columns b  WHERE a.constraint_name = b.constraint_name    AND a.constraint_type IN ('R', 'P')    AND b.column_name = :columnName    AND a.constraint_type = 'P' ";

		// Token: 0x04000271 RID: 625
		private const string INDEX_SQL = "SELECT b.table_name, b.column_name,        DECODE (a.constraint_type,                'R', 'FOREIGN KEY',                'P', 'PRIMARY KEY',                'UNKNOWN'               ) constraint_type   FROM user_constraints a, user_cons_columns b  WHERE a.constraint_name = b.constraint_name    AND a.constraint_type IN ('R', 'P')    AND b.table_name = :tableName ";

		// Token: 0x04000272 RID: 626
		private const string MANY_TO_MANY_LIST = "SELECT b.table_name FROM user_constraints a, user_cons_columns b WHERE a.table_name = :tableName AND a.constraint_type = 'R' AND a.r_constraint_name = b.constraint_name AND b.table_name like '%' + :mapSuffix";

		// Token: 0x04000273 RID: 627
		private const string SP_PARAM_SQL = "SELECT a.object_name, a.object_type, b.position, b.in_out, \r\n                                    b.argument_name, b.data_type, b.char_length, b.data_precision, b.data_scale \r\n                                    FROM user_objects a, user_arguments b \r\n                                    WHERE a.object_type IN ('PROCEDURE', 'PACKAGE') \r\n                                    AND a.object_id = b.object_id \r\n                                    AND a.object_name = :objectName";

		// Token: 0x04000274 RID: 628
		private const string SP_SQL = "SELECT a.object_name, a.object_type, a.created, a.last_ddl_time \r\n                                FROM user_objects a \r\n                                WHERE a.object_type IN ('PROCEDURE', 'PACKAGE') \r\n                                ORDER BY a.object_name";

		// Token: 0x04000275 RID: 629
		private const string TABLE_COLUMN_SQL = "SELECT user, a.table_name, a.column_name, a.column_id, a.data_default,        a.nullable, a.data_type, a.char_length, a.data_precision, a.data_scale   FROM user_tab_columns a  WHERE a.table_name = :tableName";

		// Token: 0x04000276 RID: 630
		private const string TABLE_SQL = "SELECT a.table_name AS Name FROM user_tables a";

		// Token: 0x04000277 RID: 631
		private const string VIEW_SQL = "SELECT a.view_name AS Name FROM user_views a";
	}
}
