using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Design;
using System.Text;
using System.Transactions;
using MySql.Data.Common;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000053 RID: 83
	[ToolboxBitmap(typeof(MySqlConnection), "MySqlClient.resources.connection.bmp")]
	[DesignerCategory("Code")]
	[ToolboxItem(true)]
	public sealed class MySqlConnection : DbConnection, ICloneable
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060003EC RID: 1004 RVA: 0x000196ED File Offset: 0x000186ED
		// (remove) Token: 0x060003ED RID: 1005 RVA: 0x00019706 File Offset: 0x00018706
		public event MySqlInfoMessageEventHandler InfoMessage;

		// Token: 0x060003EE RID: 1006 RVA: 0x0001971F File Offset: 0x0001871F
		public MySqlConnection()
		{
			this.settings = new MySqlConnectionStringBuilder();
			this.advisor = new UsageAdvisor(this);
			this.database = string.Empty;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00019749 File Offset: 0x00018749
		public MySqlConnection(string connectionString) : this()
		{
			this.ConnectionString = connectionString;
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00019758 File Offset: 0x00018758
		internal PerformanceMonitor PerfMonitor
		{
			get
			{
				return this.perfMonitor;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00019760 File Offset: 0x00018760
		internal ProcedureCache ProcedureCache
		{
			get
			{
				return this.procedureCache;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00019768 File Offset: 0x00018768
		internal MySqlConnectionStringBuilder Settings
		{
			get
			{
				return this.settings;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00019770 File Offset: 0x00018770
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00019778 File Offset: 0x00018778
		internal MySqlDataReader Reader
		{
			get
			{
				return this.dataReader;
			}
			set
			{
				this.dataReader = value;
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00019781 File Offset: 0x00018781
		internal void OnInfoMessage(MySqlInfoMessageEventArgs args)
		{
			if (this.InfoMessage != null)
			{
				this.InfoMessage(this, args);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00019798 File Offset: 0x00018798
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x000197A0 File Offset: 0x000187A0
		internal bool IsExecutingBuggyQuery
		{
			get
			{
				return this.isExecutingBuggyQuery;
			}
			set
			{
				this.isExecutingBuggyQuery = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x000197A9 File Offset: 0x000187A9
		internal bool SoftClosed
		{
			get
			{
				return this.State == ConnectionState.Closed && this.driver != null && this.driver.CurrentTransaction != null;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x000197CE File Offset: 0x000187CE
		[Browsable(false)]
		internal UsageAdvisor UsageAdvisor
		{
			get
			{
				return this.advisor;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x000197D6 File Offset: 0x000187D6
		[Browsable(false)]
		public int ServerThread
		{
			get
			{
				return this.driver.ThreadID;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x000197E3 File Offset: 0x000187E3
		[Browsable(true)]
		public override string DataSource
		{
			get
			{
				return this.settings.Server;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x000197F0 File Offset: 0x000187F0
		[Browsable(true)]
		public override int ConnectionTimeout
		{
			get
			{
				return (int)this.settings.ConnectionTimeout;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x000197FD File Offset: 0x000187FD
		[Browsable(true)]
		public override string Database
		{
			get
			{
				return this.database;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00019805 File Offset: 0x00018805
		[Browsable(false)]
		public bool UseCompression
		{
			get
			{
				return this.settings.UseCompression;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00019812 File Offset: 0x00018812
		[Browsable(false)]
		public override ConnectionState State
		{
			get
			{
				return this.connectionState;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0001981C File Offset: 0x0001881C
		[Browsable(false)]
		public override string ServerVersion
		{
			get
			{
				return this.driver.Version.ToString();
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00019842 File Offset: 0x00018842
		internal Encoding Encoding
		{
			get
			{
				if (this.driver == null)
				{
					return Encoding.Default;
				}
				return this.driver.Encoding;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0001985D File Offset: 0x0001885D
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x00019880 File Offset: 0x00018880
		[Editor("MySql.Data.MySqlClient.Design.ConnectionStringTypeEditor,MySqlClient.Design", typeof(UITypeEditor))]
		[Description("Information used to connect to a DataSource, such as 'Server=xxx;UserId=yyy;Password=zzz;Database=dbdb'.")]
		[Browsable(true)]
		[Category("Data")]
		public override string ConnectionString
		{
			get
			{
				return this.settings.GetConnectionString(!this.hasBeenOpen || this.settings.PersistSecurityInfo);
			}
			set
			{
				if (this.State != ConnectionState.Closed)
				{
					throw new MySqlException("Not allowed to change the 'ConnectionString' property while the connection (state=" + this.State + ").");
				}
				MySqlConnectionStringBuilder mySqlConnectionStringBuilder;
				lock (MySqlConnection.connectionStringCache)
				{
					if (value == null)
					{
						mySqlConnectionStringBuilder = new MySqlConnectionStringBuilder();
					}
					else
					{
						mySqlConnectionStringBuilder = MySqlConnection.connectionStringCache[value];
						if (mySqlConnectionStringBuilder == null)
						{
							mySqlConnectionStringBuilder = new MySqlConnectionStringBuilder(value);
							MySqlConnection.connectionStringCache.Add(value, mySqlConnectionStringBuilder);
						}
					}
				}
				this.settings = mySqlConnectionStringBuilder;
				if (this.settings.Database != null && this.settings.Database.Length > 0)
				{
					this.database = this.settings.Database;
				}
				if (this.driver != null)
				{
					this.driver.Settings = mySqlConnectionStringBuilder;
				}
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00019954 File Offset: 0x00018954
		public override void EnlistTransaction(Transaction transaction)
		{
			if (transaction == null)
			{
				return;
			}
			if (this.driver.CurrentTransaction == null)
			{
				Driver driverInTransaction = DriverTransactionManager.GetDriverInTransaction(transaction);
				if (driverInTransaction != null)
				{
					if (driverInTransaction.IsInActiveUse)
					{
						throw new NotSupportedException(Resources.MultipleConnectionsInTransactionNotSupported);
					}
					string connectionString = driverInTransaction.Settings.GetConnectionString(true);
					string connectionString2 = this.Settings.GetConnectionString(true);
					if (string.Compare(connectionString, connectionString2, true) != 0)
					{
						throw new NotSupportedException(Resources.MultipleConnectionsInTransactionNotSupported);
					}
					this.CloseFully();
					this.driver = driverInTransaction;
				}
				if (this.driver.CurrentTransaction == null)
				{
					MySqlPromotableTransaction mySqlPromotableTransaction = new MySqlPromotableTransaction(this, transaction);
					if (!transaction.EnlistPromotableSinglePhase(mySqlPromotableTransaction))
					{
						throw new NotSupportedException(Resources.DistributedTxnNotSupported);
					}
					this.driver.CurrentTransaction = mySqlPromotableTransaction;
					DriverTransactionManager.SetDriverInTransaction(this.driver);
					this.driver.IsInActiveUse = true;
				}
				return;
			}
			if (this.driver.CurrentTransaction.BaseTransaction == transaction)
			{
				return;
			}
			throw new MySqlException("Already enlisted");
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00019A41 File Offset: 0x00018A41
		public new MySqlTransaction BeginTransaction()
		{
			return this.BeginTransaction(System.Data.IsolationLevel.RepeatableRead);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00019A50 File Offset: 0x00018A50
		public new MySqlTransaction BeginTransaction(System.Data.IsolationLevel iso)
		{
			if (this.State != ConnectionState.Open)
			{
				throw new InvalidOperationException(Resources.ConnectionNotOpen);
			}
			if ((this.driver.ServerStatus & ServerStatusFlags.InTransaction) != (ServerStatusFlags)0)
			{
				throw new InvalidOperationException(Resources.NoNestedTransactions);
			}
			MySqlTransaction result = new MySqlTransaction(this, iso);
			MySqlCommand mySqlCommand = new MySqlCommand("", this);
			mySqlCommand.CommandText = "SET SESSION TRANSACTION ISOLATION LEVEL ";
			if (iso <= System.Data.IsolationLevel.ReadUncommitted)
			{
				if (iso == System.Data.IsolationLevel.Chaos)
				{
					throw new NotSupportedException(Resources.ChaosNotSupported);
				}
				if (iso == System.Data.IsolationLevel.ReadUncommitted)
				{
					MySqlCommand mySqlCommand2 = mySqlCommand;
					mySqlCommand2.CommandText += "READ UNCOMMITTED";
				}
			}
			else if (iso != System.Data.IsolationLevel.ReadCommitted)
			{
				if (iso != System.Data.IsolationLevel.RepeatableRead)
				{
					if (iso == System.Data.IsolationLevel.Serializable)
					{
						MySqlCommand mySqlCommand3 = mySqlCommand;
						mySqlCommand3.CommandText += "SERIALIZABLE";
					}
				}
				else
				{
					MySqlCommand mySqlCommand4 = mySqlCommand;
					mySqlCommand4.CommandText += "REPEATABLE READ";
				}
			}
			else
			{
				MySqlCommand mySqlCommand5 = mySqlCommand;
				mySqlCommand5.CommandText += "READ COMMITTED";
			}
			mySqlCommand.ExecuteNonQuery();
			mySqlCommand.CommandText = "BEGIN";
			mySqlCommand.ExecuteNonQuery();
			return result;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00019B68 File Offset: 0x00018B68
		public override void ChangeDatabase(string databaseName)
		{
			if (databaseName == null || databaseName.Trim().Length == 0)
			{
				throw new ArgumentException(Resources.ParameterIsInvalid, "databaseName");
			}
			if (this.State != ConnectionState.Open)
			{
				throw new InvalidOperationException(Resources.ConnectionNotOpen);
			}
			this.driver.SetDatabase(databaseName);
			this.database = databaseName;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00019BBC File Offset: 0x00018BBC
		internal void SetState(ConnectionState newConnectionState, bool broadcast)
		{
			if (newConnectionState == this.connectionState && !broadcast)
			{
				return;
			}
			ConnectionState originalState = this.connectionState;
			this.connectionState = newConnectionState;
			if (broadcast)
			{
				this.OnStateChange(new StateChangeEventArgs(originalState, this.connectionState));
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00019BF9 File Offset: 0x00018BF9
		public bool Ping()
		{
			if (this.driver != null && this.driver.Ping())
			{
				return true;
			}
			this.driver = null;
			this.SetState(ConnectionState.Closed, true);
			return false;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00019C24 File Offset: 0x00018C24
		public override void Open()
		{
			if (this.State == ConnectionState.Open)
			{
				throw new InvalidOperationException(Resources.ConnectionAlreadyOpen);
			}
			this.SetState(ConnectionState.Connecting, true);
			if (this.settings.AutoEnlist && Transaction.Current != null)
			{
				this.driver = DriverTransactionManager.GetDriverInTransaction(Transaction.Current);
				if (this.driver != null && (this.driver.IsInActiveUse || !this.driver.Settings.EquivalentTo(this.Settings)))
				{
					throw new NotSupportedException(Resources.MultipleConnectionsInTransactionNotSupported);
				}
			}
			try
			{
				if (this.settings.Pooling)
				{
					MySqlPool pool = MySqlPoolManager.GetPool(this.settings);
					if (this.driver == null)
					{
						this.driver = pool.GetConnection();
					}
					this.procedureCache = pool.ProcedureCache;
				}
				else
				{
					if (this.driver == null)
					{
						this.driver = Driver.Create(this.settings);
					}
					this.procedureCache = new ProcedureCache((int)this.settings.ProcedureCacheSize);
				}
			}
			catch (Exception)
			{
				this.SetState(ConnectionState.Closed, true);
				throw;
			}
			if (this.driver.Settings.UseOldSyntax)
			{
				Logger.LogWarning("You are using old syntax that will be removed in future versions");
			}
			this.SetState(ConnectionState.Open, false);
			this.driver.Configure(this);
			if (this.settings.Database != null && this.settings.Database != string.Empty)
			{
				this.ChangeDatabase(this.settings.Database);
			}
			if (this.driver.Version.isAtLeast(5, 0, 0))
			{
				this.schemaProvider = new ISSchemaProvider(this);
			}
			else
			{
				this.schemaProvider = new SchemaProvider(this);
			}
			this.perfMonitor = new PerformanceMonitor(this);
			if (Transaction.Current != null && this.settings.AutoEnlist)
			{
				this.EnlistTransaction(Transaction.Current);
			}
			this.hasBeenOpen = true;
			this.SetState(ConnectionState.Open, true);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00019E10 File Offset: 0x00018E10
		public new MySqlCommand CreateCommand()
		{
			return new MySqlCommand
			{
				Connection = this
			};
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00019E2C File Offset: 0x00018E2C
		object ICloneable.Clone()
		{
			MySqlConnection mySqlConnection = new MySqlConnection();
			string connectionString = this.settings.GetConnectionString(true);
			if (connectionString != null)
			{
				mySqlConnection.ConnectionString = connectionString;
			}
			return mySqlConnection;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00019E57 File Offset: 0x00018E57
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.State == ConnectionState.Open)
			{
				this.Close();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00019E72 File Offset: 0x00018E72
		protected override DbTransaction BeginDbTransaction(System.Data.IsolationLevel isolationLevel)
		{
			if (isolationLevel == System.Data.IsolationLevel.Unspecified)
			{
				return this.BeginTransaction();
			}
			return this.BeginTransaction(isolationLevel);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00019E86 File Offset: 0x00018E86
		protected override DbCommand CreateDbCommand()
		{
			return this.CreateCommand();
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00019E90 File Offset: 0x00018E90
		internal void Abort()
		{
			try
			{
				if (this.settings.Pooling)
				{
					MySqlPoolManager.ReleaseConnection(this.driver);
				}
				else
				{
					this.driver.Close();
				}
			}
			catch (Exception)
			{
			}
			this.SetState(ConnectionState.Closed, true);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00019EE0 File Offset: 0x00018EE0
		internal void CloseFully()
		{
			if (this.settings.Pooling && this.driver.IsOpen)
			{
				if ((this.driver.ServerStatus & ServerStatusFlags.InTransaction) != (ServerStatusFlags)0)
				{
					MySqlTransaction mySqlTransaction = new MySqlTransaction(this, System.Data.IsolationLevel.Unspecified);
					mySqlTransaction.Rollback();
				}
				MySqlPoolManager.ReleaseConnection(this.driver);
			}
			else
			{
				this.driver.Close();
			}
			this.driver = null;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00019F44 File Offset: 0x00018F44
		public override void Close()
		{
			if (this.State == ConnectionState.Closed)
			{
				return;
			}
			if (this.dataReader != null)
			{
				this.dataReader.Close();
			}
			if (this.driver != null)
			{
				if (this.driver.CurrentTransaction == null)
				{
					this.CloseFully();
				}
				else
				{
					this.driver.IsInActiveUse = false;
				}
			}
			this.SetState(ConnectionState.Closed, true);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00019FA0 File Offset: 0x00018FA0
		internal string CurrentDatabase()
		{
			if (this.Database != null && this.Database.Length > 0)
			{
				return this.Database;
			}
			MySqlCommand mySqlCommand = new MySqlCommand("SELECT database()", this);
			return mySqlCommand.ExecuteScalar().ToString();
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00019FE1 File Offset: 0x00018FE1
		public override DataTable GetSchema()
		{
			return this.GetSchema(null);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00019FEA File Offset: 0x00018FEA
		public override DataTable GetSchema(string collectionName)
		{
			if (collectionName == null)
			{
				collectionName = SchemaProvider.MetaCollection;
			}
			return this.GetSchema(collectionName, null);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0001A000 File Offset: 0x00019000
		public override DataTable GetSchema(string collectionName, string[] restrictionValues)
		{
			if (collectionName == null)
			{
				collectionName = SchemaProvider.MetaCollection;
			}
			string[] array = null;
			if (restrictionValues != null)
			{
				array = (string[])restrictionValues.Clone();
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i];
					if (text != null)
					{
						if (text.StartsWith("`"))
						{
							text = text.Substring(1);
						}
						if (text.EndsWith("`"))
						{
							text = text.Substring(0, text.Length - 1);
						}
						array[i] = text;
					}
				}
			}
			return this.schemaProvider.GetSchema(collectionName, array);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0001A082 File Offset: 0x00019082
		public static void ClearPool(MySqlConnection connection)
		{
			MySqlPoolManager.ClearPool(connection.Settings);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0001A08F File Offset: 0x0001908F
		public static void ClearAllPools()
		{
			MySqlPoolManager.ClearAllPools();
		}

		// Token: 0x040002D4 RID: 724
		internal ConnectionState connectionState;

		// Token: 0x040002D5 RID: 725
		internal Driver driver;

		// Token: 0x040002D6 RID: 726
		private MySqlDataReader dataReader;

		// Token: 0x040002D7 RID: 727
		private MySqlConnectionStringBuilder settings;

		// Token: 0x040002D8 RID: 728
		private UsageAdvisor advisor;

		// Token: 0x040002D9 RID: 729
		private bool hasBeenOpen;

		// Token: 0x040002DA RID: 730
		private SchemaProvider schemaProvider;

		// Token: 0x040002DB RID: 731
		private ProcedureCache procedureCache;

		// Token: 0x040002DC RID: 732
		private PerformanceMonitor perfMonitor;

		// Token: 0x040002DD RID: 733
		private bool isExecutingBuggyQuery;

		// Token: 0x040002DE RID: 734
		private string database;

		// Token: 0x040002E0 RID: 736
		private static Cache<string, MySqlConnectionStringBuilder> connectionStringCache = new Cache<string, MySqlConnectionStringBuilder>(0, 25);
	}
}
