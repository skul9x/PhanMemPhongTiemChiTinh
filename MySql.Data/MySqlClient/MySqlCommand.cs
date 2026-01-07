using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Text;
using System.Threading;
using MySql.Data.Common;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000059 RID: 89
	[ToolboxBitmap(typeof(MySqlCommand), "MySqlClient.resources.command.bmp")]
	[DesignerCategory("Code")]
	public sealed class MySqlCommand : DbCommand, ICloneable
	{
		// Token: 0x06000446 RID: 1094 RVA: 0x0001A818 File Offset: 0x00019818
		public MySqlCommand()
		{
			this.designTimeVisible = true;
			this.cmdType = CommandType.Text;
			this.parameters = new MySqlParameterCollection(this);
			this.updatedRowSource = UpdateRowSource.Both;
			this.cursorPageSize = 0;
			this.cmdText = string.Empty;
			this.timedOut = false;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001A865 File Offset: 0x00019865
		public MySqlCommand(string cmdText) : this()
		{
			this.CommandText = cmdText;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001A874 File Offset: 0x00019874
		public MySqlCommand(string cmdText, MySqlConnection connection) : this(cmdText)
		{
			this.Connection = connection;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001A884 File Offset: 0x00019884
		public MySqlCommand(string cmdText, MySqlConnection connection, MySqlTransaction transaction) : this(cmdText, connection)
		{
			this.curTransaction = transaction;
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0001A895 File Offset: 0x00019895
		[Browsable(false)]
		public long LastInsertedId
		{
			get
			{
				return this.lastInsertedId;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0001A89D File Offset: 0x0001989D
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0001A8A8 File Offset: 0x000198A8
		[Category("Data")]
		[Description("Command text to execute")]
		[Editor("MySql.Data.Common.Design.SqlCommandTextEditor,MySqlClient.Design", typeof(UITypeEditor))]
		public override string CommandText
		{
			get
			{
				return this.cmdText;
			}
			set
			{
				this.cmdText = value;
				this.statement = null;
				if (this.cmdText != null && this.cmdText.EndsWith("DEFAULT VALUES"))
				{
					this.cmdText = this.cmdText.Substring(0, this.cmdText.Length - 14);
					this.cmdText += "() VALUES ()";
				}
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0001A913 File Offset: 0x00019913
		internal int UpdateCount
		{
			get
			{
				return (int)this.updatedRowCount;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0001A91C File Offset: 0x0001991C
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0001A92F File Offset: 0x0001992F
		[Category("Misc")]
		[Description("Time to wait for command to execute")]
		[DefaultValue(30)]
		public override int CommandTimeout
		{
			get
			{
				if (this.commandTimeout != 0)
				{
					return this.commandTimeout;
				}
				return 30;
			}
			set
			{
				this.commandTimeout = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0001A938 File Offset: 0x00019938
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0001A940 File Offset: 0x00019940
		[Category("Data")]
		public override CommandType CommandType
		{
			get
			{
				return this.cmdType;
			}
			set
			{
				this.cmdType = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0001A949 File Offset: 0x00019949
		[Browsable(false)]
		public bool IsPrepared
		{
			get
			{
				return this.statement != null && this.statement.IsPrepared;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0001A960 File Offset: 0x00019960
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x0001A968 File Offset: 0x00019968
		[Description("Connection used by the command")]
		[Category("Behavior")]
		public new MySqlConnection Connection
		{
			get
			{
				return this.connection;
			}
			set
			{
				if (this.connection != value)
				{
					this.Transaction = null;
				}
				this.connection = value;
				if (this.connection != null && this.commandTimeout == 0)
				{
					this.commandTimeout = (int)this.connection.Settings.DefaultCommandTimeout;
				}
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0001A9A7 File Offset: 0x000199A7
		[Category("Data")]
		[Description("The parameters collection")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public new MySqlParameterCollection Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0001A9AF File Offset: 0x000199AF
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0001A9B7 File Offset: 0x000199B7
		[Browsable(false)]
		public new MySqlTransaction Transaction
		{
			get
			{
				return this.curTransaction;
			}
			set
			{
				this.curTransaction = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0001A9C0 File Offset: 0x000199C0
		internal List<MySqlCommand> Batch
		{
			get
			{
				return this.batch;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0001A9C8 File Offset: 0x000199C8
		internal bool TimedOut
		{
			get
			{
				return this.timedOut;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0001A9D0 File Offset: 0x000199D0
		internal string BatchableCommandText
		{
			get
			{
				return this.batchableCommandText;
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001A9D8 File Offset: 0x000199D8
		public override void Cancel()
		{
			if (!this.connection.driver.Version.isAtLeast(5, 0, 0))
			{
				throw new NotSupportedException(Resources.CancelNotSupported);
			}
			using (MySqlConnection mySqlConnection = new MySqlConnection(this.connection.Settings.GetConnectionString(true)))
			{
				mySqlConnection.Settings.Pooling = false;
				mySqlConnection.Open();
				MySqlCommand mySqlCommand = new MySqlCommand(string.Format("KILL QUERY {0}", this.connection.ServerThread), mySqlConnection);
				mySqlCommand.ExecuteNonQuery();
				this.canceled = true;
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001AA84 File Offset: 0x00019A84
		public new MySqlParameter CreateParameter()
		{
			return (MySqlParameter)this.CreateDbParameter();
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001AA94 File Offset: 0x00019A94
		private void CheckState()
		{
			if (this.connection == null)
			{
				throw new InvalidOperationException("Connection must be valid and open.");
			}
			if (this.connection.State != ConnectionState.Open && !this.connection.SoftClosed)
			{
				throw new InvalidOperationException("Connection must be valid and open.");
			}
			if (this.connection.Reader != null && this.cursorPageSize == 0)
			{
				throw new MySqlException("There is already an open DataReader associated with this Connection which must be closed first.");
			}
			if (this.CommandType == CommandType.StoredProcedure && !this.connection.driver.Version.isAtLeast(5, 0, 0))
			{
				throw new MySqlException("Stored procedures are not supported on this version of MySQL");
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001AB2C File Offset: 0x00019B2C
		public override int ExecuteNonQuery()
		{
			this.lastInsertedId = -1L;
			this.updatedRowCount = -1L;
			MySqlDataReader mySqlDataReader = this.ExecuteReader();
			if (mySqlDataReader != null)
			{
				mySqlDataReader.Close();
				this.lastInsertedId = mySqlDataReader.InsertedId;
				this.updatedRowCount = (long)mySqlDataReader.RecordsAffected;
			}
			return (int)this.updatedRowCount;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001AB79 File Offset: 0x00019B79
		internal void Close()
		{
			if (this.statement != null)
			{
				this.statement.Close();
			}
			if (this.resetSqlSelect)
			{
				new MySqlCommand("SET SQL_SELECT_LIMIT=-1", this.connection).ExecuteNonQuery();
			}
			this.resetSqlSelect = false;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001ABB3 File Offset: 0x00019BB3
		public new MySqlDataReader ExecuteReader()
		{
			return this.ExecuteReader(CommandBehavior.Default);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001ABBC File Offset: 0x00019BBC
		private void TimeoutExpired(object commandObject)
		{
			MySqlCommand mySqlCommand = commandObject as MySqlCommand;
			mySqlCommand.timedOut = true;
			try
			{
				mySqlCommand.Cancel();
			}
			catch (Exception ex)
			{
				if (this.connection.Settings.Logging)
				{
					Logger.LogException(ex);
				}
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001AC0C File Offset: 0x00019C0C
		public new MySqlDataReader ExecuteReader(CommandBehavior behavior)
		{
			this.lastInsertedId = -1L;
			this.CheckState();
			if (this.cmdText == null || this.cmdText.Trim().Length == 0)
			{
				throw new InvalidOperationException(Resources.CommandTextNotInitialized);
			}
			string text = MySqlCommand.TrimSemicolons(this.cmdText);
			this.connection.IsExecutingBuggyQuery = false;
			if (!this.connection.driver.Version.isAtLeast(5, 0, 0) && this.connection.driver.Version.isAtLeast(4, 1, 0))
			{
				string text2 = text;
				if (text2.Length > 17)
				{
					text2 = text.Substring(0, 17);
				}
				text2 = text2.ToLower(CultureInfo.InvariantCulture);
				this.connection.IsExecutingBuggyQuery = (text2.StartsWith("describe") || text2.StartsWith("show table status"));
			}
			if (this.statement == null || !this.statement.IsPrepared)
			{
				if (this.CommandType == CommandType.StoredProcedure)
				{
					this.statement = new StoredProcedure(this, text);
				}
				else
				{
					this.statement = new PreparableStatement(this, text);
				}
			}
			this.statement.Resolve();
			this.HandleCommandBehaviors(behavior);
			this.updatedRowCount = -1L;
			Timer timer = null;
			MySqlDataReader result;
			try
			{
				MySqlDataReader mySqlDataReader = new MySqlDataReader(this, this.statement, behavior);
				this.timedOut = false;
				this.canceled = false;
				this.statement.Execute();
				if (this.connection.driver.Version.isAtLeast(5, 0, 0) && this.commandTimeout > 0)
				{
					TimerCallback callback = new TimerCallback(this.TimeoutExpired);
					timer = new Timer(callback, this, this.CommandTimeout * 1000, -1);
				}
				mySqlDataReader.NextResult();
				this.connection.Reader = mySqlDataReader;
				result = mySqlDataReader;
			}
			catch (MySqlException ex)
			{
				if (ex.Number == 1317)
				{
					if (this.TimedOut)
					{
						throw new MySqlException(Resources.Timeout);
					}
					result = null;
				}
				else
				{
					if (ex.IsFatal)
					{
						this.Connection.Close();
					}
					if (ex.Number == 0)
					{
						throw new MySqlException(Resources.FatalErrorDuringExecute, ex);
					}
					throw;
				}
			}
			finally
			{
				if (timer != null)
				{
					timer.Dispose();
				}
			}
			return result;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001AE44 File Offset: 0x00019E44
		public override object ExecuteScalar()
		{
			this.lastInsertedId = -1L;
			object result = null;
			MySqlDataReader mySqlDataReader = this.ExecuteReader();
			if (mySqlDataReader == null)
			{
				return null;
			}
			try
			{
				if (mySqlDataReader.Read())
				{
					result = mySqlDataReader.GetValue(0);
				}
			}
			finally
			{
				if (mySqlDataReader != null)
				{
					mySqlDataReader.Close();
					this.lastInsertedId = mySqlDataReader.InsertedId;
				}
				mySqlDataReader = null;
			}
			return result;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001AEA4 File Offset: 0x00019EA4
		private void HandleCommandBehaviors(CommandBehavior behavior)
		{
			if ((behavior & CommandBehavior.SchemaOnly) != CommandBehavior.Default)
			{
				new MySqlCommand("SET SQL_SELECT_LIMIT=0", this.connection).ExecuteNonQuery();
				this.resetSqlSelect = true;
				return;
			}
			if ((behavior & CommandBehavior.SingleRow) != CommandBehavior.Default)
			{
				new MySqlCommand("SET SQL_SELECT_LIMIT=1", this.connection).ExecuteNonQuery();
				this.resetSqlSelect = true;
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001AEF8 File Offset: 0x00019EF8
		private void Prepare(int cursorPageSize)
		{
			if (!this.connection.driver.Version.isAtLeast(5, 0, 0) && cursorPageSize > 0)
			{
				throw new InvalidOperationException("Nested commands are only supported on MySQL 5.0 and later");
			}
			string commandText = this.CommandText;
			if (commandText == null || commandText.Trim().Length == 0)
			{
				return;
			}
			if (this.CommandType == CommandType.StoredProcedure)
			{
				this.statement = new StoredProcedure(this, this.CommandText);
			}
			else
			{
				this.statement = new PreparableStatement(this, this.CommandText);
			}
			this.statement.Prepare();
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001AF84 File Offset: 0x00019F84
		public override void Prepare()
		{
			if (this.connection == null)
			{
				throw new InvalidOperationException("The connection property has not been set.");
			}
			if (this.connection.State != ConnectionState.Open)
			{
				throw new InvalidOperationException("The connection is not open.");
			}
			if (!this.connection.driver.Version.isAtLeast(4, 1, 0) || this.connection.Settings.IgnorePrepare)
			{
				return;
			}
			this.Prepare(0);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001AFF4 File Offset: 0x00019FF4
		private static string TrimSemicolons(string sql)
		{
			StringBuilder stringBuilder = new StringBuilder(sql);
			int num = 0;
			while (stringBuilder[num] == ';')
			{
				num++;
			}
			int num2 = stringBuilder.Length - 1;
			while (stringBuilder[num2] == ';')
			{
				num2--;
			}
			return stringBuilder.ToString(num, num2 - num + 1);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001B044 File Offset: 0x0001A044
		internal void AsyncExecuteWrapper(int type, CommandBehavior behavior)
		{
			this.thrownException = null;
			try
			{
				if (type == 1)
				{
					this.ExecuteReader(behavior);
				}
				else
				{
					this.ExecuteNonQuery();
				}
			}
			catch (Exception ex)
			{
				this.thrownException = ex;
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001B08C File Offset: 0x0001A08C
		public IAsyncResult BeginExecuteReader()
		{
			return this.BeginExecuteReader(CommandBehavior.Default);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001B098 File Offset: 0x0001A098
		public IAsyncResult BeginExecuteReader(CommandBehavior behavior)
		{
			MySqlCommand.AsyncDelegate asyncDelegate = new MySqlCommand.AsyncDelegate(this.AsyncExecuteWrapper);
			this.asyncResult = asyncDelegate.BeginInvoke(1, behavior, null, null);
			return this.asyncResult;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001B0C8 File Offset: 0x0001A0C8
		public MySqlDataReader EndExecuteReader(IAsyncResult result)
		{
			result.AsyncWaitHandle.WaitOne();
			if (this.thrownException != null)
			{
				throw this.thrownException;
			}
			return this.connection.Reader;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001B0F0 File Offset: 0x0001A0F0
		public IAsyncResult BeginExecuteNonQuery(AsyncCallback callback, object stateObject)
		{
			MySqlCommand.AsyncDelegate asyncDelegate = new MySqlCommand.AsyncDelegate(this.AsyncExecuteWrapper);
			this.asyncResult = asyncDelegate.BeginInvoke(2, CommandBehavior.Default, callback, stateObject);
			return this.asyncResult;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001B120 File Offset: 0x0001A120
		public IAsyncResult BeginExecuteNonQuery()
		{
			MySqlCommand.AsyncDelegate asyncDelegate = new MySqlCommand.AsyncDelegate(this.AsyncExecuteWrapper);
			this.asyncResult = asyncDelegate.BeginInvoke(2, CommandBehavior.Default, null, null);
			return this.asyncResult;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001B150 File Offset: 0x0001A150
		public int EndExecuteNonQuery(IAsyncResult asyncResult)
		{
			asyncResult.AsyncWaitHandle.WaitOne();
			if (this.thrownException != null)
			{
				throw this.thrownException;
			}
			return (int)this.updatedRowCount;
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001B174 File Offset: 0x0001A174
		internal long EstimatedSize()
		{
			long num = (long)this.CommandText.Length;
			foreach (object obj in this.Parameters)
			{
				MySqlParameter mySqlParameter = (MySqlParameter)obj;
				num += mySqlParameter.EstimatedSize();
			}
			return num;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001B1E0 File Offset: 0x0001A1E0
		object ICloneable.Clone()
		{
			MySqlCommand mySqlCommand = new MySqlCommand(this.cmdText, this.connection, this.curTransaction);
			mySqlCommand.CommandType = this.CommandType;
			mySqlCommand.CommandTimeout = this.CommandTimeout;
			mySqlCommand.batchableCommandText = this.batchableCommandText;
			foreach (object obj in this.parameters)
			{
				MySqlParameter mySqlParameter = (MySqlParameter)obj;
				mySqlCommand.Parameters.Add(((ICloneable)mySqlParameter).Clone());
			}
			return mySqlCommand;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001B284 File Offset: 0x0001A284
		internal void AddToBatch(MySqlCommand command)
		{
			if (this.batch == null)
			{
				this.batch = new List<MySqlCommand>();
			}
			this.batch.Add(command);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001B2A8 File Offset: 0x0001A2A8
		internal string GetCommandTextForBatching()
		{
			if (this.batchableCommandText == null)
			{
				if (string.Compare(this.CommandText.Substring(0, 6), "INSERT", true) == 0)
				{
					MySqlCommand mySqlCommand = new MySqlCommand("SELECT @@sql_mode", this.Connection);
					string text = mySqlCommand.ExecuteScalar().ToString().ToLower(CultureInfo.InvariantCulture);
					SqlTokenizer sqlTokenizer = new SqlTokenizer(this.CommandText);
					sqlTokenizer.AnsiQuotes = (text.IndexOf("ansi_quotes") != -1);
					sqlTokenizer.BackslashEscapes = (text.IndexOf("no_backslash_escapes") == -1);
					for (string text2 = sqlTokenizer.NextToken().ToLower(CultureInfo.InvariantCulture); text2 != null; text2 = sqlTokenizer.NextToken())
					{
						if (text2.ToLower(CultureInfo.InvariantCulture) == "values" && !sqlTokenizer.Quoted)
						{
							text2 = sqlTokenizer.NextToken();
							while (text2 != null && text2 != ")")
							{
								this.batchableCommandText += text2;
								text2 = sqlTokenizer.NextToken();
							}
							if (text2 != null)
							{
								this.batchableCommandText += text2;
							}
							text2 = sqlTokenizer.NextToken();
							if (text2 != null && (text2 == "," || text2.ToLower(CultureInfo.InvariantCulture) == "on"))
							{
								this.batchableCommandText = null;
								break;
							}
						}
					}
				}
				if (this.batchableCommandText == null)
				{
					this.batchableCommandText = this.CommandText;
				}
			}
			return this.batchableCommandText;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001B418 File Offset: 0x0001A418
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.statement != null && this.statement.IsPrepared)
			{
				this.statement.CloseStatement();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0001B444 File Offset: 0x0001A444
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0001B44C File Offset: 0x0001A44C
		[Browsable(false)]
		public override bool DesignTimeVisible
		{
			get
			{
				return this.designTimeVisible;
			}
			set
			{
				this.designTimeVisible = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0001B455 File Offset: 0x0001A455
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x0001B45D File Offset: 0x0001A45D
		public override UpdateRowSource UpdatedRowSource
		{
			get
			{
				return this.updatedRowSource;
			}
			set
			{
				this.updatedRowSource = value;
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001B466 File Offset: 0x0001A466
		protected override DbParameter CreateDbParameter()
		{
			return new MySqlParameter();
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0001B46D File Offset: 0x0001A46D
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x0001B475 File Offset: 0x0001A475
		protected override DbConnection DbConnection
		{
			get
			{
				return this.Connection;
			}
			set
			{
				this.Connection = (MySqlConnection)value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0001B483 File Offset: 0x0001A483
		protected override DbParameterCollection DbParameterCollection
		{
			get
			{
				return this.Parameters;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0001B48B File Offset: 0x0001A48B
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0001B493 File Offset: 0x0001A493
		protected override DbTransaction DbTransaction
		{
			get
			{
				return this.Transaction;
			}
			set
			{
				this.Transaction = (MySqlTransaction)value;
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001B4A1 File Offset: 0x0001A4A1
		protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
		{
			return this.ExecuteReader(behavior);
		}

		// Token: 0x040002E8 RID: 744
		private MySqlConnection connection;

		// Token: 0x040002E9 RID: 745
		private MySqlTransaction curTransaction;

		// Token: 0x040002EA RID: 746
		private string cmdText;

		// Token: 0x040002EB RID: 747
		private CommandType cmdType;

		// Token: 0x040002EC RID: 748
		private long updatedRowCount;

		// Token: 0x040002ED RID: 749
		private UpdateRowSource updatedRowSource;

		// Token: 0x040002EE RID: 750
		private MySqlParameterCollection parameters;

		// Token: 0x040002EF RID: 751
		private int cursorPageSize;

		// Token: 0x040002F0 RID: 752
		private IAsyncResult asyncResult;

		// Token: 0x040002F1 RID: 753
		private bool designTimeVisible;

		// Token: 0x040002F2 RID: 754
		internal long lastInsertedId;

		// Token: 0x040002F3 RID: 755
		private PreparableStatement statement;

		// Token: 0x040002F4 RID: 756
		private int commandTimeout;

		// Token: 0x040002F5 RID: 757
		private bool timedOut;

		// Token: 0x040002F6 RID: 758
		private bool canceled;

		// Token: 0x040002F7 RID: 759
		private bool resetSqlSelect;

		// Token: 0x040002F8 RID: 760
		private List<MySqlCommand> batch;

		// Token: 0x040002F9 RID: 761
		private string batchableCommandText;

		// Token: 0x040002FA RID: 762
		internal string parameterHash;

		// Token: 0x040002FB RID: 763
		internal Exception thrownException;

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x06000480 RID: 1152
		internal delegate void AsyncDelegate(int type, CommandBehavior behavior);
	}
}
