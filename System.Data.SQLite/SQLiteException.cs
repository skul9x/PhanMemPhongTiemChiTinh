using System;
using System.Data.Common;
using System.Runtime.Serialization;

namespace System.Data.SQLite
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public sealed class SQLiteException : DbException
	{
		// Token: 0x060002A8 RID: 680 RVA: 0x000B1EE4 File Offset: 0x000AD2E4
		private SQLiteException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x000B1EEE File Offset: 0x000AD2EE
		public SQLiteException(int errorCode, string extendedInformation) : base(SQLiteException.GetStockErrorMessage(errorCode, extendedInformation))
		{
			this._errorCode = (SQLiteErrorCode)errorCode;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x000B1F04 File Offset: 0x000AD304
		public SQLiteException(string message) : base(message)
		{
		}

		// Token: 0x060002AB RID: 683 RVA: 0x000B1F0D File Offset: 0x000AD30D
		public SQLiteException()
		{
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000B1F15 File Offset: 0x000AD315
		public SQLiteException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060002AD RID: 685 RVA: 0x000B1F1F File Offset: 0x000AD31F
		public new SQLiteErrorCode ErrorCode
		{
			get
			{
				return this._errorCode;
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000B1F27 File Offset: 0x000AD327
		private static string GetStockErrorMessage(int errorCode, string errorMessage)
		{
			if (errorMessage == null)
			{
				errorMessage = "";
			}
			if (errorMessage.Length > 0)
			{
				errorMessage = "\r\n" + errorMessage;
			}
			if (errorCode < 0 || errorCode >= SQLiteException._errorMessages.Length)
			{
				errorCode = 1;
			}
			return SQLiteException._errorMessages[errorCode] + errorMessage;
		}

		// Token: 0x040000AC RID: 172
		private SQLiteErrorCode _errorCode;

		// Token: 0x040000AD RID: 173
		private static string[] _errorMessages = new string[]
		{
			"SQLite OK",
			"SQLite error",
			"An internal logic error in SQLite",
			"Access permission denied",
			"Callback routine requested an abort",
			"The database file is locked",
			"A table in the database is locked",
			"malloc() failed",
			"Attempt to write a read-only database",
			"Operation terminated by sqlite3_interrupt()",
			"Some kind of disk I/O error occurred",
			"The database disk image is malformed",
			"Table or record not found",
			"Insertion failed because the database is full",
			"Unable to open the database file",
			"Database lock protocol error",
			"Database is empty",
			"The database schema changed",
			"Too much data for one row of a table",
			"Abort due to constraint violation",
			"Data type mismatch",
			"Library used incorrectly",
			"Uses OS features not supported on host",
			"Authorization denied",
			"Auxiliary database format error",
			"2nd parameter to sqlite3_bind() out of range",
			"File opened that is not a database file"
		};
	}
}
