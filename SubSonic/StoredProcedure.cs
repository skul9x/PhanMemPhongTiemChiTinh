using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the StoredProcedure class
	/// </summary>
	// Token: 0x020000A7 RID: 167
	public class StoredProcedure
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.StoredProcedure" /> class.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		// Token: 0x060008FA RID: 2298 RVA: 0x0002B294 File Offset: 0x00029494
		public StoredProcedure(string spName) : this(spName, DataService.Provider)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.StoredProcedure" /> class.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		/// <param name="provider">The provider.</param>
		// Token: 0x060008FB RID: 2299 RVA: 0x0002B2A2 File Offset: 0x000294A2
		public StoredProcedure(string spName, DataProvider provider) : this(spName, provider, string.Empty)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.StoredProcedure" /> class.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		/// <param name="provider">The provider.</param>
		/// <param name="schemaName">Name of the schema.</param>
		// Token: 0x060008FC RID: 2300 RVA: 0x0002B2B4 File Offset: 0x000294B4
		public StoredProcedure(string spName, DataProvider provider, string schemaName)
		{
			this.name = spName;
			this.tableName = provider.SPClassName;
			this._provider = provider;
			string spName2 = spName;
			this._schema_name = schemaName;
			if (provider.ExtractClassNameFromSPName)
			{
				Match match = Regex.Match(spName, "(?<=^UNDERSCORE).*?(?=UNDERSCORE)");
				if (match.Success)
				{
					this.tableName = match.Value;
					spName2 = Regex.Replace(spName, "^UNDERSCORE.*?UNDERSCORE", string.Empty);
				}
				else
				{
					Match match2 = Regex.Match(spName, "(?<=^_).*?(?=_)");
					if (match2.Success)
					{
						this.tableName = match2.Value;
						spName2 = Regex.Replace(spName, "^_.*?_", string.Empty);
					}
				}
			}
			this.displayName = StoredProcedure.TransformSPName(spName2, provider);
			this.OutputValues = new List<object>();
		}

		/// <summary>
		/// Gets the name of column in fully qualified format, based on the provider.
		/// </summary>
		/// <value>The fully qualified name of the column.</value>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x0002B381 File Offset: 0x00029581
		public string QualifiedName
		{
			get
			{
				return Utility.QualifyTableName(this.SchemaName, this.name, this._provider);
			}
		}

		/// <summary>
		/// Gets the command.
		/// </summary>
		/// <value>The command.</value>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0002B39C File Offset: 0x0002959C
		public QueryCommand Command
		{
			get
			{
				if (this._cmd == null)
				{
					this._cmd = new QueryCommand(this.QualifiedName, this.Provider.Name);
					this._cmd.CommandType = CommandType.StoredProcedure;
					this._cmd.ProviderName = this._provider.Name;
					this._cmd.CommandTimeout = this.commandTimeout;
				}
				return this._cmd;
			}
		}

		/// <summary>
		/// Gets or sets the parameter collection for the current instance
		/// </summary>
		/// <value></value>
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x0002B406 File Offset: 0x00029606
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x0002B40E File Offset: 0x0002960E
		public StoredProcedure.ParameterCollection Parameters
		{
			get
			{
				return this._parameters;
			}
			set
			{
				this._parameters = value;
			}
		}

		/// <summary>
		/// Get the underlying DataProvider for the instance
		/// </summary>
		/// <value></value>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x0002B417 File Offset: 0x00029617
		public DataProvider Provider
		{
			get
			{
				return this._provider;
			}
		}

		/// <summary>
		/// Gets or sets the command execution timeout (in seconds).
		/// </summary>
		/// <value>The command timeout.</value>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0002B41F File Offset: 0x0002961F
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x0002B427 File Offset: 0x00029627
		public int CommandTimeout
		{
			get
			{
				return this.commandTimeout;
			}
			set
			{
				this.commandTimeout = value;
				this.Command.CommandTimeout = this.commandTimeout;
			}
		}

		/// <summary>
		/// Gets the name of the instance, as reflected in the underlying database
		/// </summary>
		/// <value>The name.</value>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0002B441 File Offset: 0x00029641
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// The DB Schema associated with this Stored Procedure
		/// </summary>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x0002B449 File Offset: 0x00029649
		// (set) Token: 0x06000906 RID: 2310 RVA: 0x0002B451 File Offset: 0x00029651
		public string SchemaName
		{
			get
			{
				return this._schema_name;
			}
			set
			{
				this._schema_name = value;
			}
		}

		/// <summary>
		/// Gets the display name (the name of the stored procedure after any transformations are applied)
		/// </summary>
		/// <value>The display name.</value>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x0002B45A File Offset: 0x0002965A
		public string DisplayName
		{
			get
			{
				return this.displayName;
			}
		}

		/// <summary>
		/// Gets the name of the table. 
		/// </summary>
		/// <value>The name of the table.</value>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0002B462 File Offset: 0x00029662
		public string TableName
		{
			get
			{
				return this.tableName;
			}
		}

		/// <summary>
		/// Gets the reader.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000909 RID: 2313 RVA: 0x0002B46C File Offset: 0x0002966C
		public IDataReader GetReader()
		{
			IDataReader reader = DataService.GetReader(this.Command);
			this.OutputValues = this.Command.OutputValues;
			return reader;
		}

		/// <summary>
		/// Executes an SP using the default provider and returns a reader
		/// </summary>
		/// <param name="spAndParams">The SP name and each argument required - these must be in order</param>
		/// <returns>System.Data.IDataReader</returns>
		// Token: 0x0600090A RID: 2314 RVA: 0x0002B497 File Offset: 0x00029697
		public static IDataReader GetReader(string spAndParams)
		{
			return StoredProcedure.GetReader(spAndParams, string.Empty);
		}

		/// <summary>
		/// Gets the reader.
		/// </summary>
		/// <param name="spAndParams">The sp and params.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x0600090B RID: 2315 RVA: 0x0002B4A4 File Offset: 0x000296A4
		public static IDataReader GetReader(string spAndParams, string providerName)
		{
			return DataService.GetReader(new QueryCommand("EXEC " + spAndParams, providerName)
			{
				CommandType = CommandType.Text,
				ProviderName = providerName
			});
		}

		/// <summary>
		/// Executes an SP using the default provider
		/// </summary>
		/// <param name="spAndParams">The SP name and each argument required - these must be in order</param>
		/// <returns>System.Data.DataSet</returns>
		// Token: 0x0600090C RID: 2316 RVA: 0x0002B4D9 File Offset: 0x000296D9
		public static DataSet GetDataSet(string spAndParams)
		{
			return StoredProcedure.GetDataSet(spAndParams, string.Empty);
		}

		/// <summary>
		/// Executes an SP using the specified provider
		/// </summary>
		/// <param name="spAndParams">The SP name and each argument required - these must be in order</param>
		/// <param name="providerName">Specifies the specific provider to use.</param>
		/// <returns>System.Data.DataSet</returns>
		// Token: 0x0600090D RID: 2317 RVA: 0x0002B4E8 File Offset: 0x000296E8
		public static DataSet GetDataSet(string spAndParams, string providerName)
		{
			return DataService.GetDataSet(new QueryCommand("EXEC " + spAndParams, providerName)
			{
				CommandType = CommandType.Text,
				ProviderName = providerName
			});
		}

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600090E RID: 2318 RVA: 0x0002B51B File Offset: 0x0002971B
		public DataSet GetDataSet()
		{
			return this.GetDataSet<DataSet>();
		}

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x0600090F RID: 2319 RVA: 0x0002B524 File Offset: 0x00029724
		public T GetDataSet<T>() where T : DataSet, new()
		{
			T dataSet = DataService.GetDataSet<T>(this.Command);
			this.OutputValues = this.Command.OutputValues;
			return dataSet;
		}

		/// <summary>
		/// Executes the stored procedure and returns the number of rows affected.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000910 RID: 2320 RVA: 0x0002B550 File Offset: 0x00029750
		public int Execute()
		{
			int result = DataService.ExecuteQuery(this.Command);
			this.OutputValues = this.Command.OutputValues;
			return result;
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000911 RID: 2321 RVA: 0x0002B57C File Offset: 0x0002977C
		public object ExecuteScalar()
		{
			object result = DataService.ExecuteScalar(this.Command);
			this.OutputValues = this.Command.OutputValues;
			return result;
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000912 RID: 2322 RVA: 0x0002B5A8 File Offset: 0x000297A8
		public object ExecuteScalar<T>()
		{
			object value = DataService.ExecuteScalar(this.Command);
			this.OutputValues = this.Command.OutputValues;
			T t = (T)((object)Utility.ChangeType(value, typeof(T)));
			return t;
		}

		/// <summary>
		/// Executes the typed list.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x06000913 RID: 2323 RVA: 0x0002B5F0 File Offset: 0x000297F0
		public List<T> ExecuteTypedList<T>() where T : new()
		{
			List<T> result;
			using (IDataReader reader = DataService.GetReader(this.Command))
			{
				result = SqlQuery.BuildTypedResult<T>(reader);
				reader.Close();
			}
			return result;
		}

		/// <summary>
		/// Returns the currently built-up instance of this procedure
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000914 RID: 2324 RVA: 0x0002B634 File Offset: 0x00029834
		public StoredProcedure GetBuiltProcedure()
		{
			return this;
		}

		/// <summary>
		/// Transforms the name of the SP.
		/// </summary>
		/// <param name="spName">Name of the sp.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x06000915 RID: 2325 RVA: 0x0002B638 File Offset: 0x00029838
		private static string TransformSPName(string spName, DataProvider provider)
		{
			if (string.IsNullOrEmpty(spName))
			{
				return string.Empty;
			}
			string text = Utility.RegexTransform(spName, provider);
			text = Utility.StripText(text, provider.StripSPText);
			text = Utility.GetProperName(text, provider);
			text = (Utility.IsStringNumeric(text) ? ("_" + text) : text);
			text = Utility.StripNonAlphaNumeric(text);
			text = text.Trim();
			return Utility.KeyWordCheck(text, string.Empty, provider);
		}

		// Token: 0x040003D1 RID: 977
		private readonly DataProvider _provider;

		// Token: 0x040003D2 RID: 978
		private readonly string displayName;

		// Token: 0x040003D3 RID: 979
		private readonly string name;

		// Token: 0x040003D4 RID: 980
		private readonly string tableName;

		// Token: 0x040003D5 RID: 981
		private QueryCommand _cmd;

		// Token: 0x040003D6 RID: 982
		private StoredProcedure.ParameterCollection _parameters = new StoredProcedure.ParameterCollection();

		// Token: 0x040003D7 RID: 983
		private string _schema_name;

		// Token: 0x040003D8 RID: 984
		private int commandTimeout = 60;

		/// <summary>
		/// Output values returned by the StoredProcedure
		/// </summary>
		// Token: 0x040003D9 RID: 985
		public List<object> OutputValues;

		/// <summary>
		/// Summary for the Parameter class
		/// </summary>
		// Token: 0x020000A8 RID: 168
		public class Parameter
		{
			/// <summary>
			/// Gets or sets the type of the DB.
			/// </summary>
			/// <value>The type of the DB.</value>
			// Token: 0x170001AF RID: 431
			// (get) Token: 0x06000916 RID: 2326 RVA: 0x0002B6A3 File Offset: 0x000298A3
			// (set) Token: 0x06000917 RID: 2327 RVA: 0x0002B6AB File Offset: 0x000298AB
			public DbType DBType
			{
				get
				{
					return this.dbType;
				}
				set
				{
					this.dbType = value;
				}
			}

			/// <summary>
			/// Gets or sets the name.
			/// </summary>
			/// <value>The name.</value>
			// Token: 0x170001B0 RID: 432
			// (get) Token: 0x06000918 RID: 2328 RVA: 0x0002B6B4 File Offset: 0x000298B4
			// (set) Token: 0x06000919 RID: 2329 RVA: 0x0002B6BC File Offset: 0x000298BC
			public string Name
			{
				get
				{
					return this.name;
				}
				set
				{
					this.name = value;
				}
			}

			/// <summary>
			/// Gets or sets the display name.
			/// </summary>
			/// <value>The display name.</value>
			// Token: 0x170001B1 RID: 433
			// (get) Token: 0x0600091A RID: 2330 RVA: 0x0002B6C5 File Offset: 0x000298C5
			// (set) Token: 0x0600091B RID: 2331 RVA: 0x0002B6CD File Offset: 0x000298CD
			public string DisplayName
			{
				get
				{
					return this.displayName;
				}
				set
				{
					this.displayName = value;
				}
			}

			/// <summary>
			/// Gets or sets the query parameter.
			/// </summary>
			/// <value>The query parameter.</value>
			// Token: 0x170001B2 RID: 434
			// (get) Token: 0x0600091C RID: 2332 RVA: 0x0002B6D6 File Offset: 0x000298D6
			// (set) Token: 0x0600091D RID: 2333 RVA: 0x0002B6DE File Offset: 0x000298DE
			public string QueryParameter
			{
				get
				{
					return this.queryParameter;
				}
				set
				{
					this.queryParameter = value;
				}
			}

			/// <summary>
			/// Gets or sets the mode.
			/// </summary>
			/// <value>The mode.</value>
			// Token: 0x170001B3 RID: 435
			// (get) Token: 0x0600091E RID: 2334 RVA: 0x0002B6E7 File Offset: 0x000298E7
			// (set) Token: 0x0600091F RID: 2335 RVA: 0x0002B6EF File Offset: 0x000298EF
			public ParameterDirection Mode
			{
				get
				{
					return this.mode;
				}
				set
				{
					this.mode = value;
				}
			}

			/// <summary>
			/// Gets or sets the precision.
			/// </summary>
			/// <value>The precision.</value>
			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x06000920 RID: 2336 RVA: 0x0002B6F8 File Offset: 0x000298F8
			// (set) Token: 0x06000921 RID: 2337 RVA: 0x0002B700 File Offset: 0x00029900
			public int? Precision
			{
				get
				{
					return this._precision;
				}
				set
				{
					this._precision = value;
				}
			}

			/// <summary>
			/// Gets or sets the scale.
			/// </summary>
			/// <value>The scale.</value>
			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x06000922 RID: 2338 RVA: 0x0002B709 File Offset: 0x00029909
			// (set) Token: 0x06000923 RID: 2339 RVA: 0x0002B711 File Offset: 0x00029911
			public int? Scale
			{
				get
				{
					return this._scale;
				}
				set
				{
					this._scale = value;
				}
			}

			// Token: 0x040003DA RID: 986
			private int? _precision;

			// Token: 0x040003DB RID: 987
			private int? _scale;

			// Token: 0x040003DC RID: 988
			private DbType dbType;

			// Token: 0x040003DD RID: 989
			private string displayName;

			// Token: 0x040003DE RID: 990
			private ParameterDirection mode = ParameterDirection.Input;

			// Token: 0x040003DF RID: 991
			private string name;

			// Token: 0x040003E0 RID: 992
			private string queryParameter;
		}

		/// <summary>
		/// Summary for the ParameterCollection class
		/// </summary>
		// Token: 0x020000A9 RID: 169
		public class ParameterCollection : List<StoredProcedure.Parameter>
		{
		}
	}
}
