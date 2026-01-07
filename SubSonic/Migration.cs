using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SubSonic
{
	/// <summary>
	/// Encapsulates a migration
	/// </summary>
	// Token: 0x0200009D RID: 157
	public class Migration : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Migration" /> class.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x060008B2 RID: 2226 RVA: 0x00029B4C File Offset: 0x00027D4C
		public Migration(string providerName)
		{
			this.Provider = DataService.Providers[providerName];
			this.migrateOnDispose = true;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Migration" /> class.
		/// </summary>
		// Token: 0x060008B3 RID: 2227 RVA: 0x00029B77 File Offset: 0x00027D77
		protected Migration()
		{
			if (DataService.Providers.Count > 0)
			{
				this.Provider = DataService.Provider;
				return;
			}
			throw new InvalidOperationException("No providers are setup - check your config file and make sure at least is one provider is set for this migration");
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00029BB0 File Offset: 0x00027DB0
		private void AddMigrationStep(Migration.MigrationStepType stepType, TableSchema.Table table)
		{
			Migration.MigrationStep migrationStep = new Migration.MigrationStep(stepType);
			migrationStep.Table = table;
			this.steps.Add(migrationStep);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00029BD8 File Offset: 0x00027DD8
		private void AddMigrationStep(Migration.MigrationStepType stepType, TableSchema.TableColumn col1, TableSchema.TableColumn col2)
		{
			Migration.MigrationStep migrationStep = new Migration.MigrationStep(stepType);
			migrationStep.Column = col1;
			migrationStep.Column2 = col2;
			this.steps.Add(migrationStep);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00029C08 File Offset: 0x00027E08
		private void AddMigrationStep(Migration.MigrationStepType stepType, TableSchema.Table table, TableSchema.TableColumn column)
		{
			Migration.MigrationStep migrationStep = new Migration.MigrationStep(stepType);
			migrationStep.Table = table;
			migrationStep.Column = column;
			this.steps.Add(migrationStep);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00029C38 File Offset: 0x00027E38
		private void AddMigrationSql(string sql)
		{
			Migration.MigrationStep migrationStep = new Migration.MigrationStep(Migration.MigrationStepType.ExecuteSql);
			migrationStep.Sql = sql;
			this.steps.Add(migrationStep);
		}

		/// <summary>
		/// Adds the SubSonic state columns.
		/// </summary>
		/// <param name="table">The table to which the columns will be added.</param>
		// Token: 0x060008B8 RID: 2232 RVA: 0x00029C60 File Offset: 0x00027E60
		public void AddSubSonicStateColumns(TableSchema.Table table)
		{
			table.AddColumn("CreatedOn", DbType.DateTime, 0, false, "getdate()");
			table.AddColumn("ModifiedOn", DbType.DateTime, 0, false, "getdate()");
			table.AddColumn("CreatedBy", DbType.String);
			table.AddColumn("ModifiedBy", DbType.String);
		}

		/// <summary>
		/// Gets an existing tableschema
		/// </summary>
		/// <param name="tableName">The name of the table</param>
		/// <returns>TableSchema.Table</returns>
		// Token: 0x060008B9 RID: 2233 RVA: 0x00029CAD File Offset: 0x00027EAD
		public TableSchema.Table GetTable(string tableName)
		{
			return this.GetTable(tableName, DataService.Provider.Name);
		}

		/// <summary>
		/// Gets an existing tableschema
		/// </summary>
		/// <param name="tableName">The name of the table</param>
		/// <param name="providerName">The name of the provider</param>
		/// <returns>TableSchema.Table</returns>
		// Token: 0x060008BA RID: 2234 RVA: 0x00029CC0 File Offset: 0x00027EC0
		public TableSchema.Table GetTable(string tableName, string providerName)
		{
			TableSchema.Table tableSchema = DataService.Providers[providerName].GetTableSchema(tableName, TableType.Table);
			if (tableSchema == null)
			{
				throw new InvalidOperationException("Cannot find table " + tableName + " in the DB with provider " + providerName);
			}
			return tableSchema;
		}

		/// <summary>
		/// Creates a new table
		/// </summary>
		/// <param name="tableName">Name of table to create</param>
		/// <returns>An empty table schema object.</returns>
		// Token: 0x060008BB RID: 2235 RVA: 0x00029CFC File Offset: 0x00027EFC
		public TableSchema.Table CreateTable(string tableName)
		{
			TableSchema.Table table = new TableSchema.Table(tableName);
			this.AddMigrationStep(Migration.MigrationStepType.CreateTable, table);
			return table;
		}

		/// <summary>
		/// Creates a new table with a default integer primary key called "id"
		/// </summary>
		/// <param name="tableName">Name of table to create</param>
		/// <returns>An empty table schema object.</returns>
		// Token: 0x060008BC RID: 2236 RVA: 0x00029D19 File Offset: 0x00027F19
		public TableSchema.Table CreateTableWithKey(string tableName)
		{
			return this.CreateTableWithKey(tableName, "id");
		}

		/// <summary>
		/// Creates a new table with a default integer primary key with the supplied name
		/// </summary>
		/// <param name="tableName">Name of table to create</param>
		/// <param name="keyName">Name of primary key</param>
		/// <returns>An empty table schema object.</returns>
		// Token: 0x060008BD RID: 2237 RVA: 0x00029D28 File Offset: 0x00027F28
		public TableSchema.Table CreateTableWithKey(string tableName, string keyName)
		{
			TableSchema.Table table = new TableSchema.Table(tableName);
			table.AddPrimaryKeyColumn(keyName);
			this.AddMigrationStep(Migration.MigrationStepType.CreateTable, table);
			return table;
		}

		/// <summary>
		/// Creates a foreign key between the supplied columns
		/// </summary>
		// Token: 0x060008BE RID: 2238 RVA: 0x00029D4C File Offset: 0x00027F4C
		public void CreateForeignKey(TableSchema.TableColumn oneTable, TableSchema.TableColumn manyTable)
		{
			this.AddMigrationStep(Migration.MigrationStepType.AddForeignKey, oneTable, manyTable);
		}

		/// <summary>
		/// Removes a foreign key from the dB
		/// </summary>
		// Token: 0x060008BF RID: 2239 RVA: 0x00029D57 File Offset: 0x00027F57
		public void DropForeignKey(TableSchema.TableColumn from, TableSchema.TableColumn to)
		{
			this.AddMigrationStep(Migration.MigrationStepType.DropForeignKey, from, to);
		}

		/// <summary>
		/// Drops a table
		/// </summary>
		/// <param name="tableName">Name of table to drop</param>        
		// Token: 0x060008C0 RID: 2240 RVA: 0x00029D64 File Offset: 0x00027F64
		public void DropTable(string tableName)
		{
			TableSchema.Table tableSchema = this.Provider.GetTableSchema(tableName, TableType.Table);
			if (tableSchema == null)
			{
				throw new ArgumentException("Unknown table name " + tableName);
			}
			this.AddMigrationStep(Migration.MigrationStepType.DropTable, tableSchema);
		}

		/// <summary>
		/// Adds the column.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column to add.</param>
		/// <param name="dbType">Type of the db.</param>
		// Token: 0x060008C1 RID: 2241 RVA: 0x00029D9C File Offset: 0x00027F9C
		public void AddColumn(string tableName, string columnName, DbType dbType)
		{
			int length = 0;
			if (dbType == DbType.String)
			{
				length = 64;
			}
			this.AddColumn(tableName, columnName, dbType, length, true, string.Empty);
		}

		/// <summary>
		/// Adds the column.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column to add.</param>        
		/// <param name="dbType">Type of the db.</param>
		/// <param name="length">The length.</param>
		// Token: 0x060008C2 RID: 2242 RVA: 0x00029DC3 File Offset: 0x00027FC3
		public void AddColumn(string tableName, string columnName, DbType dbType, int length)
		{
			this.AddColumn(tableName, columnName, dbType, length, true, string.Empty);
		}

		/// <summary>
		/// Adds the column.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column to add.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="length">The length.</param>
		/// <param name="nullable">if set to <c>true</c> [nullable].</param>
		// Token: 0x060008C3 RID: 2243 RVA: 0x00029DD6 File Offset: 0x00027FD6
		public void AddColumn(string tableName, string columnName, DbType dbType, int length, bool nullable)
		{
			this.AddColumn(tableName, columnName, dbType, length, nullable, string.Empty);
		}

		/// <summary>
		/// Adds the column.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column to add.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="length">The length.</param>
		/// <param name="nullable">if set to <c>true</c> [nullable].</param>
		/// <param name="defaultValue">The default value.</param>
		// Token: 0x060008C4 RID: 2244 RVA: 0x00029DEC File Offset: 0x00027FEC
		public void AddColumn(string tableName, string columnName, DbType dbType, int length, bool nullable, string defaultValue)
		{
			TableSchema.Table tableSchema = this.Provider.GetTableSchema(tableName, TableType.Table);
			if (tableSchema == null)
			{
				throw new ArgumentException("Unknown table name " + tableName);
			}
			tableSchema.AddColumn(columnName, dbType, length, nullable, defaultValue);
			TableSchema.TableColumn column = tableSchema.GetColumn(columnName);
			this.AddMigrationStep(Migration.MigrationStepType.AddColumn, tableSchema, column);
		}

		/// <summary>
		/// Alters the column.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column to add.</param>
		/// <param name="dbType">Type of the db.</param>
		// Token: 0x060008C5 RID: 2245 RVA: 0x00029E3C File Offset: 0x0002803C
		public void AlterColumn(string tableName, string columnName, DbType dbType)
		{
			int length = 0;
			if (dbType == DbType.String)
			{
				length = 64;
			}
			this.AlterColumn(tableName, columnName, dbType, length, true, string.Empty);
		}

		/// <summary>
		/// Alters the column.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column to add.</param>        
		/// <param name="dbType">Type of the db.</param>
		/// <param name="length">The length.</param>
		// Token: 0x060008C6 RID: 2246 RVA: 0x00029E63 File Offset: 0x00028063
		public void AlterColumn(string tableName, string columnName, DbType dbType, int length)
		{
			this.AlterColumn(tableName, columnName, dbType, length, true, string.Empty);
		}

		/// <summary>
		/// Alters the column.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column to add.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="length">The length.</param>
		/// <param name="nullable">if set to <c>true</c> [nullable].</param>
		// Token: 0x060008C7 RID: 2247 RVA: 0x00029E76 File Offset: 0x00028076
		public void AlterColumn(string tableName, string columnName, DbType dbType, int length, bool nullable)
		{
			this.AlterColumn(tableName, columnName, dbType, length, nullable, string.Empty);
		}

		/// <summary>
		/// Alters the column.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column to add.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="length">The length.</param>
		/// <param name="nullable">if set to <c>true</c> [nullable].</param>
		/// <param name="defaultValue">The default value.</param>
		// Token: 0x060008C8 RID: 2248 RVA: 0x00029E8C File Offset: 0x0002808C
		public void AlterColumn(string tableName, string columnName, DbType dbType, int length, bool nullable, string defaultValue)
		{
			TableSchema.Table tableSchema = this.Provider.GetTableSchema(tableName, TableType.Table);
			if (tableSchema == null)
			{
				throw new ArgumentException("Unknown table " + tableName);
			}
			TableSchema.TableColumn column = tableSchema.GetColumn(columnName);
			if (column == null)
			{
				throw new ArgumentException("Unknown column " + columnName);
			}
			column.DataType = dbType;
			column.MaxLength = length;
			column.IsNullable = nullable;
			column.DefaultSetting = defaultValue;
			this.AddMigrationStep(Migration.MigrationStepType.AlterColumn, tableSchema, column);
		}

		/// <summary>
		/// Removes the column named columnName from the table named tableName.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="columnName">Name of the column to remove.</param>
		// Token: 0x060008C9 RID: 2249 RVA: 0x00029F00 File Offset: 0x00028100
		public void RemoveColumn(string tableName, string columnName)
		{
			TableSchema.Table tableSchema = this.Provider.GetTableSchema(tableName, TableType.Table);
			if (tableSchema == null)
			{
				throw new ArgumentException("Unknown table name " + tableName);
			}
			TableSchema.TableColumn column = tableSchema.GetColumn(columnName);
			this.AddMigrationStep(Migration.MigrationStepType.DropColumn, tableSchema, column);
		}

		/// <summary>
		/// Executes the passed in sql directly.  Be careful as the sql is executed directly, without any
		/// any checking for sql injection.
		///
		/// NOTE: Be very careful of DB-specific sql when using Execute().
		/// </summary>
		/// <param name="sql">The sql to execute.</param>
		// Token: 0x060008CA RID: 2250 RVA: 0x00029F40 File Offset: 0x00028140
		public void Execute(string sql)
		{
			this.AddMigrationSql(sql);
		}

		/// <summary>
		/// Ups this instance.
		/// </summary>
		// Token: 0x060008CB RID: 2251 RVA: 0x00029F49 File Offset: 0x00028149
		public virtual void Up()
		{
		}

		/// <summary>
		/// Downs this instance.
		/// </summary>
		// Token: 0x060008CC RID: 2252 RVA: 0x00029F4B File Offset: 0x0002814B
		public virtual void Down()
		{
		}

		/// <summary>
		/// Builds the SQL statement.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060008CD RID: 2253 RVA: 0x00029F50 File Offset: 0x00028150
		public string BuildSqlStatement(Migration.MigrationDirection direction)
		{
			if (this.Provider == null)
			{
				this.Provider = DataService.Provider;
			}
			ISqlGenerator generator = DataService.GetGenerator(this.Provider);
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.migrateOnDispose)
			{
				this.steps.Clear();
				switch (direction)
				{
				case Migration.MigrationDirection.Up:
					this.Up();
					break;
				case Migration.MigrationDirection.Down:
					this.Down();
					break;
				}
			}
			foreach (Migration.MigrationStep migrationStep in this.steps)
			{
				switch (migrationStep.StepType)
				{
				case Migration.MigrationStepType.CreateTable:
					if (migrationStep.Table.PrimaryKey == null)
					{
						migrationStep.Table.AddPrimaryKeyColumn();
					}
					stringBuilder.Append(generator.BuildCreateTableStatement(migrationStep.Table));
					break;
				case Migration.MigrationStepType.DropTable:
					stringBuilder.Append(generator.BuildDropTableStatement(migrationStep.Table));
					break;
				case Migration.MigrationStepType.AddForeignKey:
					stringBuilder.Append(generator.BuildForeignKeyStatement(migrationStep.Column, migrationStep.Column2));
					break;
				case Migration.MigrationStepType.DropForeignKey:
					stringBuilder.Append(generator.BuildForeignKeyDropStatement(migrationStep.Column, migrationStep.Column2));
					break;
				case Migration.MigrationStepType.AddColumn:
					stringBuilder.Append(generator.BuildAddColumnStatement(migrationStep.Table, migrationStep.Column));
					break;
				case Migration.MigrationStepType.AlterColumn:
					stringBuilder.Append(generator.BuildAlterColumnStatement(migrationStep.Column));
					break;
				case Migration.MigrationStepType.DropColumn:
					stringBuilder.Append(generator.BuildDropColumnStatement(migrationStep.Table, migrationStep.Column));
					break;
				case Migration.MigrationStepType.ExecuteSql:
					stringBuilder.Append(migrationStep.Sql);
					break;
				}
				stringBuilder.Append(";\r\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0002A124 File Offset: 0x00028324
		internal QueryCommand BuildCommands(Migration.MigrationDirection direction)
		{
			return new QueryCommand(this.BuildSqlStatement(direction), this.Provider.Name);
		}

		/// <summary>
		/// When a non-decendent Migration is created then any migration methods will be excuted.
		/// </summary>
		// Token: 0x060008CF RID: 2255 RVA: 0x0002A14A File Offset: 0x0002834A
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Migrates the specified provider name.
		/// </summary>
		/// <param name="thisProviderName">Name of the provider.</param>
		/// <param name="direction">The direction.</param>
		// Token: 0x060008D0 RID: 2256 RVA: 0x0002A15C File Offset: 0x0002835C
		public void Migrate(string thisProviderName, Migration.MigrationDirection direction)
		{
			this.Provider = DataService.GetInstance(thisProviderName);
			QueryCommand item = this.BuildCommands(direction);
			DataService.ExecuteTransaction(new QueryCommandCollection
			{
				item
			});
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0002A190 File Offset: 0x00028390
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.migrateOnDispose)
			{
				this.Migrate(this.Provider.Name, Migration.MigrationDirection.Up);
			}
		}

		// Token: 0x040003B7 RID: 951
		private readonly bool migrateOnDispose;

		// Token: 0x040003B8 RID: 952
		private readonly List<Migration.MigrationStep> steps = new List<Migration.MigrationStep>();

		// Token: 0x040003B9 RID: 953
		public DataProvider Provider;

		/// <summary>
		///
		/// </summary>
		// Token: 0x0200009E RID: 158
		public enum MigrationDirection
		{
			/// <summary>
			///
			/// </summary>
			// Token: 0x040003BB RID: 955
			Up,
			/// <summary>
			///
			/// </summary>
			// Token: 0x040003BC RID: 956
			Down
		}

		/// <summary>
		/// Encapsulates a single migration action within a migration.
		/// </summary>
		// Token: 0x0200009F RID: 159
		private class MigrationStep
		{
			// Token: 0x060008D2 RID: 2258 RVA: 0x0002A1AF File Offset: 0x000283AF
			public MigrationStep(Migration.MigrationStepType stepType)
			{
				this.StepType = stepType;
			}

			// Token: 0x040003BD RID: 957
			public readonly Migration.MigrationStepType StepType;

			// Token: 0x040003BE RID: 958
			public TableSchema.TableColumn Column;

			// Token: 0x040003BF RID: 959
			public TableSchema.TableColumn Column2;

			// Token: 0x040003C0 RID: 960
			public string Sql;

			// Token: 0x040003C1 RID: 961
			public TableSchema.Table Table;
		}

		/// <summary>
		/// Supported migration actions.
		/// </summary>
		// Token: 0x020000A0 RID: 160
		private enum MigrationStepType
		{
			// Token: 0x040003C3 RID: 963
			CreateTable,
			// Token: 0x040003C4 RID: 964
			DropTable,
			// Token: 0x040003C5 RID: 965
			AddForeignKey,
			// Token: 0x040003C6 RID: 966
			DropForeignKey,
			// Token: 0x040003C7 RID: 967
			AddColumn,
			// Token: 0x040003C8 RID: 968
			AlterColumn,
			// Token: 0x040003C9 RID: 969
			DropColumn,
			// Token: 0x040003CA RID: 970
			ExecuteSql
		}
	}
}
