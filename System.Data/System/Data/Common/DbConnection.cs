using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace System.Data.Common
{
	/// <summary>Represents a connection to a database. </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020002E3 RID: 739
	public abstract class DbConnection : Component, IDbConnection, IDisposable
	{
		/// <summary>Gets or sets the string used to open the connection.</summary>
		/// <returns>The connection string used to establish the initial connection. The exact contents of the connection string depend on the specific data source for this connection. The default value is an empty string.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06002E86 RID: 11910
		// (set) Token: 0x06002E87 RID: 11911
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		[SettingsBindable(true)]
		[DefaultValue("")]
		[RecommendedAsConfigurable(true)]
		public abstract string ConnectionString { get; set; }

		/// <summary>Gets the time to wait while establishing a connection before terminating the attempt and generating an error.</summary>
		/// <returns>The time (in seconds) to wait for a connection to open. The default value is determined by the specific type of connection that you are using.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06002E88 RID: 11912 RVA: 0x001278F4 File Offset: 0x00126CF4
		[ResCategory("DataCategory_Data")]
		public virtual int ConnectionTimeout
		{
			get
			{
				return 15;
			}
		}

		/// <summary>Gets the name of the current database after a connection is opened, or the database name specified in the connection string before the connection is opened.</summary>
		/// <returns>The name of the current database or the name of the database to be used after a connection is opened. The default value is an empty string.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06002E89 RID: 11913
		[ResCategory("DataCategory_Data")]
		public abstract string Database { get; }

		/// <summary>Gets the name of the database server to which to connect.</summary>
		/// <returns>The name of the database server to which to connect. The default value is an empty string.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06002E8A RID: 11914
		[ResCategory("DataCategory_Data")]
		public abstract string DataSource { get; }

		/// <summary>Gets the <see cref="T:System.Data.Common.DbProviderFactory" /> for this <see cref="T:System.Data.Common.DbConnection" />.</summary>
		/// <returns>A <see cref="T:System.Data.Common.DbProviderFactory" />.</returns>
		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002E8B RID: 11915 RVA: 0x00127904 File Offset: 0x00126D04
		protected virtual DbProviderFactory DbProviderFactory
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06002E8C RID: 11916 RVA: 0x00127914 File Offset: 0x00126D14
		internal DbProviderFactory ProviderFactory
		{
			get
			{
				return this.DbProviderFactory;
			}
		}

		/// <summary>Gets a string that represents the version of the server to which the object is connected.</summary>
		/// <returns>The version of the database. The format of the string returned depends on the specific type of connection you are using.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002E8D RID: 11917
		[Browsable(false)]
		public abstract string ServerVersion { get; }

		/// <summary>Gets a string that describes the state of the connection.</summary>
		/// <returns>The state of the connection. The format of the string returned depends on the specific type of connection you are using.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002E8E RID: 11918
		[Browsable(false)]
		[ResDescription("DbConnection_State")]
		public abstract ConnectionState State { get; }

		/// <summary>Occurs when the state of the event changes.</summary>
		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06002E8F RID: 11919 RVA: 0x00127928 File Offset: 0x00126D28
		// (remove) Token: 0x06002E90 RID: 11920 RVA: 0x0012794C File Offset: 0x00126D4C
		[ResCategory("DataCategory_StateChange")]
		[ResDescription("DbConnection_StateChange")]
		public virtual event StateChangeEventHandler StateChange
		{
			add
			{
				this._stateChangeEventHandler = (StateChangeEventHandler)Delegate.Combine(this._stateChangeEventHandler, value);
			}
			remove
			{
				this._stateChangeEventHandler = (StateChangeEventHandler)Delegate.Remove(this._stateChangeEventHandler, value);
			}
		}

		/// <summary>Starts a database transaction.</summary>
		/// <returns>An object representing the new transaction.</returns>
		/// <param name="isolationLevel">Specifies the isolation level for the transaction.</param>
		// Token: 0x06002E91 RID: 11921
		protected abstract DbTransaction BeginDbTransaction(IsolationLevel isolationLevel);

		/// <summary>Starts a database transaction.</summary>
		/// <returns>An object representing the new transaction.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002E92 RID: 11922 RVA: 0x00127970 File Offset: 0x00126D70
		public DbTransaction BeginTransaction()
		{
			return this.BeginDbTransaction(IsolationLevel.Unspecified);
		}

		/// <summary>Starts a database transaction with the specified isolation level.</summary>
		/// <returns>An object representing the new transaction.</returns>
		/// <param name="isolationLevel">Specifies the isolation level for the transaction.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002E93 RID: 11923 RVA: 0x00127984 File Offset: 0x00126D84
		public DbTransaction BeginTransaction(IsolationLevel isolationLevel)
		{
			return this.BeginDbTransaction(isolationLevel);
		}

		/// <summary>Begins a database transaction.</summary>
		/// <returns>An object that represents the new transaction.</returns>
		// Token: 0x06002E94 RID: 11924 RVA: 0x00127998 File Offset: 0x00126D98
		IDbTransaction IDbConnection.BeginTransaction()
		{
			return this.BeginDbTransaction(IsolationLevel.Unspecified);
		}

		/// <summary>Begins a database transaction with the specified <see cref="T:System.Data.IsolationLevel" /> value.</summary>
		/// <returns>An object that represents the new transaction.</returns>
		/// <param name="isolationLevel">One of the <see cref="T:System.Data.IsolationLevel" /> values.</param>
		// Token: 0x06002E95 RID: 11925 RVA: 0x001279AC File Offset: 0x00126DAC
		IDbTransaction IDbConnection.BeginTransaction(IsolationLevel isolationLevel)
		{
			return this.BeginDbTransaction(isolationLevel);
		}

		/// <summary>Closes the connection to the database. This is the preferred method of closing any open connection.</summary>
		/// <exception cref="T:System.Data.Common.DbException">The connection-level error that occurred while opening the connection. </exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002E96 RID: 11926
		public abstract void Close();

		/// <summary>Changes the current database for an open connection.</summary>
		/// <param name="databaseName">Specifies the name of the database for the connection to use.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06002E97 RID: 11927
		public abstract void ChangeDatabase(string databaseName);

		/// <summary>Creates and returns a <see cref="T:System.Data.Common.DbCommand" /> object associated with the current connection.</summary>
		/// <returns>A <see cref="T:System.Data.Common.DbCommand" /> object.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002E98 RID: 11928 RVA: 0x001279C0 File Offset: 0x00126DC0
		public DbCommand CreateCommand()
		{
			return this.CreateDbCommand();
		}

		/// <summary>Creates and returns a <see cref="T:System.Data.Common.DbCommand" /> object that is associated with the current connection.</summary>
		/// <returns>A <see cref="T:System.Data.Common.DbCommand" /> object that is associated with the connection.</returns>
		// Token: 0x06002E99 RID: 11929 RVA: 0x001279D4 File Offset: 0x00126DD4
		IDbCommand IDbConnection.CreateCommand()
		{
			return this.CreateDbCommand();
		}

		/// <summary>Creates and returns a <see cref="T:System.Data.Common.DbCommand" /> object associated with the current connection.</summary>
		/// <returns>A <see cref="T:System.Data.Common.DbCommand" /> object.</returns>
		// Token: 0x06002E9A RID: 11930
		protected abstract DbCommand CreateDbCommand();

		/// <summary>Enlists in the specified transaction.</summary>
		/// <param name="transaction">A reference to an existing <see cref="T:System.Transactions.Transaction" /> in which to enlist.</param>
		// Token: 0x06002E9B RID: 11931 RVA: 0x001279E8 File Offset: 0x00126DE8
		public virtual void EnlistTransaction(Transaction transaction)
		{
			throw ADP.NotSupported();
		}

		/// <summary>Returns schema information for the data source of this <see cref="T:System.Data.Common.DbConnection" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that contains schema information.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x06002E9C RID: 11932 RVA: 0x001279FC File Offset: 0x00126DFC
		public virtual DataTable GetSchema()
		{
			throw ADP.NotSupported();
		}

		/// <summary>Returns schema information for the data source of this <see cref="T:System.Data.Common.DbConnection" /> using the specified string for the schema name.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that contains schema information.</returns>
		/// <param name="collectionName">Specifies the name of the schema to return. </param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="collectionName" /> is specified as null.</exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x06002E9D RID: 11933 RVA: 0x00127A10 File Offset: 0x00126E10
		public virtual DataTable GetSchema(string collectionName)
		{
			throw ADP.NotSupported();
		}

		/// <summary>Returns schema information for the data source of this <see cref="T:System.Data.Common.DbConnection" /> using the specified string for the schema name and the specified string array for the restriction values.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that contains schema information.</returns>
		/// <param name="collectionName">Specifies the name of the schema to return.</param>
		/// <param name="restrictionValues">Specifies a set of restriction values for the requested schema.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="collectionName" /> is specified as null.</exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x06002E9E RID: 11934 RVA: 0x00127A24 File Offset: 0x00126E24
		public virtual DataTable GetSchema(string collectionName, string[] restrictionValues)
		{
			throw ADP.NotSupported();
		}

		/// <summary>Raises the <see cref="E:System.Data.Common.DbConnection.StateChange" /> event.</summary>
		/// <param name="stateChange">A <see cref="T:System.Data.StateChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06002E9F RID: 11935 RVA: 0x00127A38 File Offset: 0x00126E38
		protected virtual void OnStateChange(StateChangeEventArgs stateChange)
		{
			if (this._supressStateChangeForReconnection)
			{
				return;
			}
			StateChangeEventHandler stateChangeEventHandler = this._stateChangeEventHandler;
			if (stateChangeEventHandler != null)
			{
				stateChangeEventHandler(this, stateChange);
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x00127A60 File Offset: 0x00126E60
		// (set) Token: 0x06002EA1 RID: 11937 RVA: 0x00127A74 File Offset: 0x00126E74
		internal bool ForceNewConnection { get; set; }

		/// <summary>Opens a database connection with the settings specified by the <see cref="P:System.Data.Common.DbConnection.ConnectionString" />.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002EA2 RID: 11938
		public abstract void Open();

		// Token: 0x06002EA3 RID: 11939 RVA: 0x00127A88 File Offset: 0x00126E88
		public Task OpenAsync()
		{
			return this.OpenAsync(CancellationToken.None);
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x00127AA0 File Offset: 0x00126EA0
		public virtual Task OpenAsync(CancellationToken cancellationToken)
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			if (cancellationToken.IsCancellationRequested)
			{
				taskCompletionSource.SetCanceled();
			}
			else
			{
				try
				{
					this.Open();
					taskCompletionSource.SetResult(null);
				}
				catch (Exception exception)
				{
					taskCompletionSource.SetException(exception);
				}
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x04001CB4 RID: 7348
		private StateChangeEventHandler _stateChangeEventHandler;

		// Token: 0x04001CB5 RID: 7349
		internal bool _supressStateChangeForReconnection;
	}
}
