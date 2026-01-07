using System;
using System.Data.Common;

namespace System.Data.Odbc
{
	// Token: 0x0200028E RID: 654
	internal sealed class CMDWrapper
	{
		// Token: 0x06002767 RID: 10087 RVA: 0x0010A354 File Offset: 0x00109754
		internal CMDWrapper(OdbcConnection connection)
		{
			this._connection = connection;
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06002768 RID: 10088 RVA: 0x0010A370 File Offset: 0x00109770
		// (set) Token: 0x06002769 RID: 10089 RVA: 0x0010A384 File Offset: 0x00109784
		internal bool Canceling
		{
			get
			{
				return this._canceling;
			}
			set
			{
				this._canceling = value;
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x0600276A RID: 10090 RVA: 0x0010A398 File Offset: 0x00109798
		internal OdbcConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (set) Token: 0x0600276B RID: 10091 RVA: 0x0010A3AC File Offset: 0x001097AC
		internal bool HasBoundColumns
		{
			set
			{
				this._hasBoundColumns = value;
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x0600276C RID: 10092 RVA: 0x0010A3C0 File Offset: 0x001097C0
		internal OdbcStatementHandle StatementHandle
		{
			get
			{
				return this._stmt;
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x0010A3D4 File Offset: 0x001097D4
		internal OdbcStatementHandle KeyInfoStatement
		{
			get
			{
				return this._keyinfostmt;
			}
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x0010A3E8 File Offset: 0x001097E8
		internal void CreateKeyInfoStatementHandle()
		{
			this.DisposeKeyInfoStatementHandle();
			this._keyinfostmt = this._connection.CreateStatementHandle();
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x0010A40C File Offset: 0x0010980C
		internal void CreateStatementHandle()
		{
			this.DisposeStatementHandle();
			this._stmt = this._connection.CreateStatementHandle();
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x0010A430 File Offset: 0x00109830
		internal void Dispose()
		{
			if (this._dataReaderBuf != null)
			{
				this._dataReaderBuf.Dispose();
				this._dataReaderBuf = null;
			}
			this.DisposeStatementHandle();
			CNativeBuffer nativeParameterBuffer = this._nativeParameterBuffer;
			this._nativeParameterBuffer = null;
			if (nativeParameterBuffer != null)
			{
				nativeParameterBuffer.Dispose();
			}
			this._ssKeyInfoModeOn = false;
			this._ssKeyInfoModeOff = false;
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x0010A484 File Offset: 0x00109884
		private void DisposeDescriptorHandle()
		{
			OdbcDescriptorHandle hdesc = this._hdesc;
			if (hdesc != null)
			{
				this._hdesc = null;
				hdesc.Dispose();
			}
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x0010A4A8 File Offset: 0x001098A8
		internal void DisposeStatementHandle()
		{
			this.DisposeKeyInfoStatementHandle();
			this.DisposeDescriptorHandle();
			OdbcStatementHandle stmt = this._stmt;
			if (stmt != null)
			{
				this._stmt = null;
				stmt.Dispose();
			}
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x0010A4D8 File Offset: 0x001098D8
		internal void DisposeKeyInfoStatementHandle()
		{
			OdbcStatementHandle keyinfostmt = this._keyinfostmt;
			if (keyinfostmt != null)
			{
				this._keyinfostmt = null;
				keyinfostmt.Dispose();
			}
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x0010A4FC File Offset: 0x001098FC
		internal void FreeStatementHandle(ODBC32.STMT stmt)
		{
			this.DisposeDescriptorHandle();
			OdbcStatementHandle stmt2 = this._stmt;
			if (stmt2 != null)
			{
				try
				{
					ODBC32.RetCode retcode = stmt2.FreeStatement(stmt);
					this.StatementErrorHandler(retcode);
				}
				catch (Exception e)
				{
					if (ADP.IsCatchableExceptionType(e))
					{
						this._stmt = null;
						stmt2.Dispose();
					}
					throw;
				}
			}
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x0010A560 File Offset: 0x00109960
		internal void FreeKeyInfoStatementHandle(ODBC32.STMT stmt)
		{
			OdbcStatementHandle keyinfostmt = this._keyinfostmt;
			if (keyinfostmt != null)
			{
				try
				{
					keyinfostmt.FreeStatement(stmt);
				}
				catch (Exception e)
				{
					if (ADP.IsCatchableExceptionType(e))
					{
						this._keyinfostmt = null;
						keyinfostmt.Dispose();
					}
					throw;
				}
			}
		}

		// Token: 0x06002776 RID: 10102 RVA: 0x0010A5B8 File Offset: 0x001099B8
		internal OdbcDescriptorHandle GetDescriptorHandle(ODBC32.SQL_ATTR attribute)
		{
			OdbcDescriptorHandle result = this._hdesc;
			if (this._hdesc == null)
			{
				result = (this._hdesc = new OdbcDescriptorHandle(this._stmt, attribute));
			}
			return result;
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x0010A5EC File Offset: 0x001099EC
		internal string GetDiagSqlState()
		{
			string result;
			this._stmt.GetDiagnosticField(out result);
			return result;
		}

		// Token: 0x06002778 RID: 10104 RVA: 0x0010A608 File Offset: 0x00109A08
		internal void StatementErrorHandler(ODBC32.RetCode retcode)
		{
			if (retcode <= ODBC32.RetCode.SUCCESS_WITH_INFO)
			{
				this._connection.HandleErrorNoThrow(this._stmt, retcode);
				return;
			}
			throw this._connection.HandleErrorNoThrow(this._stmt, retcode);
		}

		// Token: 0x06002779 RID: 10105 RVA: 0x0010A640 File Offset: 0x00109A40
		internal void UnbindStmtColumns()
		{
			if (this._hasBoundColumns)
			{
				this.FreeStatementHandle(ODBC32.STMT.UNBIND);
				this._hasBoundColumns = false;
			}
		}

		// Token: 0x04001A4A RID: 6730
		private OdbcStatementHandle _stmt;

		// Token: 0x04001A4B RID: 6731
		private OdbcStatementHandle _keyinfostmt;

		// Token: 0x04001A4C RID: 6732
		internal OdbcDescriptorHandle _hdesc;

		// Token: 0x04001A4D RID: 6733
		internal CNativeBuffer _nativeParameterBuffer;

		// Token: 0x04001A4E RID: 6734
		internal CNativeBuffer _dataReaderBuf;

		// Token: 0x04001A4F RID: 6735
		private readonly OdbcConnection _connection;

		// Token: 0x04001A50 RID: 6736
		private bool _canceling;

		// Token: 0x04001A51 RID: 6737
		internal bool _hasBoundColumns;

		// Token: 0x04001A52 RID: 6738
		internal bool _ssKeyInfoModeOn;

		// Token: 0x04001A53 RID: 6739
		internal bool _ssKeyInfoModeOff;
	}
}
