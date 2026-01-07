using System;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Transactions;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000026 RID: 38
	[CustomFactory(typeof(DatabaseCustomFactory))]
	[ConfigurationNameMapper(typeof(DatabaseMapper))]
	public abstract class Database : IInstrumentationEventProvider
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00003EC0 File Offset: 0x00002EC0
		protected Database(string connectionString, DbProviderFactory dbProviderFactory)
		{
			if (string.IsNullOrEmpty(connectionString))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "connectionString");
			}
			if (dbProviderFactory == null)
			{
				throw new ArgumentNullException("dbProviderFactory");
			}
			this.connectionString = new ConnectionString(connectionString, Database.VALID_USER_ID_TOKENS, Database.VALID_PASSWORD_TOKENS);
			this.dbProviderFactory = dbProviderFactory;
			this.instrumentationProvider = new DataInstrumentationProvider();
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00003F21 File Offset: 0x00002F21
		public string ConnectionString
		{
			get
			{
				return this.connectionString.ToString();
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00003F2E File Offset: 0x00002F2E
		protected string ConnectionStringNoCredentials
		{
			get
			{
				return this.connectionString.ToStringNoCredentials();
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00003F3B File Offset: 0x00002F3B
		public string ConnectionStringWithoutCredentials
		{
			get
			{
				return this.ConnectionStringNoCredentials;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00003F43 File Offset: 0x00002F43
		public DbProviderFactory DbProviderFactory
		{
			get
			{
				return this.dbProviderFactory;
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003F4B File Offset: 0x00002F4B
		public void AddInParameter(DbCommand command, string name, DbType dbType)
		{
			this.AddParameter(command, name, dbType, ParameterDirection.Input, string.Empty, DataRowVersion.Default, null);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00003F62 File Offset: 0x00002F62
		public void AddInParameter(DbCommand command, string name, DbType dbType, object value)
		{
			this.AddParameter(command, name, dbType, ParameterDirection.Input, string.Empty, DataRowVersion.Default, value);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00003F7C File Offset: 0x00002F7C
		public void AddInParameter(DbCommand command, string name, DbType dbType, string sourceColumn, DataRowVersion sourceVersion)
		{
			this.AddParameter(command, name, dbType, 0, ParameterDirection.Input, true, 0, 0, sourceColumn, sourceVersion, null);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00003F9C File Offset: 0x00002F9C
		public void AddOutParameter(DbCommand command, string name, DbType dbType, int size)
		{
			this.AddParameter(command, name, dbType, size, ParameterDirection.Output, true, 0, 0, string.Empty, DataRowVersion.Default, DBNull.Value);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00003FC8 File Offset: 0x00002FC8
		public virtual void AddParameter(DbCommand command, string name, DbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			DbParameter value2 = this.CreateParameter(name, dbType, size, direction, nullable, precision, scale, sourceColumn, sourceVersion, value);
			command.Parameters.Add(value2);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00003FFC File Offset: 0x00002FFC
		public void AddParameter(DbCommand command, string name, DbType dbType, ParameterDirection direction, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			this.AddParameter(command, name, dbType, 0, direction, false, 0, 0, sourceColumn, sourceVersion, value);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004020 File Offset: 0x00003020
		private void AssignParameterValues(DbCommand command, object[] values)
		{
			int num = this.UserParametersStartIndex();
			for (int i = 0; i < values.Length; i++)
			{
				IDataParameter dataParameter = command.Parameters[i + num];
				this.SetParameterValue(command, dataParameter.ParameterName, values[i]);
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004064 File Offset: 0x00003064
		private static DbTransaction BeginTransaction(DbConnection connection)
		{
			return connection.BeginTransaction();
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004079 File Offset: 0x00003079
		public virtual string BuildParameterName(string name)
		{
			return name;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000407C File Offset: 0x0000307C
		public static void ClearParameterCache()
		{
			Database.parameterCache.Clear();
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004088 File Offset: 0x00003088
		private static void CommitTransaction(IDbTransaction tran)
		{
			tran.Commit();
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004090 File Offset: 0x00003090
		protected virtual void ConfigureParameter(DbParameter param, string name, DbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			param.DbType = dbType;
			param.Size = size;
			param.Value = (value ?? DBNull.Value);
			param.Direction = direction;
			param.IsNullable = nullable;
			param.SourceColumn = sourceColumn;
			param.SourceVersion = sourceVersion;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000040E0 File Offset: 0x000030E0
		private DbCommand CreateCommandByCommandType(CommandType commandType, string commandText)
		{
			DbCommand dbCommand = this.dbProviderFactory.CreateCommand();
			dbCommand.CommandType = commandType;
			dbCommand.CommandText = commandText;
			return dbCommand;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004108 File Offset: 0x00003108
		public virtual DbConnection CreateConnection()
		{
			DbConnection dbConnection = this.dbProviderFactory.CreateConnection();
			dbConnection.ConnectionString = this.ConnectionString;
			return dbConnection;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004130 File Offset: 0x00003130
		protected DbParameter CreateParameter(string name, DbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			DbParameter dbParameter = this.CreateParameter(name);
			this.ConfigureParameter(dbParameter, name, dbType, size, direction, nullable, precision, scale, sourceColumn, sourceVersion, value);
			return dbParameter;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004160 File Offset: 0x00003160
		protected DbParameter CreateParameter(string name)
		{
			DbParameter dbParameter = this.dbProviderFactory.CreateParameter();
			dbParameter.ParameterName = this.BuildParameterName(name);
			return dbParameter;
		}

		// Token: 0x060000C5 RID: 197
		protected abstract void DeriveParameters(DbCommand discoveryCommand);

		// Token: 0x060000C6 RID: 198 RVA: 0x00004188 File Offset: 0x00003188
		public void DiscoverParameters(DbCommand command)
		{
			using (Database.ConnectionWrapper openConnection = this.GetOpenConnection())
			{
				using (DbCommand dbCommand = this.CreateCommandByCommandType(command.CommandType, command.CommandText))
				{
					dbCommand.Connection = openConnection.Connection;
					this.DeriveParameters(dbCommand);
					foreach (object obj in dbCommand.Parameters)
					{
						IDataParameter dataParameter = (IDataParameter)obj;
						IDataParameter value = (IDataParameter)((ICloneable)dataParameter).Clone();
						command.Parameters.Add(value);
					}
				}
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000425C File Offset: 0x0000325C
		protected int DoExecuteNonQuery(DbCommand command)
		{
			int result;
			try
			{
				DateTime now = DateTime.Now;
				int num = command.ExecuteNonQuery();
				this.instrumentationProvider.FireCommandExecutedEvent(now);
				result = num;
			}
			catch (Exception exception)
			{
				this.instrumentationProvider.FireCommandFailedEvent(command.CommandText, this.ConnectionStringNoCredentials, exception);
				throw;
			}
			return result;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000042B4 File Offset: 0x000032B4
		private IDataReader DoExecuteReader(DbCommand command, CommandBehavior cmdBehavior)
		{
			IDataReader result;
			try
			{
				DateTime now = DateTime.Now;
				IDataReader dataReader = command.ExecuteReader(cmdBehavior);
				this.instrumentationProvider.FireCommandExecutedEvent(now);
				result = dataReader;
			}
			catch (Exception exception)
			{
				this.instrumentationProvider.FireCommandFailedEvent(command.CommandText, this.ConnectionStringNoCredentials, exception);
				throw;
			}
			return result;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000430C File Offset: 0x0000330C
		private object DoExecuteScalar(IDbCommand command)
		{
			object result;
			try
			{
				DateTime now = DateTime.Now;
				object obj = command.ExecuteScalar();
				this.instrumentationProvider.FireCommandExecutedEvent(now);
				result = obj;
			}
			catch (Exception exception)
			{
				this.instrumentationProvider.FireCommandFailedEvent(command.CommandText, this.ConnectionStringNoCredentials, exception);
				throw;
			}
			return result;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004364 File Offset: 0x00003364
		private void DoLoadDataSet(IDbCommand command, DataSet dataSet, string[] tableNames)
		{
			if (tableNames == null)
			{
				throw new ArgumentNullException("tableNames");
			}
			if (tableNames.Length == 0)
			{
				throw new ArgumentException(Resources.ExceptionTableNameArrayEmpty, "tableNames");
			}
			for (int i = 0; i < tableNames.Length; i++)
			{
				if (string.IsNullOrEmpty(tableNames[i]))
				{
					throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "tableNames[" + i + "]");
				}
			}
			using (DbDataAdapter dataAdapter = this.GetDataAdapter(UpdateBehavior.Standard))
			{
				((IDbDataAdapter)dataAdapter).SelectCommand = command;
				try
				{
					DateTime now = DateTime.Now;
					string text = "Table";
					for (int j = 0; j < tableNames.Length; j++)
					{
						string sourceTable = (j == 0) ? text : (text + j);
						dataAdapter.TableMappings.Add(sourceTable, tableNames[j]);
					}
					dataAdapter.Fill(dataSet);
					this.instrumentationProvider.FireCommandExecutedEvent(now);
				}
				catch (Exception exception)
				{
					this.instrumentationProvider.FireCommandFailedEvent(command.CommandText, this.ConnectionStringNoCredentials, exception);
					throw;
				}
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000447C File Offset: 0x0000347C
		private int DoUpdateDataSet(UpdateBehavior behavior, DataSet dataSet, string tableName, IDbCommand insertCommand, IDbCommand updateCommand, IDbCommand deleteCommand, int? updateBatchSize)
		{
			if (string.IsNullOrEmpty(tableName))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "tableName");
			}
			if (dataSet == null)
			{
				throw new ArgumentNullException("dataSet");
			}
			if (insertCommand == null && updateCommand == null && deleteCommand == null)
			{
				throw new ArgumentException(Resources.ExceptionMessageUpdateDataSetArgumentFailure);
			}
			int result;
			using (DbDataAdapter dataAdapter = this.GetDataAdapter(behavior))
			{
				IDbDataAdapter dbDataAdapter = dataAdapter;
				if (insertCommand != null)
				{
					dbDataAdapter.InsertCommand = insertCommand;
				}
				if (updateCommand != null)
				{
					dbDataAdapter.UpdateCommand = updateCommand;
				}
				if (deleteCommand != null)
				{
					dbDataAdapter.DeleteCommand = deleteCommand;
				}
				if (updateBatchSize != null)
				{
					dataAdapter.UpdateBatchSize = updateBatchSize.Value;
					if (insertCommand != null)
					{
						dataAdapter.InsertCommand.UpdatedRowSource = UpdateRowSource.None;
					}
					if (updateCommand != null)
					{
						dataAdapter.UpdateCommand.UpdatedRowSource = UpdateRowSource.None;
					}
					if (deleteCommand != null)
					{
						dataAdapter.DeleteCommand.UpdatedRowSource = UpdateRowSource.None;
					}
				}
				try
				{
					DateTime now = DateTime.Now;
					int num = dataAdapter.Update(dataSet.Tables[tableName]);
					this.instrumentationProvider.FireCommandExecutedEvent(now);
					result = num;
				}
				catch (Exception exception)
				{
					this.instrumentationProvider.FireCommandFailedEvent("DbDataAdapter.Update() " + tableName, this.ConnectionStringNoCredentials, exception);
					throw;
				}
			}
			return result;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000045B0 File Offset: 0x000035B0
		public virtual DataSet ExecuteDataSet(DbCommand command)
		{
			DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			this.LoadDataSet(command, dataSet, "Table");
			return dataSet;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000045DC File Offset: 0x000035DC
		public virtual DataSet ExecuteDataSet(DbCommand command, DbTransaction transaction)
		{
			DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			this.LoadDataSet(command, dataSet, "Table", transaction);
			return dataSet;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000460C File Offset: 0x0000360C
		public virtual DataSet ExecuteDataSet(string storedProcedureName, params object[] parameterValues)
		{
			DataSet result;
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				result = this.ExecuteDataSet(storedProcCommand);
			}
			return result;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004648 File Offset: 0x00003648
		public virtual DataSet ExecuteDataSet(DbTransaction transaction, string storedProcedureName, params object[] parameterValues)
		{
			DataSet result;
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				result = this.ExecuteDataSet(storedProcCommand, transaction);
			}
			return result;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004684 File Offset: 0x00003684
		public virtual DataSet ExecuteDataSet(CommandType commandType, string commandText)
		{
			DataSet result;
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				result = this.ExecuteDataSet(dbCommand);
			}
			return result;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000046C0 File Offset: 0x000036C0
		public virtual DataSet ExecuteDataSet(DbTransaction transaction, CommandType commandType, string commandText)
		{
			DataSet result;
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				result = this.ExecuteDataSet(dbCommand, transaction);
			}
			return result;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000046FC File Offset: 0x000036FC
		public virtual int ExecuteNonQuery(DbCommand command)
		{
			int result;
			using (Database.ConnectionWrapper openConnection = this.GetOpenConnection())
			{
				Database.PrepareCommand(command, openConnection.Connection);
				result = this.DoExecuteNonQuery(command);
			}
			return result;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00004744 File Offset: 0x00003744
		public virtual int ExecuteNonQuery(DbCommand command, DbTransaction transaction)
		{
			Database.PrepareCommand(command, transaction);
			return this.DoExecuteNonQuery(command);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00004754 File Offset: 0x00003754
		public virtual int ExecuteNonQuery(string storedProcedureName, params object[] parameterValues)
		{
			int result;
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				result = this.ExecuteNonQuery(storedProcCommand);
			}
			return result;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00004790 File Offset: 0x00003790
		public virtual int ExecuteNonQuery(DbTransaction transaction, string storedProcedureName, params object[] parameterValues)
		{
			int result;
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				result = this.ExecuteNonQuery(storedProcCommand, transaction);
			}
			return result;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000047CC File Offset: 0x000037CC
		public virtual int ExecuteNonQuery(CommandType commandType, string commandText)
		{
			int result;
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				result = this.ExecuteNonQuery(dbCommand);
			}
			return result;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004808 File Offset: 0x00003808
		public virtual int ExecuteNonQuery(DbTransaction transaction, CommandType commandType, string commandText)
		{
			int result;
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				result = this.ExecuteNonQuery(dbCommand, transaction);
			}
			return result;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004844 File Offset: 0x00003844
		public virtual IDataReader ExecuteReader(DbCommand command)
		{
			Database.ConnectionWrapper openConnection = this.GetOpenConnection(false);
			IDataReader result;
			try
			{
				Database.PrepareCommand(command, openConnection.Connection);
				if (Transaction.Current != null)
				{
					result = this.DoExecuteReader(command, CommandBehavior.Default);
				}
				else
				{
					result = this.DoExecuteReader(command, CommandBehavior.CloseConnection);
				}
			}
			catch
			{
				openConnection.Connection.Close();
				throw;
			}
			return result;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000048A8 File Offset: 0x000038A8
		public virtual IDataReader ExecuteReader(DbCommand command, DbTransaction transaction)
		{
			Database.PrepareCommand(command, transaction);
			return this.DoExecuteReader(command, CommandBehavior.Default);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000048BC File Offset: 0x000038BC
		public IDataReader ExecuteReader(string storedProcedureName, params object[] parameterValues)
		{
			IDataReader result;
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				result = this.ExecuteReader(storedProcCommand);
			}
			return result;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000048F8 File Offset: 0x000038F8
		public IDataReader ExecuteReader(DbTransaction transaction, string storedProcedureName, params object[] parameterValues)
		{
			IDataReader result;
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				result = this.ExecuteReader(storedProcCommand, transaction);
			}
			return result;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004934 File Offset: 0x00003934
		public IDataReader ExecuteReader(CommandType commandType, string commandText)
		{
			IDataReader result;
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				result = this.ExecuteReader(dbCommand);
			}
			return result;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00004970 File Offset: 0x00003970
		public IDataReader ExecuteReader(DbTransaction transaction, CommandType commandType, string commandText)
		{
			IDataReader result;
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				result = this.ExecuteReader(dbCommand, transaction);
			}
			return result;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000049AC File Offset: 0x000039AC
		public virtual object ExecuteScalar(DbCommand command)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			object result;
			using (Database.ConnectionWrapper openConnection = this.GetOpenConnection())
			{
				Database.PrepareCommand(command, openConnection.Connection);
				result = this.DoExecuteScalar(command);
			}
			return result;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004A00 File Offset: 0x00003A00
		public virtual object ExecuteScalar(DbCommand command, DbTransaction transaction)
		{
			Database.PrepareCommand(command, transaction);
			return this.DoExecuteScalar(command);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004A10 File Offset: 0x00003A10
		public virtual object ExecuteScalar(string storedProcedureName, params object[] parameterValues)
		{
			object result;
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				result = this.ExecuteScalar(storedProcCommand);
			}
			return result;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004A4C File Offset: 0x00003A4C
		public virtual object ExecuteScalar(DbTransaction transaction, string storedProcedureName, params object[] parameterValues)
		{
			object result;
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				result = this.ExecuteScalar(storedProcCommand, transaction);
			}
			return result;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004A88 File Offset: 0x00003A88
		public virtual object ExecuteScalar(CommandType commandType, string commandText)
		{
			object result;
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				result = this.ExecuteScalar(dbCommand);
			}
			return result;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004AC4 File Offset: 0x00003AC4
		public virtual object ExecuteScalar(DbTransaction transaction, CommandType commandType, string commandText)
		{
			object result;
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				result = this.ExecuteScalar(dbCommand, transaction);
			}
			return result;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00004B00 File Offset: 0x00003B00
		public DbDataAdapter GetDataAdapter()
		{
			return this.GetDataAdapter(UpdateBehavior.Standard);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00004B0C File Offset: 0x00003B0C
		protected DbDataAdapter GetDataAdapter(UpdateBehavior updateBehavior)
		{
			DbDataAdapter dbDataAdapter = this.dbProviderFactory.CreateDataAdapter();
			if (updateBehavior == UpdateBehavior.Continue)
			{
				this.SetUpRowUpdatedEvent(dbDataAdapter);
			}
			return dbDataAdapter;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004B31 File Offset: 0x00003B31
		public object GetInstrumentationEventProvider()
		{
			return this.instrumentationProvider;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004B3C File Offset: 0x00003B3C
		internal DbConnection GetNewOpenConnection()
		{
			DbConnection dbConnection = null;
			try
			{
				try
				{
					dbConnection = this.CreateConnection();
					dbConnection.Open();
				}
				catch (Exception exception)
				{
					this.instrumentationProvider.FireConnectionFailedEvent(this.ConnectionStringNoCredentials, exception);
					throw;
				}
				this.instrumentationProvider.FireConnectionOpenedEvent();
			}
			catch
			{
				if (dbConnection != null)
				{
					dbConnection.Close();
				}
				throw;
			}
			return dbConnection;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00004BA8 File Offset: 0x00003BA8
		protected Database.ConnectionWrapper GetOpenConnection()
		{
			return this.GetOpenConnection(true);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00004BB4 File Offset: 0x00003BB4
		protected Database.ConnectionWrapper GetOpenConnection(bool disposeInnerConnection)
		{
			DbConnection connection = TransactionScopeConnections.GetConnection(this);
			if (connection != null)
			{
				return new Database.ConnectionWrapper(connection, false);
			}
			return new Database.ConnectionWrapper(this.GetNewOpenConnection(), disposeInnerConnection);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00004BDF File Offset: 0x00003BDF
		public virtual object GetParameterValue(DbCommand command, string name)
		{
			return command.Parameters[this.BuildParameterName(name)].Value;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00004BF8 File Offset: 0x00003BF8
		public DbCommand GetSqlStringCommand(string query)
		{
			if (string.IsNullOrEmpty(query))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "query");
			}
			return this.CreateCommandByCommandType(CommandType.Text, query);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004C1A File Offset: 0x00003C1A
		public virtual DbCommand GetStoredProcCommand(string storedProcedureName)
		{
			if (string.IsNullOrEmpty(storedProcedureName))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "storedProcedureName");
			}
			return this.CreateCommandByCommandType(CommandType.StoredProcedure, storedProcedureName);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00004C3C File Offset: 0x00003C3C
		public virtual DbCommand GetStoredProcCommand(string storedProcedureName, params object[] parameterValues)
		{
			if (string.IsNullOrEmpty(storedProcedureName))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "storedProcedureName");
			}
			DbCommand dbCommand = this.CreateCommandByCommandType(CommandType.StoredProcedure, storedProcedureName);
			Database.parameterCache.SetParameters(dbCommand, this);
			if (!this.SameNumberOfParametersAndValues(dbCommand, parameterValues))
			{
				throw new InvalidOperationException(Resources.ExceptionMessageParameterMatchFailure);
			}
			this.AssignParameterValues(dbCommand, parameterValues);
			return dbCommand;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00004C94 File Offset: 0x00003C94
		public DbCommand GetStoredProcCommandWithSourceColumns(string storedProcedureName, params string[] sourceColumns)
		{
			if (string.IsNullOrEmpty(storedProcedureName))
			{
				throw new ArgumentException(Resources.ExceptionNullOrEmptyString, "storedProcedureName");
			}
			if (sourceColumns == null)
			{
				throw new ArgumentNullException("sourceColumns");
			}
			DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName);
			using (DbConnection dbConnection = this.CreateConnection())
			{
				storedProcCommand.Connection = dbConnection;
				this.DiscoverParameters(storedProcCommand);
			}
			int num = 0;
			foreach (object obj in storedProcCommand.Parameters)
			{
				IDataParameter dataParameter = (IDataParameter)obj;
				if (dataParameter.Direction == ParameterDirection.Input | dataParameter.Direction == ParameterDirection.InputOutput)
				{
					dataParameter.SourceColumn = sourceColumns[num];
					num++;
				}
			}
			return storedProcCommand;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00004D70 File Offset: 0x00003D70
		public virtual void LoadDataSet(DbCommand command, DataSet dataSet, string tableName)
		{
			this.LoadDataSet(command, dataSet, new string[]
			{
				tableName
			});
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00004D94 File Offset: 0x00003D94
		public virtual void LoadDataSet(DbCommand command, DataSet dataSet, string tableName, DbTransaction transaction)
		{
			this.LoadDataSet(command, dataSet, new string[]
			{
				tableName
			}, transaction);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00004DB8 File Offset: 0x00003DB8
		public virtual void LoadDataSet(DbCommand command, DataSet dataSet, string[] tableNames)
		{
			using (Database.ConnectionWrapper openConnection = this.GetOpenConnection())
			{
				Database.PrepareCommand(command, openConnection.Connection);
				this.DoLoadDataSet(command, dataSet, tableNames);
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00004E00 File Offset: 0x00003E00
		public virtual void LoadDataSet(DbCommand command, DataSet dataSet, string[] tableNames, DbTransaction transaction)
		{
			Database.PrepareCommand(command, transaction);
			this.DoLoadDataSet(command, dataSet, tableNames);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00004E14 File Offset: 0x00003E14
		public virtual void LoadDataSet(string storedProcedureName, DataSet dataSet, string[] tableNames, params object[] parameterValues)
		{
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				this.LoadDataSet(storedProcCommand, dataSet, tableNames);
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00004E50 File Offset: 0x00003E50
		public virtual void LoadDataSet(DbTransaction transaction, string storedProcedureName, DataSet dataSet, string[] tableNames, params object[] parameterValues)
		{
			using (DbCommand storedProcCommand = this.GetStoredProcCommand(storedProcedureName, parameterValues))
			{
				this.LoadDataSet(storedProcCommand, dataSet, tableNames, transaction);
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00004E90 File Offset: 0x00003E90
		public virtual void LoadDataSet(CommandType commandType, string commandText, DataSet dataSet, string[] tableNames)
		{
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				this.LoadDataSet(dbCommand, dataSet, tableNames);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00004ECC File Offset: 0x00003ECC
		public void LoadDataSet(DbTransaction transaction, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames)
		{
			using (DbCommand dbCommand = this.CreateCommandByCommandType(commandType, commandText))
			{
				this.LoadDataSet(dbCommand, dataSet, tableNames, transaction);
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00004F0C File Offset: 0x00003F0C
		[Obsolete("Use GetOpenConnection instead.")]
		protected DbConnection OpenConnection()
		{
			return this.GetNewOpenConnection();
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004F14 File Offset: 0x00003F14
		protected static void PrepareCommand(DbCommand command, DbConnection connection)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			command.Connection = connection;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004F39 File Offset: 0x00003F39
		protected static void PrepareCommand(DbCommand command, DbTransaction transaction)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			if (transaction == null)
			{
				throw new ArgumentNullException("transaction");
			}
			Database.PrepareCommand(command, transaction.Connection);
			command.Transaction = transaction;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004F6A File Offset: 0x00003F6A
		private static void RollbackTransaction(IDbTransaction tran)
		{
			tran.Rollback();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004F74 File Offset: 0x00003F74
		protected virtual bool SameNumberOfParametersAndValues(DbCommand command, object[] values)
		{
			int count = command.Parameters.Count;
			int num = values.Length;
			return count == num;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00004F95 File Offset: 0x00003F95
		public virtual void SetParameterValue(DbCommand command, string parameterName, object value)
		{
			command.Parameters[this.BuildParameterName(parameterName)].Value = (value ?? DBNull.Value);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004FB8 File Offset: 0x00003FB8
		protected virtual void SetUpRowUpdatedEvent(DbDataAdapter adapter)
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00004FBC File Offset: 0x00003FBC
		public int UpdateDataSet(DataSet dataSet, string tableName, DbCommand insertCommand, DbCommand updateCommand, DbCommand deleteCommand, UpdateBehavior updateBehavior, int? updateBatchSize)
		{
			int result2;
			using (Database.ConnectionWrapper openConnection = this.GetOpenConnection())
			{
				if (updateBehavior == UpdateBehavior.Transactional && Transaction.Current == null)
				{
					DbTransaction dbTransaction = Database.BeginTransaction(openConnection.Connection);
					try
					{
						int result = this.UpdateDataSet(dataSet, tableName, insertCommand, updateCommand, deleteCommand, dbTransaction, updateBatchSize);
						Database.CommitTransaction(dbTransaction);
						return result;
					}
					catch
					{
						Database.RollbackTransaction(dbTransaction);
						throw;
					}
				}
				if (insertCommand != null)
				{
					Database.PrepareCommand(insertCommand, openConnection.Connection);
				}
				if (updateCommand != null)
				{
					Database.PrepareCommand(updateCommand, openConnection.Connection);
				}
				if (deleteCommand != null)
				{
					Database.PrepareCommand(deleteCommand, openConnection.Connection);
				}
				result2 = this.DoUpdateDataSet(updateBehavior, dataSet, tableName, insertCommand, updateCommand, deleteCommand, updateBatchSize);
			}
			return result2;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005080 File Offset: 0x00004080
		public int UpdateDataSet(DataSet dataSet, string tableName, DbCommand insertCommand, DbCommand updateCommand, DbCommand deleteCommand, UpdateBehavior updateBehavior)
		{
			return this.UpdateDataSet(dataSet, tableName, insertCommand, updateCommand, deleteCommand, updateBehavior, null);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000050A5 File Offset: 0x000040A5
		public int UpdateDataSet(DataSet dataSet, string tableName, DbCommand insertCommand, DbCommand updateCommand, DbCommand deleteCommand, DbTransaction transaction, int? updateBatchSize)
		{
			if (insertCommand != null)
			{
				Database.PrepareCommand(insertCommand, transaction);
			}
			if (updateCommand != null)
			{
				Database.PrepareCommand(updateCommand, transaction);
			}
			if (deleteCommand != null)
			{
				Database.PrepareCommand(deleteCommand, transaction);
			}
			return this.DoUpdateDataSet(UpdateBehavior.Transactional, dataSet, tableName, insertCommand, updateCommand, deleteCommand, updateBatchSize);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000050DC File Offset: 0x000040DC
		public int UpdateDataSet(DataSet dataSet, string tableName, DbCommand insertCommand, DbCommand updateCommand, DbCommand deleteCommand, DbTransaction transaction)
		{
			return this.UpdateDataSet(dataSet, tableName, insertCommand, updateCommand, deleteCommand, transaction, null);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005101 File Offset: 0x00004101
		protected virtual int UserParametersStartIndex()
		{
			return 0;
		}

		// Token: 0x04000031 RID: 49
		private static readonly ParameterCache parameterCache = new ParameterCache();

		// Token: 0x04000032 RID: 50
		private static readonly string VALID_PASSWORD_TOKENS = Resources.Password;

		// Token: 0x04000033 RID: 51
		private static readonly string VALID_USER_ID_TOKENS = Resources.UserName;

		// Token: 0x04000034 RID: 52
		private readonly ConnectionString connectionString;

		// Token: 0x04000035 RID: 53
		private readonly DbProviderFactory dbProviderFactory;

		// Token: 0x04000036 RID: 54
		protected DataInstrumentationProvider instrumentationProvider;

		// Token: 0x02000027 RID: 39
		protected class ConnectionWrapper : IDisposable
		{
			// Token: 0x06000104 RID: 260 RVA: 0x00005124 File Offset: 0x00004124
			public ConnectionWrapper(DbConnection connection, bool disposeConnection)
			{
				this.connection = connection;
				this.disposeConnection = disposeConnection;
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000105 RID: 261 RVA: 0x0000513A File Offset: 0x0000413A
			public DbConnection Connection
			{
				get
				{
					return this.connection;
				}
			}

			// Token: 0x06000106 RID: 262 RVA: 0x00005142 File Offset: 0x00004142
			public void Dispose()
			{
				if (this.disposeConnection)
				{
					this.connection.Dispose();
				}
			}

			// Token: 0x04000037 RID: 55
			private readonly DbConnection connection;

			// Token: 0x04000038 RID: 56
			private readonly bool disposeConnection;
		}
	}
}
