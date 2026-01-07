using System;
using System.Data.Common;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	/// <summary>Collects information relevant to a warning or error returned by the data source.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200024E RID: 590
	[Serializable]
	public sealed class OleDbError
	{
		// Token: 0x0600258F RID: 9615 RVA: 0x001002F0 File Offset: 0x000FF6F0
		internal OleDbError(UnsafeNativeMethods.IErrorRecords errorRecords, int index)
		{
			int num = CultureInfo.CurrentCulture.LCID;
			Bid.Trace("<oledb.IErrorRecords.GetErrorInfo|API|OS>\n");
			UnsafeNativeMethods.IErrorInfo errorInfo = errorRecords.GetErrorInfo(index, num);
			OleDbHResult oleDbHResult;
			if (errorInfo != null)
			{
				Bid.Trace("<oledb.IErrorInfo.GetDescription|API|OS>\n");
				oleDbHResult = errorInfo.GetDescription(out this.message);
				Bid.Trace("<oledb.IErrorInfo.GetDescription|API|OS|RET> Message='%ls'\n", this.message);
				if (OleDbHResult.DB_E_NOLOCALE == oleDbHResult)
				{
					Bid.Trace("<oledb.ReleaseComObject|API|OS> ErrorInfo\n");
					Marshal.ReleaseComObject(errorInfo);
					Bid.Trace("<oledb.Kernel32.GetUserDefaultLCID|API|OS>\n");
					num = SafeNativeMethods.GetUserDefaultLCID();
					Bid.Trace("<oledb.IErrorRecords.GetErrorInfo|API|OS> LCID=%d\n", num);
					errorInfo = errorRecords.GetErrorInfo(index, num);
					if (errorInfo != null)
					{
						Bid.Trace("<oledb.IErrorInfo.GetDescription|API|OS>\n");
						oleDbHResult = errorInfo.GetDescription(out this.message);
						Bid.Trace("<oledb.IErrorInfo.GetDescription|API|OS|RET> Message='%ls'\n", this.message);
					}
				}
				if (oleDbHResult < OleDbHResult.S_OK && ADP.IsEmpty(this.message))
				{
					this.message = ODB.FailedGetDescription(oleDbHResult);
				}
				if (errorInfo != null)
				{
					Bid.Trace("<oledb.IErrorInfo.GetSource|API|OS>\n");
					oleDbHResult = errorInfo.GetSource(out this.source);
					Bid.Trace("<oledb.IErrorInfo.GetSource|API|OS|RET> Source='%ls'\n", this.source);
					if (OleDbHResult.DB_E_NOLOCALE == oleDbHResult)
					{
						Marshal.ReleaseComObject(errorInfo);
						Bid.Trace("<oledb.Kernel32.GetUserDefaultLCID|API|OS>\n");
						num = SafeNativeMethods.GetUserDefaultLCID();
						Bid.Trace("<oledb.IErrorRecords.GetErrorInfo|API|OS> LCID=%d\n", num);
						errorInfo = errorRecords.GetErrorInfo(index, num);
						if (errorInfo != null)
						{
							Bid.Trace("<oledb.IErrorInfo.GetSource|API|OS>\n");
							oleDbHResult = errorInfo.GetSource(out this.source);
							Bid.Trace("<oledb.IErrorInfo.GetSource|API|OS|RET> Source='%ls'\n", this.source);
						}
					}
					if (oleDbHResult < OleDbHResult.S_OK && ADP.IsEmpty(this.source))
					{
						this.source = ODB.FailedGetSource(oleDbHResult);
					}
					Bid.Trace("<oledb.Marshal.ReleaseComObject|API|OS> ErrorInfo\n");
					Marshal.ReleaseComObject(errorInfo);
				}
			}
			Bid.Trace("<oledb.IErrorRecords.GetCustomErrorObject|API|OS> IID_ISQLErrorInfo\n");
			UnsafeNativeMethods.ISQLErrorInfo isqlerrorInfo;
			oleDbHResult = errorRecords.GetCustomErrorObject(index, ref ODB.IID_ISQLErrorInfo, out isqlerrorInfo);
			if (isqlerrorInfo != null)
			{
				Bid.Trace("<oledb.ISQLErrorInfo.GetSQLInfo|API|OS>\n");
				this.nativeError = isqlerrorInfo.GetSQLInfo(out this.sqlState);
				Bid.Trace("<oledb.ReleaseComObject|API|OS> SQLErrorInfo\n");
				Marshal.ReleaseComObject(isqlerrorInfo);
			}
		}

		/// <summary>Gets a short description of the error.</summary>
		/// <returns>A short description of the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06002590 RID: 9616 RVA: 0x001004D4 File Offset: 0x000FF8D4
		public string Message
		{
			get
			{
				string text = this.message;
				if (text == null)
				{
					return ADP.StrEmpty;
				}
				return text;
			}
		}

		/// <summary>Gets the database-specific error information.</summary>
		/// <returns>The database-specific error information.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06002591 RID: 9617 RVA: 0x001004F4 File Offset: 0x000FF8F4
		public int NativeError
		{
			get
			{
				return this.nativeError;
			}
		}

		/// <summary>Gets the name of the provider that generated the error.</summary>
		/// <returns>The name of the provider that generated the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06002592 RID: 9618 RVA: 0x00100508 File Offset: 0x000FF908
		public string Source
		{
			get
			{
				string text = this.source;
				if (text == null)
				{
					return ADP.StrEmpty;
				}
				return text;
			}
		}

		/// <summary>Gets the five-character error code following the ANSI SQL standard for the database.</summary>
		/// <returns>The five-character error code, which identifies the source of the error, if the error can be issued from more than one place.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06002593 RID: 9619 RVA: 0x00100528 File Offset: 0x000FF928
		public string SQLState
		{
			get
			{
				string text = this.sqlState;
				if (text == null)
				{
					return ADP.StrEmpty;
				}
				return text;
			}
		}

		/// <summary>Gets the complete text of the error message.</summary>
		/// <returns>The complete text of the error.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06002594 RID: 9620 RVA: 0x00100548 File Offset: 0x000FF948
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x040015FD RID: 5629
		private readonly string message;

		// Token: 0x040015FE RID: 5630
		private readonly string source;

		// Token: 0x040015FF RID: 5631
		private readonly string sqlState;

		// Token: 0x04001600 RID: 5632
		private readonly int nativeError;
	}
}
