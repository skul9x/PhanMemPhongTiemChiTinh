using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Reflection;
using System.Text;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log messages to the database using an ADO.NET provider.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/Database_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <para>
	/// The configuration is dependent on the database type, because
	/// there are differnet methods of specifying connection string, SQL
	/// command and command parameters.
	/// </para>
	/// <para>MS SQL Server using System.Data.SqlClient:</para>
	/// <code lang="XML" source="examples/targets/Configuration File/Database/MSSQL/NLog.config" height="450" />
	/// <para>Oracle using System.Data.OracleClient:</para>
	/// <code lang="XML" source="examples/targets/Configuration File/Database/Oracle.Native/NLog.config" height="350" />
	/// <para>Oracle using System.Data.OleDBClient:</para>
	/// <code lang="XML" source="examples/targets/Configuration File/Database/Oracle.OleDB/NLog.config" height="350" />
	/// <para>To set up the log target programmatically use code like this (an equivalent of MSSQL configuration):</para>
	/// <code lang="C#" source="examples/targets/Configuration API/Database/MSSQL/Example.cs" height="630" />
	/// </example>
	// Token: 0x02000107 RID: 263
	[Target("Database")]
	public sealed class DatabaseTarget : Target, IInstallable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.DatabaseTarget" /> class.
		/// </summary>
		// Token: 0x06000825 RID: 2085 RVA: 0x00016264 File Offset: 0x00014464
		public DatabaseTarget()
		{
			this.Parameters = new List<DatabaseParameterInfo>();
			this.InstallDdlCommands = new List<DatabaseCommandInfo>();
			this.UninstallDdlCommands = new List<DatabaseCommandInfo>();
			this.DBProvider = "sqlserver";
			this.DBHost = ".";
			this.ConnectionStringsSettings = ConfigurationManager.ConnectionStrings;
		}

		/// <summary>
		/// Gets or sets the name of the database provider.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The parameter name should be a provider invariant name as registered in machine.config or app.config. Common values are:
		/// </para>
		/// <ul>
		/// <li><c>System.Data.SqlClient</c> - <see href="http://msdn.microsoft.com/en-us/library/system.data.sqlclient.aspx">SQL Sever Client</see></li>
		/// <li><c>System.Data.SqlServerCe.3.5</c> - <see href="http://www.microsoft.com/sqlserver/2005/en/us/compact.aspx">SQL Sever Compact 3.5</see></li>
		/// <li><c>System.Data.OracleClient</c> - <see href="http://msdn.microsoft.com/en-us/library/system.data.oracleclient.aspx">Oracle Client from Microsoft</see> (deprecated in .NET Framework 4)</li>
		/// <li><c>Oracle.DataAccess.Client</c> - <see href="http://www.oracle.com/technology/tech/windows/odpnet/index.html">ODP.NET provider from Oracle</see></li>
		/// <li><c>System.Data.SQLite</c> - <see href="http://sqlite.phxsoftware.com/">System.Data.SQLite driver for SQLite</see></li>
		/// <li><c>Npgsql</c> - <see href="http://npgsql.projects.postgresql.org/">Npgsql driver for PostgreSQL</see></li>
		/// <li><c>MySql.Data.MySqlClient</c> - <see href="http://www.mysql.com/downloads/connector/net/">MySQL Connector/Net</see></li>
		/// </ul>
		/// <para>(Note that provider invariant names are not supported on .NET Compact Framework).</para>
		/// <para>
		/// Alternatively the parameter value can be be a fully qualified name of the provider 
		/// connection type (class implementing <see cref="T:System.Data.IDbConnection" />) or one of the following tokens:
		/// </para>
		/// <ul>
		/// <li><c>sqlserver</c>, <c>mssql</c>, <c>microsoft</c> or <c>msde</c> - SQL Server Data Provider</li>
		/// <li><c>oledb</c> - OLEDB Data Provider</li>
		/// <li><c>odbc</c> - ODBC Data Provider</li>
		/// </ul>
		/// </remarks>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x000162BE File Offset: 0x000144BE
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x000162C6 File Offset: 0x000144C6
		[DefaultValue("sqlserver")]
		[RequiredParameter]
		public string DBProvider { get; set; }

		/// <summary>
		/// Gets or sets the name of the connection string (as specified in <see href="http://msdn.microsoft.com/en-us/library/bf7sd233.aspx">&lt;connectionStrings&gt; configuration section</see>.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x000162CF File Offset: 0x000144CF
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x000162D7 File Offset: 0x000144D7
		public string ConnectionStringName { get; set; }

		/// <summary>
		/// Gets or sets the connection string. When provided, it overrides the values
		/// specified in DBHost, DBUserName, DBPassword, DBDatabase.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x000162E0 File Offset: 0x000144E0
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x000162E8 File Offset: 0x000144E8
		public Layout ConnectionString { get; set; }

		/// <summary>
		/// Gets or sets the connection string using for installation and uninstallation. If not provided, regular ConnectionString is being used.
		/// </summary>
		/// <docgen category="Installation Options" order="10" />
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x000162F1 File Offset: 0x000144F1
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x000162F9 File Offset: 0x000144F9
		public Layout InstallConnectionString { get; set; }

		/// <summary>
		/// Gets the installation DDL commands.
		/// </summary>
		/// <docgen category="Installation Options" order="10" />
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x00016302 File Offset: 0x00014502
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x0001630A File Offset: 0x0001450A
		[ArrayParameter(typeof(DatabaseCommandInfo), "install-command")]
		public IList<DatabaseCommandInfo> InstallDdlCommands { get; private set; }

		/// <summary>
		/// Gets the uninstallation DDL commands.
		/// </summary>
		/// <docgen category="Installation Options" order="10" />
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x00016313 File Offset: 0x00014513
		// (set) Token: 0x06000831 RID: 2097 RVA: 0x0001631B File Offset: 0x0001451B
		[ArrayParameter(typeof(DatabaseCommandInfo), "uninstall-command")]
		public IList<DatabaseCommandInfo> UninstallDdlCommands { get; private set; }

		/// <summary>
		/// Gets or sets a value indicating whether to keep the 
		/// database connection open between the log events.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x00016324 File Offset: 0x00014524
		// (set) Token: 0x06000833 RID: 2099 RVA: 0x0001632C File Offset: 0x0001452C
		[DefaultValue(true)]
		public bool KeepConnection { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to use database transactions. 
		/// Some data providers require this.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x00016335 File Offset: 0x00014535
		// (set) Token: 0x06000835 RID: 2101 RVA: 0x0001633D File Offset: 0x0001453D
		[DefaultValue(false)]
		public bool UseTransactions { get; set; }

		/// <summary>
		/// Gets or sets the database host name. If the ConnectionString is not provided
		/// this value will be used to construct the "Server=" part of the
		/// connection string.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x00016346 File Offset: 0x00014546
		// (set) Token: 0x06000837 RID: 2103 RVA: 0x0001634E File Offset: 0x0001454E
		public Layout DBHost { get; set; }

		/// <summary>
		/// Gets or sets the database user name. If the ConnectionString is not provided
		/// this value will be used to construct the "User ID=" part of the
		/// connection string.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x00016357 File Offset: 0x00014557
		// (set) Token: 0x06000839 RID: 2105 RVA: 0x0001635F File Offset: 0x0001455F
		public Layout DBUserName { get; set; }

		/// <summary>
		/// Gets or sets the database password. If the ConnectionString is not provided
		/// this value will be used to construct the "Password=" part of the
		/// connection string.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x00016368 File Offset: 0x00014568
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x00016370 File Offset: 0x00014570
		public Layout DBPassword { get; set; }

		/// <summary>
		/// Gets or sets the database name. If the ConnectionString is not provided
		/// this value will be used to construct the "Database=" part of the
		/// connection string.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x00016379 File Offset: 0x00014579
		// (set) Token: 0x0600083D RID: 2109 RVA: 0x00016381 File Offset: 0x00014581
		public Layout DBDatabase { get; set; }

		/// <summary>
		/// Gets or sets the text of the SQL command to be run on each log level.
		/// </summary>
		/// <remarks>
		/// Typically this is a SQL INSERT statement or a stored procedure call. 
		/// It should use the database-specific parameters (marked as <c>@parameter</c>
		/// for SQL server or <c>:parameter</c> for Oracle, other data providers
		/// have their own notation) and not the layout renderers, 
		/// because the latter is prone to SQL injection attacks.
		/// The layout renderers should be specified as &lt;parameter /&gt; elements instead.
		/// </remarks>
		/// <docgen category="SQL Statement" order="10" />
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x0001638A File Offset: 0x0001458A
		// (set) Token: 0x0600083F RID: 2111 RVA: 0x00016392 File Offset: 0x00014592
		[RequiredParameter]
		public Layout CommandText { get; set; }

		/// <summary>
		/// Gets the collection of parameters. Each parameter contains a mapping
		/// between NLog layout and a database named or positional parameter.
		/// </summary>
		/// <docgen category="SQL Statement" order="11" />
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x0001639B File Offset: 0x0001459B
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x000163A3 File Offset: 0x000145A3
		[ArrayParameter(typeof(DatabaseParameterInfo), "parameter")]
		public IList<DatabaseParameterInfo> Parameters { get; private set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x000163AC File Offset: 0x000145AC
		// (set) Token: 0x06000843 RID: 2115 RVA: 0x000163B4 File Offset: 0x000145B4
		internal DbProviderFactory ProviderFactory { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x000163BD File Offset: 0x000145BD
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x000163C5 File Offset: 0x000145C5
		internal ConnectionStringSettingsCollection ConnectionStringsSettings { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x000163CE File Offset: 0x000145CE
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x000163D6 File Offset: 0x000145D6
		internal Type ConnectionType { get; set; }

		/// <summary>
		/// Performs installation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x06000848 RID: 2120 RVA: 0x000163DF File Offset: 0x000145DF
		public void Install(InstallationContext installationContext)
		{
			this.RunInstallCommands(installationContext, this.InstallDdlCommands);
		}

		/// <summary>
		/// Performs uninstallation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x06000849 RID: 2121 RVA: 0x000163EE File Offset: 0x000145EE
		public void Uninstall(InstallationContext installationContext)
		{
			this.RunInstallCommands(installationContext, this.UninstallDdlCommands);
		}

		/// <summary>
		/// Determines whether the item is installed.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		/// <returns>
		/// Value indicating whether the item is installed or null if it is not possible to determine.
		/// </returns>
		// Token: 0x0600084A RID: 2122 RVA: 0x00016400 File Offset: 0x00014600
		public bool? IsInstalled(InstallationContext installationContext)
		{
			return null;
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00016418 File Offset: 0x00014618
		internal IDbConnection OpenConnection(string connectionString)
		{
			IDbConnection dbConnection;
			if (this.ProviderFactory != null)
			{
				dbConnection = this.ProviderFactory.CreateConnection();
			}
			else
			{
				dbConnection = (IDbConnection)Activator.CreateInstance(this.ConnectionType);
			}
			dbConnection.ConnectionString = connectionString;
			dbConnection.Open();
			return dbConnection;
		}

		/// <summary>
		/// Initializes the target. Can be used by inheriting classes
		/// to initialize logging.
		/// </summary>
		// Token: 0x0600084C RID: 2124 RVA: 0x0001645C File Offset: 0x0001465C
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			bool flag = false;
			if (!string.IsNullOrEmpty(this.ConnectionStringName))
			{
				ConnectionStringSettings connectionStringSettings = this.ConnectionStringsSettings[this.ConnectionStringName];
				if (connectionStringSettings == null)
				{
					throw new NLogConfigurationException("Connection string '" + this.ConnectionStringName + "' is not declared in <connectionStrings /> section.");
				}
				this.ConnectionString = SimpleLayout.Escape(connectionStringSettings.ConnectionString);
				this.ProviderFactory = DbProviderFactories.GetFactory(connectionStringSettings.ProviderName);
				flag = true;
			}
			if (!flag)
			{
				foreach (object obj in DbProviderFactories.GetFactoryClasses().Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if ((string)dataRow["InvariantName"] == this.DBProvider)
					{
						this.ProviderFactory = DbProviderFactories.GetFactory(this.DBProvider);
						flag = true;
					}
				}
			}
			if (!flag)
			{
				string key;
				switch (key = this.DBProvider.ToUpper(CultureInfo.InvariantCulture))
				{
				case "SQLSERVER":
				case "MSSQL":
				case "MICROSOFT":
				case "MSDE":
					this.ConnectionType = DatabaseTarget.systemDataAssembly.GetType("System.Data.SqlClient.SqlConnection", true);
					return;
				case "OLEDB":
					this.ConnectionType = DatabaseTarget.systemDataAssembly.GetType("System.Data.OleDb.OleDbConnection", true);
					return;
				case "ODBC":
					this.ConnectionType = DatabaseTarget.systemDataAssembly.GetType("System.Data.Odbc.OdbcConnection", true);
					return;
				}
				this.ConnectionType = Type.GetType(this.DBProvider, true);
			}
		}

		/// <summary>
		/// Closes the target and releases any unmanaged resources.
		/// </summary>
		// Token: 0x0600084D RID: 2125 RVA: 0x0001665C File Offset: 0x0001485C
		protected override void CloseTarget()
		{
			base.CloseTarget();
			this.CloseConnection();
		}

		/// <summary>
		/// Writes the specified logging event to the database. It creates
		/// a new database command, prepares parameters for it by calculating
		/// layouts and executes the command.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x0600084E RID: 2126 RVA: 0x0001666C File Offset: 0x0001486C
		protected override void Write(LogEventInfo logEvent)
		{
			try
			{
				this.WriteEventToDatabase(logEvent);
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Error("Error when writing to database {0}", new object[]
				{
					ex
				});
				this.CloseConnection();
				throw;
			}
			finally
			{
				if (!this.KeepConnection)
				{
					this.CloseConnection();
				}
			}
		}

		/// <summary>
		/// Writes an array of logging events to the log target. By default it iterates on all
		/// events and passes them to "Write" method. Inheriting classes can use this method to
		/// optimize batch writes.
		/// </summary>
		/// <param name="logEvents">Logging events to be written out.</param>
		// Token: 0x0600084F RID: 2127 RVA: 0x000166E8 File Offset: 0x000148E8
		protected override void Write(AsyncLogEventInfo[] logEvents)
		{
			Dictionary<string, List<AsyncLogEventInfo>> dictionary = logEvents.BucketSort((AsyncLogEventInfo c) => this.BuildConnectionString(c.LogEvent));
			try
			{
				foreach (KeyValuePair<string, List<AsyncLogEventInfo>> keyValuePair in dictionary)
				{
					foreach (AsyncLogEventInfo asyncLogEventInfo in keyValuePair.Value)
					{
						try
						{
							this.WriteEventToDatabase(asyncLogEventInfo.LogEvent);
							asyncLogEventInfo.Continuation(null);
						}
						catch (Exception ex)
						{
							if (ex.MustBeRethrown())
							{
								throw;
							}
							InternalLogger.Error("Error when writing to database {0}", new object[]
							{
								ex
							});
							this.CloseConnection();
							asyncLogEventInfo.Continuation(ex);
						}
					}
				}
			}
			finally
			{
				if (!this.KeepConnection)
				{
					this.CloseConnection();
				}
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00016804 File Offset: 0x00014A04
		private void WriteEventToDatabase(LogEventInfo logEvent)
		{
			this.EnsureConnectionOpen(this.BuildConnectionString(logEvent));
			IDbCommand dbCommand = this.activeConnection.CreateCommand();
			dbCommand.CommandText = this.CommandText.Render(logEvent);
			InternalLogger.Trace("Executing {0}: {1}", new object[]
			{
				dbCommand.CommandType,
				dbCommand.CommandText
			});
			foreach (DatabaseParameterInfo databaseParameterInfo in this.Parameters)
			{
				IDbDataParameter dbDataParameter = dbCommand.CreateParameter();
				dbDataParameter.Direction = ParameterDirection.Input;
				if (databaseParameterInfo.Name != null)
				{
					dbDataParameter.ParameterName = databaseParameterInfo.Name;
				}
				if (databaseParameterInfo.Size != 0)
				{
					dbDataParameter.Size = databaseParameterInfo.Size;
				}
				if (databaseParameterInfo.Precision != 0)
				{
					dbDataParameter.Precision = databaseParameterInfo.Precision;
				}
				if (databaseParameterInfo.Scale != 0)
				{
					dbDataParameter.Scale = databaseParameterInfo.Scale;
				}
				string value = databaseParameterInfo.Layout.Render(logEvent);
				dbDataParameter.Value = value;
				dbCommand.Parameters.Add(dbDataParameter);
				InternalLogger.Trace("  Parameter: '{0}' = '{1}' ({2})", new object[]
				{
					dbDataParameter.ParameterName,
					dbDataParameter.Value,
					dbDataParameter.DbType
				});
			}
			int num = dbCommand.ExecuteNonQuery();
			InternalLogger.Trace("Finished execution, result = {0}", new object[]
			{
				num
			});
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0001698C File Offset: 0x00014B8C
		private string BuildConnectionString(LogEventInfo logEvent)
		{
			if (this.ConnectionString != null)
			{
				return this.ConnectionString.Render(logEvent);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Server=");
			stringBuilder.Append(this.DBHost.Render(logEvent));
			stringBuilder.Append(";");
			if (this.DBUserName == null)
			{
				stringBuilder.Append("Trusted_Connection=SSPI;");
			}
			else
			{
				stringBuilder.Append("User id=");
				stringBuilder.Append(this.DBUserName.Render(logEvent));
				stringBuilder.Append(";Password=");
				stringBuilder.Append(this.DBPassword.Render(logEvent));
				stringBuilder.Append(";");
			}
			if (this.DBDatabase != null)
			{
				stringBuilder.Append("Database=");
				stringBuilder.Append(this.DBDatabase.Render(logEvent));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00016A6C File Offset: 0x00014C6C
		private void EnsureConnectionOpen(string connectionString)
		{
			if (this.activeConnection != null && this.activeConnectionString != connectionString)
			{
				this.CloseConnection();
			}
			if (this.activeConnection != null)
			{
				return;
			}
			this.activeConnection = this.OpenConnection(connectionString);
			this.activeConnectionString = connectionString;
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00016AA7 File Offset: 0x00014CA7
		private void CloseConnection()
		{
			if (this.activeConnection != null)
			{
				this.activeConnection.Close();
				this.activeConnection = null;
				this.activeConnectionString = null;
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00016ACC File Offset: 0x00014CCC
		private void RunInstallCommands(InstallationContext installationContext, IEnumerable<DatabaseCommandInfo> commands)
		{
			LogEventInfo logEvent = installationContext.CreateLogEvent();
			try
			{
				foreach (DatabaseCommandInfo databaseCommandInfo in commands)
				{
					string connectionString;
					if (databaseCommandInfo.ConnectionString != null)
					{
						connectionString = databaseCommandInfo.ConnectionString.Render(logEvent);
					}
					else if (this.InstallConnectionString != null)
					{
						connectionString = this.InstallConnectionString.Render(logEvent);
					}
					else
					{
						connectionString = this.BuildConnectionString(logEvent);
					}
					this.EnsureConnectionOpen(connectionString);
					IDbCommand dbCommand = this.activeConnection.CreateCommand();
					dbCommand.CommandType = databaseCommandInfo.CommandType;
					dbCommand.CommandText = databaseCommandInfo.Text.Render(logEvent);
					try
					{
						installationContext.Trace("Executing {0} '{1}'", new object[]
						{
							dbCommand.CommandType,
							dbCommand.CommandText
						});
						dbCommand.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
						if (ex.MustBeRethrown())
						{
							throw;
						}
						if (!databaseCommandInfo.IgnoreFailures && !installationContext.IgnoreFailures)
						{
							installationContext.Error(ex.Message, new object[0]);
							throw;
						}
						installationContext.Warning(ex.Message, new object[0]);
					}
				}
			}
			finally
			{
				this.CloseConnection();
			}
		}

		// Token: 0x0400026E RID: 622
		private static Assembly systemDataAssembly = typeof(IDbConnection).Assembly;

		// Token: 0x0400026F RID: 623
		private IDbConnection activeConnection;

		// Token: 0x04000270 RID: 624
		private string activeConnectionString;
	}
}
