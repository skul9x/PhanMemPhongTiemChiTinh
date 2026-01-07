using System;
using System.Collections.Generic;
using System.Data.Common;

namespace SubSonic
{
	/// <summary>
	/// Indicates that a per-thread shared DbConnection object should be used the default DataProvider
	/// (or alternativley a specific DataProvider if one is given) when communicating with the database.
	/// This class is designed to be used within a using () {} block and in conjunction with a TransactionScope object.
	/// It's purpose is to force a common DbConnection object to be used which has the effect of avoiding promotion
	/// of a System.Transaction ambient Transaction to the DTC where possible.
	/// When this class is created, it indicates to the underlying DataProvider that is should use a shared DbConnection
	/// for subsequent operations. When the class is disposed (ie the using() {} block ends) it will indicate to the
	/// underlying provider that it should no longer it's current shared connection and should Dispose() it.
	/// </summary>
	// Token: 0x02000051 RID: 81
	public class SharedDbConnectionScope : IDisposable
	{
		/// <summary>
		/// Indicates to the default DataProvider that it should use a per-thread shared connection.
		/// </summary>
		// Token: 0x06000401 RID: 1025 RVA: 0x00010E2F File Offset: 0x0000F02F
		public SharedDbConnectionScope() : this(DataService.Provider)
		{
		}

		/// <summary>
		/// Indicates to the default DataProvider that it should use a per-thread shared connection using the given connection string.
		/// </summary>
		/// <param name="connectionString">The connection string.</param>
		// Token: 0x06000402 RID: 1026 RVA: 0x00010E3C File Offset: 0x0000F03C
		public SharedDbConnectionScope(string connectionString) : this(DataService.Provider, connectionString)
		{
		}

		/// <summary>
		/// Indicates to the specified DataProvider that it should use a per-thread shared connection.
		/// </summary>
		/// <param name="dataProvider">The data provider.</param>
		// Token: 0x06000403 RID: 1027 RVA: 0x00010E4C File Offset: 0x0000F04C
		public SharedDbConnectionScope(DataProvider dataProvider)
		{
			if (dataProvider == null)
			{
				throw new ArgumentNullException("dataProvider");
			}
			this._dataProvider = dataProvider;
			this._dataProvider.InitializeSharedConnection();
			if (SharedDbConnectionScope.__instances == null)
			{
				SharedDbConnectionScope.__instances = new Stack<SharedDbConnectionScope>();
			}
			SharedDbConnectionScope.__instances.Push(this);
		}

		/// <summary>
		/// Indicates to the specified DataProvider that it should use a per-thread shared connection using the given connection string.
		/// </summary>
		/// <param name="dataProvider">The data provider.</param>
		/// <param name="connectionString">The connection string.</param>
		// Token: 0x06000404 RID: 1028 RVA: 0x00010E9C File Offset: 0x0000F09C
		public SharedDbConnectionScope(DataProvider dataProvider, string connectionString)
		{
			if (dataProvider == null)
			{
				throw new ArgumentNullException("dataProvider");
			}
			if (connectionString == null)
			{
				throw new ArgumentNullException("connectionString");
			}
			if (string.IsNullOrEmpty(connectionString))
			{
				throw new ArgumentException("connectionString can not be empty");
			}
			this._dataProvider = dataProvider;
			this._dataProvider.InitializeSharedConnection(connectionString);
			if (SharedDbConnectionScope.__instances == null)
			{
				SharedDbConnectionScope.__instances = new Stack<SharedDbConnectionScope>();
			}
			SharedDbConnectionScope.__instances.Push(this);
		}

		/// <summary>
		/// Provides access to underlying connection that is shared per thread
		/// </summary>
		/// <value>The current connection.</value>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00010F0E File Offset: 0x0000F10E
		public DbConnection CurrentConnection
		{
			get
			{
				return this._dataProvider.CurrentSharedConnection;
			}
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x06000406 RID: 1030 RVA: 0x00010F1B File Offset: 0x0000F11B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x06000407 RID: 1031 RVA: 0x00010F2A File Offset: 0x0000F12A
		public void Dispose(bool disposing)
		{
			if (!this._disposed && disposing)
			{
				SharedDbConnectionScope.__instances.Pop();
				if (SharedDbConnectionScope.__instances.Count == 0)
				{
					this._dataProvider.ResetSharedConnection();
				}
				this._disposed = true;
			}
		}

		/// <summary>
		/// Used to support nesting. By keeping a stack of all instances of the class that are created on this thread
		/// thread we know when it is safe to Reset the underlying shared connection.
		/// </summary>
		// Token: 0x04000245 RID: 581
		[ThreadStatic]
		private static Stack<SharedDbConnectionScope> __instances;

		// Token: 0x04000246 RID: 582
		private readonly DataProvider _dataProvider;

		// Token: 0x04000247 RID: 583
		private bool _disposed;
	}
}
