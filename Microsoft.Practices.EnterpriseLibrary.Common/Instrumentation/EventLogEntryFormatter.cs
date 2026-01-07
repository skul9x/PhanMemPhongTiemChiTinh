using System;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000BD RID: 189
	public class EventLogEntryFormatter : IEventLogEntryFormatter
	{
		// Token: 0x06000423 RID: 1059 RVA: 0x0000BB55 File Offset: 0x0000AB55
		public EventLogEntryFormatter(string blockName) : this(EventLogEntryFormatter.GetApplicationName(), blockName)
		{
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000BB63 File Offset: 0x0000AB63
		public EventLogEntryFormatter(string applicationName, string blockName)
		{
			this.applicationName = applicationName;
			this.blockName = blockName;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000BB79 File Offset: 0x0000AB79
		public string GetEntryText(string message, params string[] extraInformation)
		{
			return this.BuildEntryText(message, null, extraInformation);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000BB84 File Offset: 0x0000AB84
		public string GetEntryText(string message, Exception exception, params string[] extraInformation)
		{
			return this.BuildEntryText(message, exception, extraInformation);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000BB90 File Offset: 0x0000AB90
		private string BuildEntryText(string message, Exception exception, string[] extraInformation)
		{
			StringBuilder stringBuilder = new StringBuilder(string.Format(Resources.Culture, Resources.EventLogEntryHeaderTemplate, new object[]
			{
				this.applicationName,
				this.blockName
			}));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(message);
			for (int i = 0; i < extraInformation.Length; i++)
			{
				stringBuilder.AppendLine(extraInformation[i]);
			}
			if (exception != null)
			{
				stringBuilder.AppendLine(string.Format(Resources.Culture, Resources.EventLogEntryExceptionTemplate, new object[]
				{
					exception.ToString()
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000BC23 File Offset: 0x0000AC23
		private static string GetApplicationName()
		{
			return AppDomain.CurrentDomain.FriendlyName;
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0000BC2F File Offset: 0x0000AC2F
		private string EntryTemplate
		{
			get
			{
				return "";
			}
		}

		// Token: 0x04000135 RID: 309
		private string applicationName;

		// Token: 0x04000136 RID: 310
		private string blockName;

		// Token: 0x04000137 RID: 311
		private static readonly string[] emptyExtraInformation = new string[0];
	}
}
