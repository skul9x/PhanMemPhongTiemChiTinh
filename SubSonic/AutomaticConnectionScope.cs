using System;
using System.Data.Common;

namespace SubSonic
{
	/// <summary>
	/// Used within SubSonic to automatically manage a SqlConnection. If a shared connection is available
	/// for the specified provider on the current thread, that shared connection will be used.
	/// Otherwise, a new connection will be created.
	/// Note that if a shared connection is used, it will NOT be automatically disposed - that is up to the caller.
	/// Lifetime management of the shared connection is taken care of by using a <see cref="T:SubSonic.SharedDbConnectionScope" />
	/// If a new connection is created, it will be automatically dsiposed when this AutomaticConnectionScope object
	/// is disposed.
	/// </summary>
	// Token: 0x02000052 RID: 82
	public class AutomaticConnectionScope : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.AutomaticConnectionScope" /> class.
		/// </summary>
		/// <param name="provider">The provider.</param>
		// Token: 0x06000408 RID: 1032 RVA: 0x00010F60 File Offset: 0x0000F160
		public AutomaticConnectionScope(DataProvider provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (provider.CurrentSharedConnection != null)
			{
				this._dbConnection = provider.CurrentSharedConnection;
				this._isUsingSharedConnection = true;
				return;
			}
			this._dbConnection = provider.CreateConnection();
		}

		/// <summary>
		/// Gets the connection.
		/// </summary>
		/// <value>The connection.</value>
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00010F9E File Offset: 0x0000F19E
		public DbConnection Connection
		{
			get
			{
				return this._dbConnection;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this instance is using shared connection.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance is using shared connection; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00010FA6 File Offset: 0x0000F1A6
		public bool IsUsingSharedConnection
		{
			get
			{
				return this._isUsingSharedConnection;
			}
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x0600040B RID: 1035 RVA: 0x00010FAE File Offset: 0x0000F1AE
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x0600040C RID: 1036 RVA: 0x00010FBD File Offset: 0x0000F1BD
		public void Dispose(bool disposing)
		{
			if (!this._disposed && disposing)
			{
				if (!this._isUsingSharedConnection)
				{
					this._dbConnection.Dispose();
				}
				this._disposed = true;
			}
		}

		/// <summary>
		/// Gets the connection.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x0600040D RID: 1037 RVA: 0x00010FE4 File Offset: 0x0000F1E4
		public T GetConnection<T>() where T : DbConnection
		{
			return (T)((object)this.Connection);
		}

		// Token: 0x04000248 RID: 584
		private readonly DbConnection _dbConnection;

		// Token: 0x04000249 RID: 585
		private readonly bool _isUsingSharedConnection;

		// Token: 0x0400024A RID: 586
		private bool _disposed;
	}
}
