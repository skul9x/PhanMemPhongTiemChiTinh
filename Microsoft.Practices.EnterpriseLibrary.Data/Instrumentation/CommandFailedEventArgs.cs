using System;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200002D RID: 45
	public class CommandFailedEventArgs : EventArgs
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000056BB File Offset: 0x000046BB
		public string CommandText
		{
			get
			{
				return this.commandText;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000056C3 File Offset: 0x000046C3
		public string ConnectionString
		{
			get
			{
				return this.connectionString;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000056CB File Offset: 0x000046CB
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000056D3 File Offset: 0x000046D3
		public CommandFailedEventArgs(string commandText, string connectionString, Exception exception)
		{
			this.commandText = commandText;
			this.connectionString = connectionString;
			this.exception = exception;
		}

		// Token: 0x0400003E RID: 62
		private string commandText;

		// Token: 0x0400003F RID: 63
		private string connectionString;

		// Token: 0x04000040 RID: 64
		private Exception exception;
	}
}
