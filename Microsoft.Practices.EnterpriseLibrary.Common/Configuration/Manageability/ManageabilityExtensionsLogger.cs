using System;
using System.Diagnostics;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200005D RID: 93
	[EventLogDefinition("Application", "Enterprise Library Manageability Extensions")]
	[HasInstallableResources]
	public static class ManageabilityExtensionsLogger
	{
		// Token: 0x0600022A RID: 554 RVA: 0x00006E47 File Offset: 0x00005E47
		public static void LogExceptionWhileOverriding(Exception exception)
		{
			ManageabilityExtensionsLogger.LogException(exception, Resources.ExceptionErrorWhileOverriding);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00006E54 File Offset: 0x00005E54
		public static void LogException(Exception exception, string title)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(title);
			stringBuilder.Append(exception.Message);
			try
			{
				EventLog.WriteEntry("Enterprise Library Manageability Extensions", stringBuilder.ToString(), EventLogEntryType.Error);
			}
			catch
			{
			}
		}

		// Token: 0x040000AD RID: 173
		internal const string EventLogSourceName = "Enterprise Library Manageability Extensions";
	}
}
