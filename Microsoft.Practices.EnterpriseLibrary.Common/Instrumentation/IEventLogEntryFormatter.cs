using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000BC RID: 188
	public interface IEventLogEntryFormatter
	{
		// Token: 0x06000421 RID: 1057
		string GetEntryText(string message, params string[] extraInformation);

		// Token: 0x06000422 RID: 1058
		string GetEntryText(string message, Exception exception, params string[] extraInformation);
	}
}
