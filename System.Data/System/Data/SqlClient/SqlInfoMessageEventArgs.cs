using System;

namespace System.Data.SqlClient
{
	/// <summary>Provides data for the <see cref="E:System.Data.SqlClient.SqlConnection.InfoMessage" /> event.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001D0 RID: 464
	public sealed class SqlInfoMessageEventArgs : EventArgs
	{
		// Token: 0x06001D36 RID: 7478 RVA: 0x000CED68 File Offset: 0x000CE168
		internal SqlInfoMessageEventArgs(SqlException exception)
		{
			this.exception = exception;
		}

		/// <summary>Gets the collection of warnings sent from the server.</summary>
		/// <returns>The collection of warnings sent from the server.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001D37 RID: 7479 RVA: 0x000CED84 File Offset: 0x000CE184
		public SqlErrorCollection Errors
		{
			get
			{
				return this.exception.Errors;
			}
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x000CED9C File Offset: 0x000CE19C
		private bool ShouldSerializeErrors()
		{
			return this.exception != null && 0 < this.exception.Errors.Count;
		}

		/// <summary>Gets the full text of the error sent from the database.</summary>
		/// <returns>The full text of the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001D39 RID: 7481 RVA: 0x000CEDC8 File Offset: 0x000CE1C8
		public string Message
		{
			get
			{
				return this.exception.Message;
			}
		}

		/// <summary>Gets the name of the object that generated the error.</summary>
		/// <returns>The name of the object that generated the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x000CEDE0 File Offset: 0x000CE1E0
		public string Source
		{
			get
			{
				return this.exception.Source;
			}
		}

		/// <summary>Retrieves a string representation of the <see cref="E:System.Data.SqlClient.SqlConnection.InfoMessage" /> event.</summary>
		/// <returns>A string representing the <see cref="E:System.Data.SqlClient.SqlConnection.InfoMessage" /> event.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06001D3B RID: 7483 RVA: 0x000CEDF8 File Offset: 0x000CE1F8
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x040010BB RID: 4283
		private SqlException exception;
	}
}
