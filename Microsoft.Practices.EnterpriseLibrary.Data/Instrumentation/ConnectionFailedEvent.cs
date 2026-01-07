using System;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200001A RID: 26
	public class ConnectionFailedEvent : DataEvent
	{
		// Token: 0x06000080 RID: 128 RVA: 0x00003637 File Offset: 0x00002637
		public ConnectionFailedEvent(string instanceName, string connectionString, string exceptionMessage) : base(instanceName)
		{
			this.connectionString = connectionString;
			this.exceptionMessage = exceptionMessage;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000364E File Offset: 0x0000264E
		public string ConnectionString
		{
			get
			{
				return this.connectionString;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00003656 File Offset: 0x00002656
		public string ExceptionMessage
		{
			get
			{
				return this.exceptionMessage;
			}
		}

		// Token: 0x0400001E RID: 30
		private string connectionString;

		// Token: 0x0400001F RID: 31
		private string exceptionMessage;
	}
}
