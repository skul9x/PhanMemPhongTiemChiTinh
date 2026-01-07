using System;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200002E RID: 46
	public class ConnectionFailedEventArgs : EventArgs
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000056F0 File Offset: 0x000046F0
		public string ConnectionString
		{
			get
			{
				return this.connectionString;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000121 RID: 289 RVA: 0x000056F8 File Offset: 0x000046F8
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005700 File Offset: 0x00004700
		public ConnectionFailedEventArgs(string connectionString, Exception exception)
		{
			this.connectionString = connectionString;
			this.exception = exception;
		}

		// Token: 0x04000041 RID: 65
		private string connectionString;

		// Token: 0x04000042 RID: 66
		private Exception exception;
	}
}
