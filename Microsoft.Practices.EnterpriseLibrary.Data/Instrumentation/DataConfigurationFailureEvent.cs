using System;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200001B RID: 27
	public class DataConfigurationFailureEvent : DataEvent
	{
		// Token: 0x06000083 RID: 131 RVA: 0x0000365E File Offset: 0x0000265E
		public DataConfigurationFailureEvent(string instanceName, string exceptionMessage) : base(instanceName)
		{
			this.exceptionMessage = exceptionMessage;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000366E File Offset: 0x0000266E
		public string ExceptionMessage
		{
			get
			{
				return this.exceptionMessage;
			}
		}

		// Token: 0x04000020 RID: 32
		private string exceptionMessage;
	}
}
