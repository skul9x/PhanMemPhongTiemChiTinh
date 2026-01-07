using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Configuration.Provider;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Web.Configuration;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the DataService class
	/// </summary>
	// Token: 0x02000023 RID: 35
	public static class DataService
	{
		/// <summary>
		/// Gets or sets a value indicating whether [enable trace].
		/// </summary>
		/// <value><c>true</c> if [enable trace]; otherwise, <c>false</c>.</value>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000AEFF File Offset: 0x000090FF
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000AF06 File Offset: 0x00009106
		public static bool EnableTrace
		{
			get
			{
				return DataService.enableTrace;
			}
			set
			{
				DataService.enableTrace = value;
			}
		}

		/// <summary>
		/// Gets the provider count.
		/// </summary>
		/// <value>The provider count.</value>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000AF0E File Offset: 0x0000910E
		public static int ProviderCount
		{
			get
			{
				if (DataService._providers != null)
				{
					return DataService._providers.Count;
				}
				return 0;
			}
		}

		/// <summary>
		/// Gets or sets the config section.
		/// </summary>
		/// <value>The config section.</value>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000AF23 File Offset: 0x00009123
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000AF2A File Offset: 0x0000912A
		public static SubSonicSection ConfigSection
		{
			get
			{
				return DataService.section;
			}
			set
			{
				DataService.section = value;
			}
		}

		/// <summary>
		/// Gets or sets the provider.
		/// </summary>
		/// <value>The provider.</value>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000AF32 File Offset: 0x00009132
		// (set) Token: 0x06000260 RID: 608 RVA: 0x0000AF45 File Offset: 0x00009145
		public static DataProvider Provider
		{
			get
			{
				if (DataService.defaultProvider == null)
				{
					DataService.LoadProviders();
				}
				return DataService.defaultProvider;
			}
			set
			{
				DataService.defaultProvider = value;
			}
		}

		/// <summary>
		/// Gets or sets the providers.
		/// </summary>
		/// <value>The providers.</value>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000AF4D File Offset: 0x0000914D
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0000AF60 File Offset: 0x00009160
		public static DataProviderCollection Providers
		{
			get
			{
				if (DataService._providers == null)
				{
					DataService.LoadProviders();
				}
				return DataService._providers;
			}
			set
			{
				DataService._providers = value;
			}
		}

		/// <summary>
		/// Gets the namespace.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000263 RID: 611 RVA: 0x0000AF68 File Offset: 0x00009168
		public static string GetNamespace(string providerName)
		{
			return DataService.Providers[providerName].GeneratedNamespace;
		}

		/// <summary>
		/// Gets the provider names.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000264 RID: 612 RVA: 0x0000AF7C File Offset: 0x0000917C
		public static string[] GetProviderNames()
		{
			if (DataService.Providers != null)
			{
				int count = DataService.Providers.Count;
				string[] array = new string[count];
				int num = 0;
				foreach (object obj in DataService.Providers)
				{
					DataProvider dataProvider = (DataProvider)obj;
					array[num] = dataProvider.Name;
					num++;
				}
				return array;
			}
			return new string[0];
		}

		/// <summary>
		/// Gets the instance.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000265 RID: 613 RVA: 0x0000B004 File Offset: 0x00009204
		public static DataProvider GetInstance(string providerName)
		{
			DataService.LoadProviders();
			if (string.IsNullOrEmpty(providerName) || string.IsNullOrEmpty(providerName.Trim()))
			{
				return DataService.defaultProvider;
			}
			DataProvider dataProvider = DataService._providers[providerName];
			if (dataProvider != null)
			{
				return dataProvider;
			}
			throw new ArgumentException("No provider is defined with the name " + providerName, "providerName");
		}

		/// <summary>
		/// Gets the instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000266 RID: 614 RVA: 0x0000B057 File Offset: 0x00009257
		private static DataProvider GetInstance()
		{
			return DataService.GetInstance(null);
		}

		/// <summary>
		/// Loads the providers.
		/// </summary>
		// Token: 0x06000267 RID: 615 RVA: 0x0000B060 File Offset: 0x00009260
		public static void LoadProviders()
		{
			if (DataService.defaultProvider == null)
			{
				lock (DataService._lock)
				{
					if (DataService.defaultProvider == null)
					{
						if (DataService.section == null)
						{
							DataService.section = (DataService.ConfigSectionSettings ?? ((SubSonicSection)ConfigurationManager.GetSection("SubSonicService")));
							if (DataService.section == null)
							{
								throw new ConfigurationErrorsException("Can't find the SubSonicService section of the application config file");
							}
						}
						CodeService.TemplateDirectory = DataService.section.TemplateDirectory;
						DataService.enableTrace = Convert.ToBoolean(DataService.section.EnableTrace);
						DataService._providers = new DataProviderCollection();
						ProvidersHelper.InstantiateProviders(DataService.section.Providers, DataService._providers, typeof(DataProvider));
						DataService.defaultProvider = DataService._providers[DataService.section.DefaultProvider];
						if (DataService.defaultProvider == null && DataService._providers.Count > 0)
						{
							IEnumerator enumerator = DataService._providers.GetEnumerator();
							enumerator.MoveNext();
							DataService.defaultProvider = (DataProvider)enumerator.Current;
							if (DataService.defaultProvider == null)
							{
								throw new ProviderException("No providers could be located in the SubSonicService section of the application config file.");
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// Resets the databases.
		/// </summary>
		// Token: 0x06000268 RID: 616 RVA: 0x0000B188 File Offset: 0x00009388
		public static void ResetDatabases()
		{
		}

		/// <summary>
		/// Adds the provider.
		/// </summary>
		/// <param name="provider">The provider.</param>
		// Token: 0x06000269 RID: 617 RVA: 0x0000B18A File Offset: 0x0000938A
		public static void AddProvider(DataProvider provider)
		{
			if (DataService._providers == null)
			{
				DataService._providers = new DataProviderCollection();
			}
			DataService._providers.Add(provider);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000B1A8 File Offset: 0x000093A8
		public static ISqlGenerator GetGenerator(string providerName)
		{
			DataProvider instance = DataService.GetInstance(providerName);
			return DataService.GetGenerator(instance);
		}

		/// <summary>
		/// Gets a SQL Generator specific to provider specified by providerName.
		/// </summary>
		/// <param name="provider">A provider instance.</param>
		/// <returns>An ISQLGenerator instance.</returns>
		// Token: 0x0600026B RID: 619 RVA: 0x0000B1C2 File Offset: 0x000093C2
		public static ISqlGenerator GetGenerator(DataProvider provider)
		{
			return DataService.GetGenerator(provider, null);
		}

		/// <summary>
		/// Gets a SQL Generator specific to provider specified by providerName.
		/// </summary>
		/// <param name="provider">A provider instance.</param>
		/// <param name="sqlQuery">A SqlQuery instance.</param>
		/// <returns>An ISQLGenerator instance.</returns>
		// Token: 0x0600026C RID: 620 RVA: 0x0000B1CC File Offset: 0x000093CC
		public static ISqlGenerator GetGenerator(DataProvider provider, SqlQuery sqlQuery)
		{
			string namedProviderType;
			if ((namedProviderType = provider.NamedProviderType) != null)
			{
				if (!(namedProviderType == "SqlDataProvider"))
				{
					if (namedProviderType == "MySqlDataProvider")
					{
						return new MySqlGenerator(sqlQuery);
					}
					if (namedProviderType == "OracleDataProvider")
					{
						return new OracleGenerator(sqlQuery);
					}
					if (namedProviderType == "SQLiteDataProvider")
					{
						return new SqlLiteGenerator(sqlQuery);
					}
					if (namedProviderType == "SqlCEProvider")
					{
						return new SqlCEGenerator(sqlQuery);
					}
				}
				else
				{
					if (Utility.IsSql2005(provider))
					{
						return new Sql2005Generator(sqlQuery);
					}
					if (Utility.IsSql2008(provider))
					{
						return new Sql2008Generator(sqlQuery);
					}
					return new Sql2000Generator(sqlQuery);
				}
			}
			return new ANSISqlGenerator(sqlQuery);
		}

		/// <summary>
		/// Scripts the table data.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x0600026D RID: 621 RVA: 0x0000B280 File Offset: 0x00009480
		public static string ScriptTableData(string tableName)
		{
			return DataService.GetInstance().ScriptData(tableName);
		}

		/// <summary>
		/// Scripts the table data.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600026E RID: 622 RVA: 0x0000B28D File Offset: 0x0000948D
		public static string ScriptTableData(string tableName, string providerName)
		{
			return DataService.GetInstance(providerName).ScriptData(tableName);
		}

		/// <summary>
		/// Scripts the data.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600026F RID: 623 RVA: 0x0000B29B File Offset: 0x0000949B
		public static string ScriptData()
		{
			return DataService.ScriptData(string.Empty);
		}

		/// <summary>
		/// Scripts the data.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000270 RID: 624 RVA: 0x0000B2A8 File Offset: 0x000094A8
		public static string ScriptData(string providerName)
		{
			string[] tableNames = DataService.GetTableNames(providerName);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string tableName in tableNames)
			{
				stringBuilder.Append(DataService.GetInstance(providerName).ScriptData(tableName, providerName));
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append(Environment.NewLine);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Scripts the data.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000271 RID: 625 RVA: 0x0000B30D File Offset: 0x0000950D
		public static string ScriptData(string tableName, string providerName)
		{
			return DataService.GetInstance(providerName).ScriptData(tableName, providerName);
		}

		/// <summary>
		/// Gets the SP schema collection.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000272 RID: 626 RVA: 0x0000B31C File Offset: 0x0000951C
		public static List<StoredProcedure> GetSPSchemaCollection(string providerName)
		{
			List<StoredProcedure> list = new List<StoredProcedure>();
			string[] splist = DataService.GetSPList(providerName);
			DataProvider dataProvider = DataService.Providers[providerName];
			Utility.WriteTrace(string.Format("Generating Stored Procedure collection for {0}", providerName));
			int num = 0;
			foreach (string text in splist)
			{
				if (CodeService.ShouldGenerate(text, dataProvider.IncludeProcedures, dataProvider.ExcludeProcedures, dataProvider))
				{
					StoredProcedure storedProcedure = new StoredProcedure(text, dataProvider);
					using (IDataReader spparams = DataService.GetSPParams(text, providerName))
					{
						while (spparams.Read())
						{
							object obj = spparams["SPSchema"];
							if (obj != null)
							{
								storedProcedure.SchemaName = obj.ToString();
							}
							StoredProcedure.Parameter parameter = new StoredProcedure.Parameter();
							dataProvider.SetParameter(spparams, parameter);
							parameter.QueryParameter = dataProvider.MakeParam(parameter.Name);
							parameter.DisplayName = Utility.GetParameterName(parameter.Name, dataProvider);
							storedProcedure.Parameters.Add(parameter);
						}
						spparams.Close();
					}
					list.Add(storedProcedure);
					num++;
				}
			}
			Utility.WriteTrace(string.Format("Finished! {0} of {1} procedures generated.", num, splist.GetLength(0)));
			return list;
		}

		/// <summary>
		/// Gets the SQL.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000273 RID: 627 RVA: 0x0000B46C File Offset: 0x0000966C
		public static string GetSql(Query qry)
		{
			return DataService.GetInstance(qry.ProviderName).GetSql(qry);
		}

		/// <summary>
		/// Builds the command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000274 RID: 628 RVA: 0x0000B480 File Offset: 0x00009680
		public static QueryCommand BuildCommand(Query qry)
		{
			QueryCommand queryCommand = DataService.GetInstance(qry.ProviderName).BuildCommand(qry);
			queryCommand.ProviderName = qry.ProviderName;
			queryCommand.Provider = qry.Provider;
			queryCommand.CommandTimeout = qry.CommandTimeout;
			return queryCommand;
		}

		/// <summary>
		/// Executes a transaction of the passed-in commands. 
		/// </summary>
		/// <param name="commands">The commands.</param>
		// Token: 0x06000275 RID: 629 RVA: 0x0000B4C4 File Offset: 0x000096C4
		public static void ExecuteTransaction(QueryCommandCollection commands)
		{
			if (commands == null || commands.Count == 0)
			{
				return;
			}
			commands[0].Provider.ExecuteTransaction(commands);
		}

		/// <summary>
		/// Executes a transaction of the passed-in commands. 
		/// </summary>
		/// <param name="commands">The commands.</param>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x06000276 RID: 630 RVA: 0x0000B4E4 File Offset: 0x000096E4
		public static void ExecuteTransaction(QueryCommandCollection commands, string providerName)
		{
			DataService.GetInstance(providerName).ExecuteTransaction(commands);
		}

		/// <summary>
		/// Gets the record count.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000277 RID: 631 RVA: 0x0000B4F2 File Offset: 0x000096F2
		public static int GetRecordCount(Query qry)
		{
			return DataService.GetInstance(qry.ProviderName).GetRecordCount(qry);
		}

		/// <summary>
		/// Returns an IDataReader using the passed-in command
		/// </summary>
		/// <param name="cmd"></param>
		/// <returns>IDataReader</returns>
		// Token: 0x06000278 RID: 632 RVA: 0x0000B505 File Offset: 0x00009705
		public static IDataReader GetReader(QueryCommand cmd)
		{
			return DataService.GetInstance(cmd.ProviderName).GetReader(cmd);
		}

		/// <summary>
		/// Returns a single row optimized IDataReader using the passed-in command
		/// </summary>
		/// <param name="cmd"></param>
		/// <returns>IDataReader</returns>
		// Token: 0x06000279 RID: 633 RVA: 0x0000B518 File Offset: 0x00009718
		public static IDataReader GetSingleRecordReader(QueryCommand cmd)
		{
			return DataService.GetInstance(cmd.ProviderName).GetSingleRecordReader(cmd);
		}

		/// <summary>
		/// Returns a DataSet based on the passed-in command
		/// </summary>
		/// <param name="cmd"></param>
		/// <returns></returns>
		// Token: 0x0600027A RID: 634 RVA: 0x0000B52B File Offset: 0x0000972B
		public static DataSet GetDataSet(QueryCommand cmd)
		{
			return DataService.GetInstance(cmd.ProviderName).GetDataSet(cmd);
		}

		/// <summary>
		/// Returns a DataSet based on the passed-in command
		/// </summary>
		/// <param name="cmd"></param>
		/// <returns></returns>
		// Token: 0x0600027B RID: 635 RVA: 0x0000B53E File Offset: 0x0000973E
		public static T GetDataSet<T>(QueryCommand cmd) where T : DataSet, new()
		{
			return DataService.GetInstance(cmd.ProviderName).GetDataSet<T>(cmd);
		}

		/// <summary>
		/// Returns a scalar object based on the passed-in command
		/// </summary>
		/// <param name="cmd"></param>
		/// <returns></returns>
		// Token: 0x0600027C RID: 636 RVA: 0x0000B551 File Offset: 0x00009751
		public static object ExecuteScalar(QueryCommand cmd)
		{
			return DataService.GetInstance(cmd.ProviderName).ExecuteScalar(cmd);
		}

		/// <summary>
		/// Executes a pass-through query on the DB
		/// </summary>
		/// <param name="cmd"></param>
		// Token: 0x0600027D RID: 637 RVA: 0x0000B564 File Offset: 0x00009764
		public static int ExecuteQuery(QueryCommand cmd)
		{
			return DataService.GetInstance(cmd.ProviderName).ExecuteQuery(cmd);
		}

		/// <summary>
		/// Clears the schema cache.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x0600027E RID: 638 RVA: 0x0000B578 File Offset: 0x00009778
		public static void ClearSchemaCache(string providerName)
		{
			DataProvider instance = DataService.GetInstance(providerName);
			instance.schemaCollection.Clear();
			instance.ReloadSchema();
		}

		/// <summary>
		/// Reverse-compat overload; this defaults to Tables. if you need to specify a view, use the 
		/// other method call.
		/// </summary>
		/// <param name="tableName"></param>
		/// <param name="providerName"></param>
		/// <returns></returns>
		// Token: 0x0600027F RID: 639 RVA: 0x0000B59D File Offset: 0x0000979D
		public static TableSchema.Table GetSchema(string tableName, string providerName)
		{
			return DataService.GetSchema(tableName, providerName, TableType.Table);
		}

		/// <summary>
		/// Tables the exists.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <param name="tableName">Name of the table.</param>
		/// <returns></returns>
		// Token: 0x06000280 RID: 640 RVA: 0x0000B5A8 File Offset: 0x000097A8
		public static bool TableExists(string providerName, string tableName)
		{
			string[] tableNames = DataService.GetTableNames(providerName);
			bool result = false;
			foreach (string stringA in tableNames)
			{
				if (Utility.IsMatch(stringA, tableName))
				{
					result = true;
					break;
				}
			}
			return result;
		}

		/// <summary>
		/// Gets the schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <param name="tableType">Type of the table.</param>
		/// <returns></returns>
		// Token: 0x06000281 RID: 641 RVA: 0x0000B5E8 File Offset: 0x000097E8
		public static TableSchema.Table GetSchema(string tableName, string providerName, TableType tableType)
		{
			DataProvider instance = DataService.GetInstance(providerName);
			TableSchema.Table table;
			if (instance.schemaCollection.ContainsKey(tableName))
			{
				table = instance.schemaCollection[tableName];
			}
			else
			{
				table = instance.GetTableSchema(tableName, tableType);
				if (table != null)
				{
					instance.AddSchema(tableName, table);
				}
			}
			return table;
		}

		/// <summary>
		/// Gets the table schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000282 RID: 642 RVA: 0x0000B62E File Offset: 0x0000982E
		public static TableSchema.Table GetTableSchema(string tableName, string providerName)
		{
			return DataService.GetSchema(tableName, providerName, TableType.Table) ?? DataService.GetSchema(tableName, providerName, TableType.View);
		}

		/// <summary>
		/// Gets the table schema.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <param name="tableType">Type of the table.</param>
		/// <returns></returns>
		// Token: 0x06000283 RID: 643 RVA: 0x0000B644 File Offset: 0x00009844
		public static TableSchema.Table GetTableSchema(string tableName, string providerName, TableType tableType)
		{
			return DataService.GetSchema(tableName, providerName, tableType);
		}

		/// <summary>
		/// Gets the table names.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000284 RID: 644 RVA: 0x0000B64E File Offset: 0x0000984E
		public static string[] GetTableNames(string providerName)
		{
			return DataService.GetInstance(providerName).GetTableNameList();
		}

		/// <summary>
		/// Gets the ordered table names.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000285 RID: 645 RVA: 0x0000B65C File Offset: 0x0000985C
		public static string[] GetOrderedTableNames(string providerName)
		{
			List<string> list = new List<string>();
			TableSchema.Table[] tables = DataService.GetTables(providerName);
			for (int i = 0; i < tables.Length; i++)
			{
				if (tables[i].ForeignKeys.Count == 0)
				{
					list.Add(tables[i].TableName);
				}
				else
				{
					List<string> list2 = new List<string>();
					foreach (TableSchema.TableColumn tableColumn in tables[i].Columns)
					{
						if (tableColumn.IsForeignKey)
						{
							list2.Add(tableColumn.ForeignKeyTableName);
						}
					}
					bool flag = true;
					foreach (string text in list2)
					{
						if (!list.Contains(text) && !Utility.IsMatch(text, tables[i].TableName))
						{
							flag = false;
							break;
						}
					}
					if (flag && !list.Contains(tables[i].TableName))
					{
						list.Add(tables[i].TableName);
					}
				}
			}
			for (int j = 0; j < tables.Length; j++)
			{
				if (tables[j].PrimaryKeys.Length < 2 && !list.Contains(tables[j].TableName))
				{
					list.Add(tables[j].TableName);
				}
			}
			for (int k = 0; k < tables.Length; k++)
			{
				if (tables[k].PrimaryKeys.Length > 1 && !list.Contains(tables[k].TableName))
				{
					list.Add(tables[k].TableName);
				}
			}
			return list.ToArray();
		}

		/// <summary>
		/// Gets the tables.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000286 RID: 646 RVA: 0x0000B814 File Offset: 0x00009A14
		public static TableSchema.Table[] GetTables(string providerName)
		{
			string[] tableNames = DataService.GetTableNames(providerName);
			TableSchema.Table[] array = new TableSchema.Table[tableNames.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = DataService.GetSchema(tableNames[i], providerName, TableType.Table);
			}
			return array;
		}

		/// <summary>
		/// Gets the foreign key tables.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000287 RID: 647 RVA: 0x0000B84D File Offset: 0x00009A4D
		public static string[] GetForeignKeyTables(string tableName, string providerName)
		{
			return DataService.GetInstance().GetForeignKeyTables(tableName);
		}

		/// <summary>
		/// Gets the view names.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000288 RID: 648 RVA: 0x0000B85A File Offset: 0x00009A5A
		public static string[] GetViewNames(string providerName)
		{
			return DataService.GetInstance(providerName).GetViewNameList();
		}

		/// <summary>
		/// Gets the views.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000289 RID: 649 RVA: 0x0000B868 File Offset: 0x00009A68
		public static TableSchema.Table[] GetViews(string providerName)
		{
			string[] viewNames = DataService.GetViewNames(providerName);
			TableSchema.Table[] array = new TableSchema.Table[viewNames.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = DataService.GetSchema(viewNames[i], providerName, TableType.View);
			}
			return array;
		}

		/// <summary>
		/// Gets the SP list.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600028A RID: 650 RVA: 0x0000B8A1 File Offset: 0x00009AA1
		public static string[] GetSPList(string providerName)
		{
			return DataService.GetInstance(providerName).GetSPList();
		}

		/// <summary>
		/// Gets the primary key table names.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600028B RID: 651 RVA: 0x0000B8AE File Offset: 0x00009AAE
		public static ArrayList GetPrimaryKeyTableNames(string tableName, string providerName)
		{
			return DataService.GetInstance(providerName).GetPrimaryKeyTableNames(tableName);
		}

		/// <summary>
		/// Gets the primary key tables.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600028C RID: 652 RVA: 0x0000B8BC File Offset: 0x00009ABC
		public static TableSchema.Table[] GetPrimaryKeyTables(string tableName, string providerName)
		{
			return DataService.GetInstance(providerName).GetPrimaryKeyTables(tableName);
		}

		/// <summary>
		/// Gets the name of the foreign key table.
		/// </summary>
		/// <param name="fkColumn">The fk column.</param>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600028D RID: 653 RVA: 0x0000B8CA File Offset: 0x00009ACA
		public static string GetForeignKeyTableName(string fkColumn, string tableName, string providerName)
		{
			return DataService.GetInstance(providerName).GetForeignKeyTableName(fkColumn, tableName);
		}

		/// <summary>
		/// Gets the foreign key table.
		/// </summary>
		/// <param name="fkColumn">The fk column.</param>
		/// <param name="table">The table.</param>
		/// <returns></returns>
		// Token: 0x0600028E RID: 654 RVA: 0x0000B8D9 File Offset: 0x00009AD9
		public static TableSchema.Table GetForeignKeyTable(TableSchema.TableColumn fkColumn, TableSchema.Table table)
		{
			return DataService.GetInstance(table.Provider.Name).GetForeignKeyTable(fkColumn, table);
		}

		/// <summary>
		/// Gets the SP params.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600028F RID: 655 RVA: 0x0000B8F2 File Offset: 0x00009AF2
		public static IDataReader GetSPParams(string spName, string providerName)
		{
			return DataService.GetInstance(providerName).GetSPParams(spName);
		}

		/// <summary>
		/// Gets the type of the db.
		/// </summary>
		/// <param name="dataType">Type of the data.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000290 RID: 656 RVA: 0x0000B900 File Offset: 0x00009B00
		public static DbType GetDbType(string dataType, string providerName)
		{
			return DataService.GetInstance(providerName).GetDbType(dataType);
		}

		/// <summary>
		/// Gets the type of the client.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x06000291 RID: 657 RVA: 0x0000B90E File Offset: 0x00009B0E
		public static string GetClientType(string providerName)
		{
			return DataService.GetInstance(providerName).GetType().Name;
		}

		/// <summary>
		/// Gets the I db command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000292 RID: 658 RVA: 0x0000B920 File Offset: 0x00009B20
		internal static IDbCommand GetIDbCommand(QueryCommand qry)
		{
			return DataService.GetInstance(qry.ProviderName).GetCommand(qry);
		}

		/// <summary>
		/// Gets the db command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x06000293 RID: 659 RVA: 0x0000B933 File Offset: 0x00009B33
		internal static DbCommand GetDbCommand(QueryCommand qry)
		{
			return DataService.GetInstance(qry.ProviderName).GetDbCommand(qry);
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x040000B8 RID: 184
		public static SubSonicSection ConfigSectionSettings;

		// Token: 0x040000B9 RID: 185
		private static readonly object _lock = new object();

		// Token: 0x040000BA RID: 186
		private static DataProviderCollection _providers;

		// Token: 0x040000BB RID: 187
		private static DataProvider defaultProvider;

		// Token: 0x040000BC RID: 188
		private static bool enableTrace;

		// Token: 0x040000BD RID: 189
		private static SubSonicSection section;
	}
}
