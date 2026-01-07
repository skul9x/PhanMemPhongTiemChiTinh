using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Common
{
	/// <summary>Represents an SQL statement or stored procedure to execute against a data source. Provides a base class for database-specific classes that represent commands.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020002DE RID: 734
	public abstract class DbCommand : Component, IDbCommand, IDisposable
	{
		/// <summary>Gets or sets the text command to run against the data source.</summary>
		/// <returns>The text command to execute. The default value is an empty string ("").</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06002DDA RID: 11738
		// (set) Token: 0x06002DDB RID: 11739
		[DefaultValue("")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbCommand_CommandText")]
		public abstract string CommandText { get; set; }

		/// <summary>Gets or sets the wait time before terminating the attempt to execute a command and generating an error.</summary>
		/// <returns>The time in seconds to wait for the command to execute.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06002DDC RID: 11740
		// (set) Token: 0x06002DDD RID: 11741
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbCommand_CommandTimeout")]
		public abstract int CommandTimeout { get; set; }

		/// <summary>Indicates or specifies how the <see cref="P:System.Data.Common.DbCommand.CommandText" /> property is interpreted.</summary>
		/// <returns>One of the <see cref="T:System.Data.CommandType" /> values. The default is Text.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002DDE RID: 11742
		// (set) Token: 0x06002DDF RID: 11743
		[ResDescription("DbCommand_CommandType")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		[DefaultValue(CommandType.Text)]
		public abstract CommandType CommandType { get; set; }

		/// <summary>Gets or sets the <see cref="T:System.Data.Common.DbConnection" /> used by this <see cref="T:System.Data.Common.DbCommand" />.</summary>
		/// <returns>The connection to the data source.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002DE0 RID: 11744 RVA: 0x00125524 File Offset: 0x00124924
		// (set) Token: 0x06002DE1 RID: 11745 RVA: 0x00125538 File Offset: 0x00124938
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		[Browsable(false)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbCommand_Connection")]
		public DbConnection Connection
		{
			get
			{
				return this.DbConnection;
			}
			set
			{
				this.DbConnection = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.IDbConnection" /> used by this instance of the <see cref="T:System.Data.IDbCommand" />.</summary>
		/// <returns>The connection to the data source.</returns>
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002DE2 RID: 11746 RVA: 0x0012554C File Offset: 0x0012494C
		// (set) Token: 0x06002DE3 RID: 11747 RVA: 0x00125560 File Offset: 0x00124960
		IDbConnection IDbCommand.Connection
		{
			get
			{
				return this.DbConnection;
			}
			set
			{
				this.DbConnection = (DbConnection)value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.Common.DbConnection" /> used by this <see cref="T:System.Data.Common.DbCommand" />.</summary>
		/// <returns>The connection to the data source.</returns>
		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002DE4 RID: 11748
		// (set) Token: 0x06002DE5 RID: 11749
		protected abstract DbConnection DbConnection { get; set; }

		/// <summary>Gets the collection of <see cref="T:System.Data.Common.DbParameter" /> objects.</summary>
		/// <returns>The parameters of the SQL statement or stored procedure.</returns>
		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002DE6 RID: 11750
		protected abstract DbParameterCollection DbParameterCollection { get; }

		/// <summary>Gets or sets the <see cref="P:System.Data.Common.DbCommand.DbTransaction" /> within which this <see cref="T:System.Data.Common.DbCommand" /> object executes.</summary>
		/// <returns>The transaction within which a Command object of a .NET Framework data provider executes. The default value is a null reference (Nothing in Visual Basic).</returns>
		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06002DE7 RID: 11751
		// (set) Token: 0x06002DE8 RID: 11752
		protected abstract DbTransaction DbTransaction { get; set; }

		/// <summary>Gets or sets a value indicating whether the command object should be visible in a customized interface control.</summary>
		/// <returns>true, if the command object should be visible in a control; otherwise false. The default is true.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06002DE9 RID: 11753
		// (set) Token: 0x06002DEA RID: 11754
		[DefaultValue(true)]
		[DesignOnly(true)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public abstract bool DesignTimeVisible { get; set; }

		/// <summary>Gets the collection of <see cref="T:System.Data.Common.DbParameter" /> objects.</summary>
		/// <returns>The parameters of the SQL statement or stored procedure.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06002DEB RID: 11755 RVA: 0x0012557C File Offset: 0x0012497C
		[ResDescription("DbCommand_Parameters")]
		[ResCategory("DataCategory_Data")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DbParameterCollection Parameters
		{
			get
			{
				return this.DbParameterCollection;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.IDataParameterCollection" />.</summary>
		/// <returns>The parameters of the SQL statement or stored procedure.</returns>
		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06002DEC RID: 11756 RVA: 0x00125590 File Offset: 0x00124990
		IDataParameterCollection IDbCommand.Parameters
		{
			get
			{
				return this.DbParameterCollection;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.Common.DbTransaction" /> within which this <see cref="T:System.Data.Common.DbCommand" /> object executes.</summary>
		/// <returns>The transaction within which a Command object of a .NET Framework data provider executes. The default value is a null reference (Nothing in Visual Basic).</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x001255A4 File Offset: 0x001249A4
		// (set) Token: 0x06002DEE RID: 11758 RVA: 0x001255B8 File Offset: 0x001249B8
		[ResDescription("DbCommand_Transaction")]
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DbTransaction Transaction
		{
			get
			{
				return this.DbTransaction;
			}
			set
			{
				this.DbTransaction = value;
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Data.Common.DbCommand.DbTransaction" /> within which this <see cref="T:System.Data.Common.DbCommand" /> object executes.</summary>
		/// <returns>The transaction within which a Command object of a .NET Framework data provider executes. The default value is a null reference (Nothing in Visual Basic).</returns>
		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x001255CC File Offset: 0x001249CC
		// (set) Token: 0x06002DF0 RID: 11760 RVA: 0x001255E0 File Offset: 0x001249E0
		IDbTransaction IDbCommand.Transaction
		{
			get
			{
				return this.DbTransaction;
			}
			set
			{
				this.DbTransaction = (DbTransaction)value;
			}
		}

		/// <summary>Gets or sets how command results are applied to the <see cref="T:System.Data.DataRow" /> when used by the Update method of a <see cref="T:System.Data.Common.DbDataAdapter" />.</summary>
		/// <returns>One of the <see cref="T:System.Data.UpdateRowSource" /> values. The default is Both unless the command is automatically generated. Then the default is None.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06002DF1 RID: 11761
		// (set) Token: 0x06002DF2 RID: 11762
		[ResCategory("DataCategory_Update")]
		[ResDescription("DbCommand_UpdatedRowSource")]
		[DefaultValue(UpdateRowSource.Both)]
		public abstract UpdateRowSource UpdatedRowSource { get; set; }

		// Token: 0x06002DF3 RID: 11763 RVA: 0x001255FC File Offset: 0x001249FC
		internal void CancelIgnoreFailure()
		{
			try
			{
				this.Cancel();
			}
			catch (Exception)
			{
			}
		}

		/// <summary>Attempts to cancels the execution of a <see cref="T:System.Data.Common.DbCommand" />.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002DF4 RID: 11764
		public abstract void Cancel();

		/// <summary>Creates a new instance of a <see cref="T:System.Data.Common.DbParameter" /> object.</summary>
		/// <returns>A <see cref="T:System.Data.Common.DbParameter" /> object.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002DF5 RID: 11765 RVA: 0x00125630 File Offset: 0x00124A30
		public DbParameter CreateParameter()
		{
			return this.CreateDbParameter();
		}

		/// <summary>Creates a new instance of an <see cref="T:System.Data.IDbDataParameter" /> object.</summary>
		/// <returns>An IDbDataParameter object.</returns>
		// Token: 0x06002DF6 RID: 11766 RVA: 0x00125644 File Offset: 0x00124A44
		IDbDataParameter IDbCommand.CreateParameter()
		{
			return this.CreateDbParameter();
		}

		/// <summary>Creates a new instance of a <see cref="T:System.Data.Common.DbParameter" /> object.</summary>
		/// <returns>A <see cref="T:System.Data.Common.DbParameter" /> object.</returns>
		// Token: 0x06002DF7 RID: 11767
		protected abstract DbParameter CreateDbParameter();

		/// <summary>Executes the command text against the connection.</summary>
		/// <returns>A <see cref="T:System.Data.Common.DbDataReader" />.</returns>
		/// <param name="behavior">An instance of <see cref="T:System.Data.CommandBehavior" />.</param>
		// Token: 0x06002DF8 RID: 11768
		protected abstract DbDataReader ExecuteDbDataReader(CommandBehavior behavior);

		/// <summary>Executes a SQL statement against a connection object.</summary>
		/// <returns>The number of rows affected.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002DF9 RID: 11769
		public abstract int ExecuteNonQuery();

		/// <summary>Executes the <see cref="P:System.Data.Common.DbCommand.CommandText" /> against the <see cref="P:System.Data.Common.DbCommand.Connection" />, and returns an <see cref="T:System.Data.Common.DbDataReader" />.</summary>
		/// <returns>A <see cref="T:System.Data.Common.DbDataReader" /> object.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002DFA RID: 11770 RVA: 0x00125658 File Offset: 0x00124A58
		public DbDataReader ExecuteReader()
		{
			return this.ExecuteDbDataReader(CommandBehavior.Default);
		}

		/// <summary>Executes the <see cref="P:System.Data.IDbCommand.CommandText" /> against the <see cref="P:System.Data.IDbCommand.Connection" /> and builds an <see cref="T:System.Data.IDataReader" />.</summary>
		/// <returns>An <see cref="T:System.Data.IDataReader" /> object.</returns>
		// Token: 0x06002DFB RID: 11771 RVA: 0x0012566C File Offset: 0x00124A6C
		IDataReader IDbCommand.ExecuteReader()
		{
			return this.ExecuteDbDataReader(CommandBehavior.Default);
		}

		/// <summary>Executes the <see cref="P:System.Data.Common.DbCommand.CommandText" /> against the <see cref="P:System.Data.Common.DbCommand.Connection" />, and returns an <see cref="T:System.Data.Common.DbDataReader" /> using one of the <see cref="T:System.Data.CommandBehavior" /> values. </summary>
		/// <returns>An <see cref="T:System.Data.Common.DbDataReader" /> object.</returns>
		/// <param name="behavior">One of the <see cref="T:System.Data.CommandBehavior" /> values.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002DFC RID: 11772 RVA: 0x00125680 File Offset: 0x00124A80
		public DbDataReader ExecuteReader(CommandBehavior behavior)
		{
			return this.ExecuteDbDataReader(behavior);
		}

		/// <summary>Executes the <see cref="P:System.Data.IDbCommand.CommandText" /> against the <see cref="P:System.Data.IDbCommand.Connection" />, and builds an <see cref="T:System.Data.IDataReader" /> using one of the <see cref="T:System.Data.CommandBehavior" /> values.</summary>
		/// <returns>An <see cref="T:System.Data.IDataReader" /> object.</returns>
		/// <param name="behavior">One of the <see cref="T:System.Data.CommandBehavior" /> values.</param>
		// Token: 0x06002DFD RID: 11773 RVA: 0x00125694 File Offset: 0x00124A94
		IDataReader IDbCommand.ExecuteReader(CommandBehavior behavior)
		{
			return this.ExecuteDbDataReader(behavior);
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x001256A8 File Offset: 0x00124AA8
		public Task<int> ExecuteNonQueryAsync()
		{
			return this.ExecuteNonQueryAsync(CancellationToken.None);
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x001256C0 File Offset: 0x00124AC0
		public virtual Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<int>();
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationTokenRegistration = cancellationToken.Register(new Action(this.CancelIgnoreFailure));
			}
			Task<int> result;
			try
			{
				result = Task.FromResult<int>(this.ExecuteNonQuery());
			}
			catch (Exception ex)
			{
				cancellationTokenRegistration.Dispose();
				result = ADP.CreatedTaskWithException<int>(ex);
			}
			return result;
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x00125740 File Offset: 0x00124B40
		public Task<DbDataReader> ExecuteReaderAsync()
		{
			return this.ExecuteReaderAsync(CommandBehavior.Default, CancellationToken.None);
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x0012575C File Offset: 0x00124B5C
		public Task<DbDataReader> ExecuteReaderAsync(CancellationToken cancellationToken)
		{
			return this.ExecuteReaderAsync(CommandBehavior.Default, cancellationToken);
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x00125774 File Offset: 0x00124B74
		public Task<DbDataReader> ExecuteReaderAsync(CommandBehavior behavior)
		{
			return this.ExecuteReaderAsync(behavior, CancellationToken.None);
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x00125790 File Offset: 0x00124B90
		public Task<DbDataReader> ExecuteReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
		{
			return this.ExecuteDbDataReaderAsync(behavior, cancellationToken);
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x001257A8 File Offset: 0x00124BA8
		protected virtual Task<DbDataReader> ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<DbDataReader>();
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationTokenRegistration = cancellationToken.Register(new Action(this.CancelIgnoreFailure));
			}
			Task<DbDataReader> result;
			try
			{
				result = Task.FromResult<DbDataReader>(this.ExecuteReader(behavior));
			}
			catch (Exception ex)
			{
				cancellationTokenRegistration.Dispose();
				result = ADP.CreatedTaskWithException<DbDataReader>(ex);
			}
			return result;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x00125828 File Offset: 0x00124C28
		public Task<object> ExecuteScalarAsync()
		{
			return this.ExecuteScalarAsync(CancellationToken.None);
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x00125840 File Offset: 0x00124C40
		public virtual Task<object> ExecuteScalarAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<object>();
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationTokenRegistration = cancellationToken.Register(new Action(this.CancelIgnoreFailure));
			}
			Task<object> result;
			try
			{
				result = Task.FromResult<object>(this.ExecuteScalar());
			}
			catch (Exception ex)
			{
				cancellationTokenRegistration.Dispose();
				result = ADP.CreatedTaskWithException<object>(ex);
			}
			return result;
		}

		/// <summary>Executes the query and returns the first column of the first row in the result set returned by the query. All other columns and rows are ignored.</summary>
		/// <returns>The first column of the first row in the result set.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002E07 RID: 11783
		public abstract object ExecuteScalar();

		/// <summary>Creates a prepared (or compiled) version of the command on the data source.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002E08 RID: 11784
		public abstract void Prepare();
	}
}
