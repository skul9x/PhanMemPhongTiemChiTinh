using System;

namespace System.Data.OleDb
{
	/// <summary>Provides data for the <see cref="E:System.Data.OleDb.OleDbConnection.InfoMessage" /> event. This class cannot be inherited.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000253 RID: 595
	public sealed class OleDbInfoMessageEventArgs : EventArgs
	{
		// Token: 0x060025B1 RID: 9649 RVA: 0x00100A5C File Offset: 0x000FFE5C
		internal OleDbInfoMessageEventArgs(OleDbException exception)
		{
			this.exception = exception;
		}

		/// <summary>Gets the HRESULT following the ANSI SQL standard for the database.</summary>
		/// <returns>The HRESULT, which identifies the source of the error, if the error can be issued from more than one place.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060025B2 RID: 9650 RVA: 0x00100A78 File Offset: 0x000FFE78
		public int ErrorCode
		{
			get
			{
				return this.exception.ErrorCode;
			}
		}

		/// <summary>Gets the collection of warnings sent from the data source.</summary>
		/// <returns>The collection of warnings sent from the data source.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060025B3 RID: 9651 RVA: 0x00100A90 File Offset: 0x000FFE90
		public OleDbErrorCollection Errors
		{
			get
			{
				return this.exception.Errors;
			}
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x00100AA8 File Offset: 0x000FFEA8
		internal bool ShouldSerializeErrors()
		{
			return this.exception.ShouldSerializeErrors();
		}

		/// <summary>Gets the full text of the error sent from the data source.</summary>
		/// <returns>The full text of the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x00100AC0 File Offset: 0x000FFEC0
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
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060025B6 RID: 9654 RVA: 0x00100AD8 File Offset: 0x000FFED8
		public string Source
		{
			get
			{
				return this.exception.Source;
			}
		}

		/// <summary>Retrieves a string representation of the <see cref="E:System.Data.OleDb.OleDbConnection.InfoMessage" /> event.</summary>
		/// <returns>A string representing the <see cref="E:System.Data.OleDb.OleDbConnection.InfoMessage" /> event.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060025B7 RID: 9655 RVA: 0x00100AF0 File Offset: 0x000FFEF0
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x0400171D RID: 5917
		private readonly OleDbException exception;
	}
}
