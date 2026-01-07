using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;

namespace System.Data.SQLite
{
	// Token: 0x0200001E RID: 30
	[Designer("SQLite.Designer.SQLiteCommandDesigner, SQLite.Designer, Version=1.0.36.0, Culture=neutral, PublicKeyToken=db937bc2d44ff139")]
	[ToolboxItem(true)]
	public sealed class SQLiteCommand : DbCommand, ICloneable
	{
		// Token: 0x06000123 RID: 291 RVA: 0x000AF763 File Offset: 0x000AAB63
		public SQLiteCommand() : this(null, null)
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000AF76D File Offset: 0x000AAB6D
		public SQLiteCommand(string commandText) : this(commandText, null, null)
		{
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000AF778 File Offset: 0x000AAB78
		public SQLiteCommand(string commandText, SQLiteConnection connection) : this(commandText, connection, null)
		{
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000AF783 File Offset: 0x000AAB83
		public SQLiteCommand(SQLiteConnection connection) : this(null, connection, null)
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000AF790 File Offset: 0x000AAB90
		private SQLiteCommand(SQLiteCommand source) : this(source.CommandText, source.Connection, source.Transaction)
		{
			this.CommandTimeout = source.CommandTimeout;
			this.DesignTimeVisible = source.DesignTimeVisible;
			this.UpdatedRowSource = source.UpdatedRowSource;
			foreach (object obj in source._parameterCollection)
			{
				SQLiteParameter sqliteParameter = (SQLiteParameter)obj;
				this.Parameters.Add(sqliteParameter.Clone());
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000AF830 File Offset: 0x000AAC30
		public SQLiteCommand(string commandText, SQLiteConnection connection, SQLiteTransaction transaction)
		{
			this._statementList = null;
			this._activeReader = null;
			this._commandTimeout = 30;
			this._parameterCollection = new SQLiteParameterCollection(this);
			this._designTimeVisible = true;
			this._updateRowSource = UpdateRowSource.None;
			this._transaction = null;
			if (commandText != null)
			{
				this.CommandText = commandText;
			}
			if (connection != null)
			{
				this.DbConnection = connection;
				this._commandTimeout = connection.DefaultTimeout;
			}
			if (transaction != null)
			{
				this.Transaction = transaction;
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000AF8A4 File Offset: 0x000AACA4
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				SQLiteDataReader sqliteDataReader = null;
				if (this._activeReader != null)
				{
					try
					{
						sqliteDataReader = (this._activeReader.Target as SQLiteDataReader);
					}
					catch
					{
					}
				}
				if (sqliteDataReader != null)
				{
					sqliteDataReader._disposeCommand = true;
					this._activeReader = null;
					return;
				}
				this.Connection = null;
				this._parameterCollection.Clear();
				this._commandText = null;
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000AF918 File Offset: 0x000AAD18
		internal void ClearCommands()
		{
			if (this._activeReader != null)
			{
				SQLiteDataReader sqliteDataReader = null;
				try
				{
					sqliteDataReader = (this._activeReader.Target as SQLiteDataReader);
				}
				catch
				{
				}
				if (sqliteDataReader != null)
				{
					sqliteDataReader.Close();
				}
				this._activeReader = null;
			}
			if (this._statementList == null)
			{
				return;
			}
			int count = this._statementList.Count;
			for (int i = 0; i < count; i++)
			{
				this._statementList[i].Dispose();
			}
			this._statementList = null;
			this._parameterCollection.Unbind();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000AF9AC File Offset: 0x000AADAC
		internal SQLiteStatement BuildNextCommand()
		{
			SQLiteStatement sqliteStatement = null;
			SQLiteStatement result;
			try
			{
				if (this._statementList == null)
				{
					this._remainingText = this._commandText;
				}
				sqliteStatement = this._cnn._sql.Prepare(this._cnn, this._remainingText, (this._statementList == null) ? null : this._statementList[this._statementList.Count - 1], (uint)(this._commandTimeout * 1000), out this._remainingText);
				if (sqliteStatement != null)
				{
					sqliteStatement._command = this;
					if (this._statementList == null)
					{
						this._statementList = new List<SQLiteStatement>();
					}
					this._statementList.Add(sqliteStatement);
					this._parameterCollection.MapParameters(sqliteStatement);
					sqliteStatement.BindParameters();
				}
				result = sqliteStatement;
			}
			catch (Exception)
			{
				if (sqliteStatement != null)
				{
					if (this._statementList.Contains(sqliteStatement))
					{
						this._statementList.Remove(sqliteStatement);
					}
					sqliteStatement.Dispose();
				}
				this._remainingText = null;
				throw;
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000AFAA0 File Offset: 0x000AAEA0
		internal SQLiteStatement GetStatement(int index)
		{
			if (this._statementList == null)
			{
				return this.BuildNextCommand();
			}
			if (index != this._statementList.Count)
			{
				SQLiteStatement sqliteStatement = this._statementList[index];
				sqliteStatement.BindParameters();
				return sqliteStatement;
			}
			if (!string.IsNullOrEmpty(this._remainingText))
			{
				return this.BuildNextCommand();
			}
			return null;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000AFAF4 File Offset: 0x000AAEF4
		public override void Cancel()
		{
			if (this._activeReader != null)
			{
				SQLiteDataReader sqliteDataReader = this._activeReader.Target as SQLiteDataReader;
				if (sqliteDataReader != null)
				{
					sqliteDataReader.Cancel();
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000AFB23 File Offset: 0x000AAF23
		// (set) Token: 0x0600012F RID: 303 RVA: 0x000AFB2C File Offset: 0x000AAF2C
		[RefreshProperties(RefreshProperties.All)]
		[Editor("Microsoft.VSDesigner.Data.SQL.Design.SqlCommandTextEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue("")]
		public override string CommandText
		{
			get
			{
				return this._commandText;
			}
			set
			{
				if (this._commandText == value)
				{
					return;
				}
				if (this._activeReader != null && this._activeReader.IsAlive)
				{
					throw new InvalidOperationException("Cannot set CommandText while a DataReader is active");
				}
				this.ClearCommands();
				this._commandText = value;
				SQLiteConnection cnn = this._cnn;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000130 RID: 304 RVA: 0x000AFB7C File Offset: 0x000AAF7C
		// (set) Token: 0x06000131 RID: 305 RVA: 0x000AFB84 File Offset: 0x000AAF84
		[DefaultValue(30)]
		public override int CommandTimeout
		{
			get
			{
				return this._commandTimeout;
			}
			set
			{
				this._commandTimeout = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000AFB8D File Offset: 0x000AAF8D
		// (set) Token: 0x06000133 RID: 307 RVA: 0x000AFB90 File Offset: 0x000AAF90
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(CommandType.Text)]
		public override CommandType CommandType
		{
			get
			{
				return CommandType.Text;
			}
			set
			{
				if (value != CommandType.Text)
				{
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000AFB9C File Offset: 0x000AAF9C
		protected override DbParameter CreateDbParameter()
		{
			return this.CreateParameter();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000AFBA4 File Offset: 0x000AAFA4
		public new SQLiteParameter CreateParameter()
		{
			return new SQLiteParameter();
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000136 RID: 310 RVA: 0x000AFBAB File Offset: 0x000AAFAB
		// (set) Token: 0x06000137 RID: 311 RVA: 0x000AFBB4 File Offset: 0x000AAFB4
		[Editor("Microsoft.VSDesigner.Data.Design.DbConnectionEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue(null)]
		public new SQLiteConnection Connection
		{
			get
			{
				return this._cnn;
			}
			set
			{
				if (this._activeReader != null && this._activeReader.IsAlive)
				{
					throw new InvalidOperationException("Cannot set Connection while a DataReader is active");
				}
				if (this._cnn != null)
				{
					this.ClearCommands();
				}
				this._cnn = value;
				if (this._cnn != null)
				{
					this._version = this._cnn._version;
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000AFC0F File Offset: 0x000AB00F
		// (set) Token: 0x06000139 RID: 313 RVA: 0x000AFC17 File Offset: 0x000AB017
		protected override DbConnection DbConnection
		{
			get
			{
				return this.Connection;
			}
			set
			{
				this.Connection = (SQLiteConnection)value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000AFC25 File Offset: 0x000AB025
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public new SQLiteParameterCollection Parameters
		{
			get
			{
				return this._parameterCollection;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000AFC2D File Offset: 0x000AB02D
		protected override DbParameterCollection DbParameterCollection
		{
			get
			{
				return this.Parameters;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600013C RID: 316 RVA: 0x000AFC35 File Offset: 0x000AB035
		// (set) Token: 0x0600013D RID: 317 RVA: 0x000AFC40 File Offset: 0x000AB040
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new SQLiteTransaction Transaction
		{
			get
			{
				return this._transaction;
			}
			set
			{
				if (this._cnn == null)
				{
					this.Connection = value.Connection;
					this._transaction = value;
					return;
				}
				if (this._activeReader != null && this._activeReader.IsAlive)
				{
					throw new InvalidOperationException("Cannot set Transaction while a DataReader is active");
				}
				if (value != null && value._cnn != this._cnn)
				{
					throw new ArgumentException("Transaction is not associated with the command's connection");
				}
				this._transaction = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600013E RID: 318 RVA: 0x000AFCAC File Offset: 0x000AB0AC
		// (set) Token: 0x0600013F RID: 319 RVA: 0x000AFCB4 File Offset: 0x000AB0B4
		protected override DbTransaction DbTransaction
		{
			get
			{
				return this.Transaction;
			}
			set
			{
				this.Transaction = (SQLiteTransaction)value;
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000AFCC4 File Offset: 0x000AB0C4
		private void InitializeForReader()
		{
			if (this._activeReader != null && this._activeReader.IsAlive)
			{
				throw new InvalidOperationException("DataReader already active on this command");
			}
			if (this._cnn == null)
			{
				throw new InvalidOperationException("No connection associated with this command");
			}
			if (this._cnn.State != ConnectionState.Open)
			{
				throw new InvalidOperationException("Database is not open");
			}
			if (this._cnn._version != this._version)
			{
				this._version = this._cnn._version;
				this.ClearCommands();
			}
			this._parameterCollection.MapParameters(null);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000AFD53 File Offset: 0x000AB153
		protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
		{
			return this.ExecuteReader(behavior);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000AFD5C File Offset: 0x000AB15C
		public new SQLiteDataReader ExecuteReader(CommandBehavior behavior)
		{
			this.InitializeForReader();
			SQLiteDataReader sqliteDataReader = new SQLiteDataReader(this, behavior);
			this._activeReader = new WeakReference(sqliteDataReader, false);
			return sqliteDataReader;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000AFD85 File Offset: 0x000AB185
		public new SQLiteDataReader ExecuteReader()
		{
			return this.ExecuteReader(CommandBehavior.Default);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000AFD8E File Offset: 0x000AB18E
		internal void ClearDataReader()
		{
			this._activeReader = null;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000AFD98 File Offset: 0x000AB198
		public override int ExecuteNonQuery()
		{
			int recordsAffected;
			using (SQLiteDataReader sqliteDataReader = this.ExecuteReader(CommandBehavior.SingleResult | CommandBehavior.SingleRow))
			{
				while (sqliteDataReader.NextResult())
				{
				}
				recordsAffected = sqliteDataReader.RecordsAffected;
			}
			return recordsAffected;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000AFDDC File Offset: 0x000AB1DC
		public override object ExecuteScalar()
		{
			using (SQLiteDataReader sqliteDataReader = this.ExecuteReader(CommandBehavior.SingleResult | CommandBehavior.SingleRow))
			{
				if (sqliteDataReader.Read())
				{
					return sqliteDataReader[0];
				}
			}
			return null;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000AFE24 File Offset: 0x000AB224
		public override void Prepare()
		{
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000AFE26 File Offset: 0x000AB226
		// (set) Token: 0x06000149 RID: 329 RVA: 0x000AFE2E File Offset: 0x000AB22E
		[DefaultValue(UpdateRowSource.None)]
		public override UpdateRowSource UpdatedRowSource
		{
			get
			{
				return this._updateRowSource;
			}
			set
			{
				this._updateRowSource = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600014A RID: 330 RVA: 0x000AFE37 File Offset: 0x000AB237
		// (set) Token: 0x0600014B RID: 331 RVA: 0x000AFE3F File Offset: 0x000AB23F
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(true)]
		[DesignOnly(true)]
		[Browsable(false)]
		public override bool DesignTimeVisible
		{
			get
			{
				return this._designTimeVisible;
			}
			set
			{
				this._designTimeVisible = value;
				TypeDescriptor.Refresh(this);
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000AFE4E File Offset: 0x000AB24E
		public object Clone()
		{
			return new SQLiteCommand(this);
		}

		// Token: 0x04000089 RID: 137
		private string _commandText;

		// Token: 0x0400008A RID: 138
		private SQLiteConnection _cnn;

		// Token: 0x0400008B RID: 139
		private long _version;

		// Token: 0x0400008C RID: 140
		private WeakReference _activeReader;

		// Token: 0x0400008D RID: 141
		internal int _commandTimeout;

		// Token: 0x0400008E RID: 142
		private bool _designTimeVisible;

		// Token: 0x0400008F RID: 143
		private UpdateRowSource _updateRowSource;

		// Token: 0x04000090 RID: 144
		private SQLiteParameterCollection _parameterCollection;

		// Token: 0x04000091 RID: 145
		internal List<SQLiteStatement> _statementList;

		// Token: 0x04000092 RID: 146
		internal string _remainingText;

		// Token: 0x04000093 RID: 147
		private SQLiteTransaction _transaction;
	}
}
