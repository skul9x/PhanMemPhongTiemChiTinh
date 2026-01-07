using System;
using System.Collections;
using System.Data;
using MySql.Data.MySqlClient;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the MySqlInnoDBDataProvider class
	/// </summary>
	// Token: 0x02000005 RID: 5
	public class MySqlInnoDBDataProvider : MySqlDataProvider
	{
		/// <summary>
		/// Gets the name of the foreign key table.
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <returns></returns>
		// Token: 0x060000CD RID: 205 RVA: 0x0000500C File Offset: 0x0000320C
		public override string GetForeignKeyTableName(string fkColumnName)
		{
			string result = string.Empty;
			if (MySqlDataProvider.SupportsInformationSchema(this.GetDatabaseVersion(this.Name)))
			{
				string cmdText = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE COLUMN_NAME = ?ColumnName AND CONSTRAINT_NAME = 'PRIMARY' AND TABLE_SCHEMA = ?DatabaseName";
				using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
				{
					MySqlCommand mySqlCommand = new MySqlCommand(cmdText);
					mySqlCommand.CommandType = CommandType.Text;
					mySqlCommand.Connection = (MySqlConnection)automaticConnectionScope.Connection;
					mySqlCommand.Parameters.AddWithValue("?ColumnName", fkColumnName);
					mySqlCommand.Parameters.AddWithValue("?DatabaseName", mySqlCommand.Connection.Database);
					object obj = mySqlCommand.ExecuteScalar();
					if (obj != null)
					{
						result = obj.ToString();
					}
				}
			}
			return result;
		}

		/// <summary>
		/// Gets the name of the foreign key table.
		/// </summary>
		/// <param name="fkColumnName">Name of the fk column.</param>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x060000CE RID: 206 RVA: 0x000050C0 File Offset: 0x000032C0
		public override string GetForeignKeyTableName(string fkColumnName, string tableName)
		{
			string result = string.Empty;
			if (MySqlDataProvider.SupportsInformationSchema(this.GetDatabaseVersion(this.Name)))
			{
				string cmdText = "SELECT REFERENCED_TABLE_NAME FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE COLUMN_NAME = ?ColumnName AND TABLE_NAME = ?TableName AND TABLE_SCHEMA = ?DatabaseName";
				using (AutomaticConnectionScope automaticConnectionScope = new AutomaticConnectionScope(this))
				{
					MySqlCommand mySqlCommand = new MySqlCommand(cmdText);
					mySqlCommand.CommandType = CommandType.Text;
					mySqlCommand.Connection = (MySqlConnection)automaticConnectionScope.Connection;
					mySqlCommand.Parameters.AddWithValue("?ColumnName", fkColumnName);
					mySqlCommand.Parameters.AddWithValue("?TableName", tableName);
					mySqlCommand.Parameters.AddWithValue("?DatabaseName", mySqlCommand.Connection.Database);
					object obj = mySqlCommand.ExecuteScalar();
					if (obj != null)
					{
						result = obj.ToString();
					}
				}
			}
			return result;
		}

		/// <summary>
		/// Reloads the cached schema
		/// </summary>
		// Token: 0x060000CF RID: 207 RVA: 0x00005188 File Offset: 0x00003388
		public override void ReloadSchema()
		{
		}

		/// <summary>
		/// Gets the table schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="tableType">Type of the table.</param>
		/// <returns></returns>
		// Token: 0x060000D0 RID: 208 RVA: 0x0000518C File Offset: 0x0000338C
		public override TableSchema.Table GetTableSchema(string tableName, TableType tableType)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(base.DefaultConnectionString);
			if (MySqlInnoDBDataProvider.dsColumns.Tables[this.Name] == null)
			{
				lock (MySqlInnoDBDataProvider._lockColumns)
				{
					QueryCommand queryCommand = new QueryCommand("SELECT\r\n      TABLE_SCHEMA as `Database`,\r\n      TABLE_NAME as TableName,\r\n      COLUMN_NAME as ColumnName,\r\n      ORDINAL_POSITION as OrdinalPosition,\r\n      COLUMN_DEFAULT as DefaultSetting,\r\n      IS_NULLABLE as IsNullable,\r\n      DATA_TYPE as DataType,\r\n      CHARACTER_MAXIMUM_LENGTH as MaxLength,\r\n      IF(EXTRA = 'auto_increment', 1, 0) as IsIdentity\r\nFROM\r\n      INFORMATION_SCHEMA.COLUMNS\r\nWHERE\r\n      TABLE_SCHEMA = ?DatabaseName\r\nORDER BY\r\n      OrdinalPosition ASC", this.Name);
					queryCommand.Parameters.Add("?DatabaseName", mySqlConnection.Database, DbType.AnsiString);
					DataTable dataTable = new DataTable(this.Name);
					dataTable.Load(this.GetReader(queryCommand));
					MySqlInnoDBDataProvider.dsColumns.Tables.Add(dataTable);
				}
			}
			DataRow[] array = MySqlInnoDBDataProvider.dsColumns.Tables[this.Name].Select("TableName ='" + tableName + "'", "OrdinalPosition ASC");
			if (array.Length == 0)
			{
				return null;
			}
			TableSchema.TableColumnCollection tableColumnCollection = new TableSchema.TableColumnCollection();
			TableSchema.Table table = new TableSchema.Table(tableName, tableType, this);
			table.ForeignKeys = new TableSchema.ForeignKeyTableCollection();
			for (int i = 0; i < array.Length; i++)
			{
				string dataType = array[i]["DataType"].ToString().ToLower();
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = array[i]["ColumnName"].ToString();
				tableColumn.DataType = this.GetDbType(dataType);
				if (base.SetPropertyDefaultsFromDatabase && array[i]["DefaultSetting"] != DBNull.Value && array[i]["DefaultSetting"].ToString() != "\0")
				{
					tableColumn.DefaultSetting = array[i]["DefaultSetting"].ToString().Trim();
				}
				bool autoIncrement;
				if (!bool.TryParse(array[i]["IsIdentity"].ToString(), out autoIncrement))
				{
					autoIncrement = Convert.ToBoolean(array[i]["IsIdentity"]);
				}
				tableColumn.AutoIncrement = autoIncrement;
				int maxLength;
				int.TryParse(array[i]["MaxLength"].ToString(), out maxLength);
				tableColumn.MaxLength = maxLength;
				tableColumn.IsNullable = (array[i]["IsNullable"].ToString() == "YES");
				tableColumnCollection.Add(tableColumn);
			}
			if (MySqlInnoDBDataProvider.dsIndex.Tables[this.Name] == null)
			{
				lock (MySqlInnoDBDataProvider._lockIndex)
				{
					QueryCommand queryCommand2 = new QueryCommand("SELECT\r\n      tc.table_name as TableName,\r\n      tc.table_schema as Owner,\r\n      kc.column_name as ColumnName,\r\n      tc.constraint_type as ConstraintType,\r\n      tc.constraint_name as ConstraintName\r\nFROM\r\n      INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc\r\n      INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE kc\r\n            ON tc.table_schema = kc.table_schema\r\n            AND tc.table_name = kc.table_name\r\n            AND tc.constraint_name = kc.constraint_name\r\nWHERE\r\n       tc.table_schema = ?DatabaseName", this.Name);
					queryCommand2.Parameters.Add("?DatabaseName", mySqlConnection.Database, DbType.AnsiString);
					DataTable dataTable2 = new DataTable(this.Name);
					dataTable2.Load(this.GetReader(queryCommand2));
					MySqlInnoDBDataProvider.dsIndex.Tables.Add(dataTable2);
				}
			}
			DataRow[] array2 = MySqlInnoDBDataProvider.dsIndex.Tables[this.Name].Select("TableName = '" + tableName + "'");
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
			}
			if (MySqlInnoDBDataProvider.dsPK.Tables[this.Name] == null)
			{
				lock (MySqlInnoDBDataProvider._lockPK)
				{
					QueryCommand queryCommand3 = new QueryCommand("SELECT\r\n      referenced_table_name as PK_TABLE,\r\n      table_name as FK_TABLE,\r\n      column_name as FK_COLUMN\r\nFROM\r\n      INFORMATION_SCHEMA.KEY_COLUMN_USAGE\r\nWHERE\r\n      TABLE_SCHEMA = ?DatabaseName\r\n      AND REFERENCED_TABLE_NAME IS NOT NULL", this.Name);
					queryCommand3.Parameters.Add("?DatabaseName", mySqlConnection.Database, DbType.AnsiString);
					DataTable dataTable3 = new DataTable(this.Name);
					dataTable3.Load(this.GetReader(queryCommand3));
					MySqlInnoDBDataProvider.dsPK.Tables.Add(dataTable3);
				}
			}
			DataRow[] array3 = MySqlInnoDBDataProvider.dsPK.Tables[this.Name].Select("PK_Table ='" + tableName + "'");
			for (int k = 0; k < array3.Length; k++)
			{
				string columnName2 = array3[k]["FK_Column"].ToString();
				string tableName2 = array3[k]["FK_Table"].ToString();
				TableSchema.PrimaryKeyTable primaryKeyTable = new TableSchema.PrimaryKeyTable(this);
				primaryKeyTable.ColumnName = columnName2;
				primaryKeyTable.TableName = tableName2;
				table.PrimaryKeyTables.Add(primaryKeyTable);
			}
			if (MySqlInnoDBDataProvider.dsFK.Tables[this.Name] == null)
			{
				lock (MySqlInnoDBDataProvider._lockFK)
				{
					QueryCommand queryCommand4 = new QueryCommand("SELECT\r\n      table_name as FK_TABLE,\r\n      referenced_column_name as PK_COLUMN,\r\n      referenced_table_name as PK_TABLE,\r\n      column_name as FK_Column,\r\n      constraint_name as CONSTRAINT_NAME\r\n\r\nFROM\r\n      INFORMATION_SCHEMA.KEY_COLUMN_USAGE\r\nWHERE\r\n      TABLE_SCHEMA = ?DatabaseName\r\n      AND REFERENCED_TABLE_NAME IS NOT NULL", this.Name);
					queryCommand4.Parameters.Add("?DatabaseName", mySqlConnection.Database, DbType.AnsiString);
					DataTable dataTable4 = new DataTable(this.Name);
					dataTable4.Load(this.GetReader(queryCommand4));
					MySqlInnoDBDataProvider.dsFK.Tables.Add(dataTable4);
				}
			}
			DataRow[] array4 = MySqlInnoDBDataProvider.dsFK.Tables[this.Name].Select("FK_Table ='" + tableName + "'");
			ArrayList arrayList = new ArrayList();
			for (int l = 0; l < array4.Length; l++)
			{
				string text = array4[l]["Constraint_Name"].ToString();
				if (!arrayList.Contains(text))
				{
					arrayList.Add(text);
					string columnName3 = array4[l]["FK_Column"].ToString();
					string text2 = this.CorrectTableCasing(array4[l]["PK_Table"].ToString(), mySqlConnection.Database);
					TableSchema.TableColumn column2 = tableColumnCollection.GetColumn(columnName3);
					if (column2 != null)
					{
						column2.ForeignKeyTableName = text2;
						TableSchema.ForeignKeyTable foreignKeyTable = new TableSchema.ForeignKeyTable(this);
						foreignKeyTable.ColumnName = columnName3;
						foreignKeyTable.TableName = text2;
						table.ForeignKeys.Add(foreignKeyTable);
					}
				}
			}
			if (MySqlInnoDBDataProvider.dsManyToManyCheck.Tables[this.Name] == null)
			{
				lock (MySqlInnoDBDataProvider._lockManyToManyCheck)
				{
					QueryCommand queryCommand5 = new QueryCommand("SELECT \r\n    FK.TABLE_NAME FK_Table, \r\n    KC.COLUMN_NAME FK_Column,\r\n    KC.REFERENCED_TABLE_NAME PK_Table,\r\n    KC.REFERENCED_COLUMN_NAME PK_Column,     \r\n    FK.CONSTRAINT_NAME  Constraint_Name    \r\nFROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK  \r\nINNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE KC ON KC.CONSTRAINT_NAME  = FK.CONSTRAINT_NAME\r\nAND KC.TABLE_NAME = FK.TABLE_NAME AND KC.TABLE_SCHEMA = FK.TABLE_SCHEMA\r\nAND FK.TABLE_SCHEMA = ?DatabaseName\r\nAND FK.CONSTRAINT_TYPE = 'FOREIGN KEY'\r\nJOIN    (\r\n        SELECT tc.TABLE_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc\r\n        JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu ON tc.Constraint_name = kcu.Constraint_Name AND kcu.TABLE_NAME = tc.TABLE_NAME AND kcu.TABLE_SCHEMA = tc.TABLE_SCHEMA\r\n        AND tc.Constraint_Type = 'PRIMARY KEY' \r\n        AND tc.TABLE_SCHEMA = ?DatabaseName\r\n        JOIN \r\n        (\r\n            SELECT tc1.Table_Name, kcu1.Column_Name AS Column_Name FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc1\r\n            JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu1 ON tc1.Constraint_name = kcu1.Constraint_Name AND kcu1.TABLE_NAME = tc1.TABLE_NAME AND kcu1.TABLE_SCHEMA = tc1.TABLE_SCHEMA\r\n            AND tc1.Constraint_Type = 'FOREIGN KEY' \r\n            AND tc1.TABLE_SCHEMA = ?DatabaseName\r\n        ) \r\n        AS t ON t.Table_Name = tc.table_Name AND t.Column_Name = kcu.Column_Name  \r\n       \r\n        GROUP BY tc.Constraint_Name, tc.Table_Name HAVING COUNT(*) > 1\r\n        ) AS ManyMany ON ManyMany.TABLE_NAME = FK.TABLE_NAME", this.Name);
					queryCommand5.Parameters.Add("?DatabaseName", mySqlConnection.Database, DbType.AnsiString);
					DataTable dataTable5 = new DataTable(this.Name);
					dataTable5.Load(this.GetReader(queryCommand5));
					MySqlInnoDBDataProvider.dsManyToManyCheck.Tables.Add(dataTable5);
				}
			}
			DataRow[] array5 = MySqlInnoDBDataProvider.dsManyToManyCheck.Tables[this.Name].Select("PK_Table = '" + tableName + "'");
			if (array5.Length > 0)
			{
				for (int m = 0; m < array5.Length; m++)
				{
					string text3 = array5[m]["FK_Table"].ToString();
					string mapTableLocalTableKeyColumn = array5[m]["FK_Column"].ToString();
					if (MySqlInnoDBDataProvider.dsManyToManyMap.Tables[this.Name] == null)
					{
						lock (MySqlInnoDBDataProvider._lockManyToManyMap)
						{
							QueryCommand queryCommand6 = new QueryCommand("SELECT \r\n    FK.TABLE_NAME FK_Table, \r\n    KC.COLUMN_NAME FK_Column,\r\n    KC.REFERENCED_TABLE_NAME PK_Table,\r\n    KC.REFERENCED_COLUMN_NAME PK_Column,     \r\n    FK.CONSTRAINT_NAME  Constraint_Name    \r\nFROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK  \r\nINNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE KC ON KC.CONSTRAINT_NAME  = FK.CONSTRAINT_NAME\r\nAND KC.TABLE_NAME = FK.TABLE_NAME AND KC.TABLE_SCHEMA = FK.TABLE_SCHEMA\r\nAND FK.TABLE_SCHEMA = ?DatabaseName\r\nAND FK.CONSTRAINT_TYPE = 'FOREIGN KEY'\r\n", this.Name);
							queryCommand6.Parameters.Add("?DatabaseName", mySqlConnection.Database, DbType.AnsiString);
							DataTable dataTable6 = new DataTable(this.Name);
							dataTable6.Load(this.GetReader(queryCommand6));
							MySqlInnoDBDataProvider.dsManyToManyMap.Tables.Add(dataTable6);
						}
					}
					DataRow[] array6 = MySqlInnoDBDataProvider.dsManyToManyMap.Tables[this.Name].Select(string.Concat(new string[]
					{
						"FK_Table = '",
						text3,
						"' AND PK_Table <> '",
						tableName,
						"'"
					}));
					for (int n = 0; n < array6.Length; n++)
					{
						TableSchema.ManyToManyRelationship manyToManyRelationship = new TableSchema.ManyToManyRelationship(text3, table.Provider);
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
		/// Hack for windows on mysql and the fact that it does
		/// not keep casing in some fields of the information_schema
		/// </summary>
		/// <param name="TableName">Name of the table.</param>
		/// <param name="DatabaseName">Name of the database.</param>
		/// <returns></returns>
		// Token: 0x060000D1 RID: 209 RVA: 0x00005A4C File Offset: 0x00003C4C
		private string CorrectTableCasing(string TableName, string DatabaseName)
		{
			if (MySqlInnoDBDataProvider.dsTables.Tables[this.Name] == null)
			{
				QueryCommand queryCommand = new QueryCommand("SELECT\r\n      TABLE_NAME as Table_Name\r\nFROM\r\n      INFORMATION_SCHEMA.TABLES\r\nWHERE\r\n      TABLE_SCHEMA = ?DatabaseName", this.Name);
				queryCommand.Parameters.Add("?DatabaseName", DatabaseName, DbType.AnsiString);
				DataTable dataTable = new DataTable(this.Name);
				dataTable.Load(this.GetReader(queryCommand));
				MySqlInnoDBDataProvider.dsTables.Tables.Add(dataTable);
			}
			DataRow[] array = MySqlInnoDBDataProvider.dsTables.Tables[this.Name].Select("Table_Name ='" + TableName + "'");
			if (array.Length == 1)
			{
				return array[0]["Table_Name"].ToString();
			}
			return TableName;
		}

		// Token: 0x0400002D RID: 45
		private const string ALL_TABLE_COLUMNS_SQL = "SELECT\r\n      TABLE_SCHEMA as `Database`,\r\n      TABLE_NAME as TableName,\r\n      COLUMN_NAME as ColumnName,\r\n      ORDINAL_POSITION as OrdinalPosition,\r\n      COLUMN_DEFAULT as DefaultSetting,\r\n      IS_NULLABLE as IsNullable,\r\n      DATA_TYPE as DataType,\r\n      CHARACTER_MAXIMUM_LENGTH as MaxLength,\r\n      IF(EXTRA = 'auto_increment', 1, 0) as IsIdentity\r\nFROM\r\n      INFORMATION_SCHEMA.COLUMNS\r\nWHERE\r\n      TABLE_SCHEMA = ?DatabaseName\r\nORDER BY\r\n      OrdinalPosition ASC";

		// Token: 0x0400002E RID: 46
		private const string ALL_TABLE_FOREIGN_TABLES = "SELECT\r\n      table_name as FK_TABLE,\r\n      referenced_column_name as PK_COLUMN,\r\n      referenced_table_name as PK_TABLE,\r\n      column_name as FK_Column,\r\n      constraint_name as CONSTRAINT_NAME\r\n\r\nFROM\r\n      INFORMATION_SCHEMA.KEY_COLUMN_USAGE\r\nWHERE\r\n      TABLE_SCHEMA = ?DatabaseName\r\n      AND REFERENCED_TABLE_NAME IS NOT NULL";

		// Token: 0x0400002F RID: 47
		private const string ALL_TABLE_INDEXES_SQL = "SELECT\r\n      tc.table_name as TableName,\r\n      tc.table_schema as Owner,\r\n      kc.column_name as ColumnName,\r\n      tc.constraint_type as ConstraintType,\r\n      tc.constraint_name as ConstraintName\r\nFROM\r\n      INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc\r\n      INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE kc\r\n            ON tc.table_schema = kc.table_schema\r\n            AND tc.table_name = kc.table_name\r\n            AND tc.constraint_name = kc.constraint_name\r\nWHERE\r\n       tc.table_schema = ?DatabaseName";

		// Token: 0x04000030 RID: 48
		private const string ALL_TABLE_PRIMARY_TABLES = "SELECT\r\n      referenced_table_name as PK_TABLE,\r\n      table_name as FK_TABLE,\r\n      column_name as FK_COLUMN\r\nFROM\r\n      INFORMATION_SCHEMA.KEY_COLUMN_USAGE\r\nWHERE\r\n      TABLE_SCHEMA = ?DatabaseName\r\n      AND REFERENCED_TABLE_NAME IS NOT NULL";

		// Token: 0x04000031 RID: 49
		private const string ALL_TABLES_SQL = "SELECT\r\n      TABLE_NAME as Table_Name\r\nFROM\r\n      INFORMATION_SCHEMA.TABLES\r\nWHERE\r\n      TABLE_SCHEMA = ?DatabaseName";

		// Token: 0x04000032 RID: 50
		private const string MANY_TO_MANY_CHECK_ALL = "SELECT \r\n    FK.TABLE_NAME FK_Table, \r\n    KC.COLUMN_NAME FK_Column,\r\n    KC.REFERENCED_TABLE_NAME PK_Table,\r\n    KC.REFERENCED_COLUMN_NAME PK_Column,     \r\n    FK.CONSTRAINT_NAME  Constraint_Name    \r\nFROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK  \r\nINNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE KC ON KC.CONSTRAINT_NAME  = FK.CONSTRAINT_NAME\r\nAND KC.TABLE_NAME = FK.TABLE_NAME AND KC.TABLE_SCHEMA = FK.TABLE_SCHEMA\r\nAND FK.TABLE_SCHEMA = ?DatabaseName\r\nAND FK.CONSTRAINT_TYPE = 'FOREIGN KEY'\r\nJOIN    (\r\n        SELECT tc.TABLE_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc\r\n        JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu ON tc.Constraint_name = kcu.Constraint_Name AND kcu.TABLE_NAME = tc.TABLE_NAME AND kcu.TABLE_SCHEMA = tc.TABLE_SCHEMA\r\n        AND tc.Constraint_Type = 'PRIMARY KEY' \r\n        AND tc.TABLE_SCHEMA = ?DatabaseName\r\n        JOIN \r\n        (\r\n            SELECT tc1.Table_Name, kcu1.Column_Name AS Column_Name FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc1\r\n            JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu1 ON tc1.Constraint_name = kcu1.Constraint_Name AND kcu1.TABLE_NAME = tc1.TABLE_NAME AND kcu1.TABLE_SCHEMA = tc1.TABLE_SCHEMA\r\n            AND tc1.Constraint_Type = 'FOREIGN KEY' \r\n            AND tc1.TABLE_SCHEMA = ?DatabaseName\r\n        ) \r\n        AS t ON t.Table_Name = tc.table_Name AND t.Column_Name = kcu.Column_Name  \r\n       \r\n        GROUP BY tc.Constraint_Name, tc.Table_Name HAVING COUNT(*) > 1\r\n        ) AS ManyMany ON ManyMany.TABLE_NAME = FK.TABLE_NAME";

		// Token: 0x04000033 RID: 51
		private const string MANY_TO_MANY_FOREIGN_MAP_ALL = "SELECT \r\n    FK.TABLE_NAME FK_Table, \r\n    KC.COLUMN_NAME FK_Column,\r\n    KC.REFERENCED_TABLE_NAME PK_Table,\r\n    KC.REFERENCED_COLUMN_NAME PK_Column,     \r\n    FK.CONSTRAINT_NAME  Constraint_Name    \r\nFROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK  \r\nINNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE KC ON KC.CONSTRAINT_NAME  = FK.CONSTRAINT_NAME\r\nAND KC.TABLE_NAME = FK.TABLE_NAME AND KC.TABLE_SCHEMA = FK.TABLE_SCHEMA\r\nAND FK.TABLE_SCHEMA = ?DatabaseName\r\nAND FK.CONSTRAINT_TYPE = 'FOREIGN KEY'\r\n";

		// Token: 0x04000034 RID: 52
		private static readonly object _lockColumns = new object();

		// Token: 0x04000035 RID: 53
		private static readonly object _lockFK = new object();

		// Token: 0x04000036 RID: 54
		private static readonly object _lockIndex = new object();

		// Token: 0x04000037 RID: 55
		private static readonly object _lockManyToManyCheck = new object();

		// Token: 0x04000038 RID: 56
		private static readonly object _lockManyToManyMap = new object();

		// Token: 0x04000039 RID: 57
		private static readonly object _lockPK = new object();

		// Token: 0x0400003A RID: 58
		private static readonly DataSet dsColumns = new DataSet();

		// Token: 0x0400003B RID: 59
		private static readonly DataSet dsFK = new DataSet();

		// Token: 0x0400003C RID: 60
		private static readonly DataSet dsIndex = new DataSet();

		// Token: 0x0400003D RID: 61
		private static readonly DataSet dsManyToManyCheck = new DataSet();

		// Token: 0x0400003E RID: 62
		private static readonly DataSet dsManyToManyMap = new DataSet();

		// Token: 0x0400003F RID: 63
		private static readonly DataSet dsPK = new DataSet();

		// Token: 0x04000040 RID: 64
		private static readonly DataSet dsTables = new DataSet();
	}
}
