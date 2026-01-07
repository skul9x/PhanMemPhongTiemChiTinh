using System;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x02000019 RID: 25
	public class CommandFailedEvent : DataEvent
	{
		// Token: 0x0600007C RID: 124 RVA: 0x00003600 File Offset: 0x00002600
		public CommandFailedEvent(string instanceName, string connectionString, string commandText, string exceptionMessage) : base(instanceName)
		{
			this.connectionString = connectionString;
			this.commandText = commandText;
			this.exceptionMessage = exceptionMessage;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000361F File Offset: 0x0000261F
		public string CommandText
		{
			get
			{
				return this.commandText;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003627 File Offset: 0x00002627
		public string ConnectionString
		{
			get
			{
				return this.connectionString;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0000362F File Offset: 0x0000262F
		public string ExceptionMessage
		{
			get
			{
				return this.exceptionMessage;
			}
		}

		// Token: 0x0400001B RID: 27
		private string connectionString;

		// Token: 0x0400001C RID: 28
		private string commandText;

		// Token: 0x0400001D RID: 29
		private string exceptionMessage;
	}
}
