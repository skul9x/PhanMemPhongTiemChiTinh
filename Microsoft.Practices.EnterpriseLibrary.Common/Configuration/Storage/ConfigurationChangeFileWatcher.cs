using System;
using System.IO;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Storage
{
	// Token: 0x0200009D RID: 157
	[EventLogDefinition("Application", "Enterprise Library Configuration")]
	[HasInstallableResources]
	public class ConfigurationChangeFileWatcher : ConfigurationChangeWatcher, IConfigurationChangeWatcher, IDisposable
	{
		// Token: 0x060003A0 RID: 928 RVA: 0x0000A2FA File Offset: 0x000092FA
		public ConfigurationChangeFileWatcher(string configFilePath, string configurationSectionName)
		{
			if (string.IsNullOrEmpty(configFilePath))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "configFilePath");
			}
			if (configurationSectionName == null)
			{
				throw new ArgumentNullException("configurationSectionName");
			}
			this.configurationSectionName = configurationSectionName;
			this.configFilePath = configFilePath;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000A338 File Offset: 0x00009338
		~ConfigurationChangeFileWatcher()
		{
			this.Disposing(false);
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000A368 File Offset: 0x00009368
		public override string SectionName
		{
			get
			{
				return this.configurationSectionName;
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0000A370 File Offset: 0x00009370
		protected override DateTime GetCurrentLastWriteTime()
		{
			if (File.Exists(this.configFilePath))
			{
				return File.GetLastWriteTime(this.configFilePath);
			}
			return DateTime.MinValue;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000A390 File Offset: 0x00009390
		protected override string BuildThreadName()
		{
			return "_ConfigurationFileWatcherThread : " + this.configFilePath;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000A3A2 File Offset: 0x000093A2
		protected override ConfigurationChangedEventArgs BuildEventData()
		{
			return new ConfigurationFileChangedEventArgs(Path.GetFullPath(this.configFilePath), this.configurationSectionName);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000A3BA File Offset: 0x000093BA
		protected override string GetEventSourceName()
		{
			return "Enterprise Library Configuration";
		}

		// Token: 0x0400010B RID: 267
		private const string eventSourceName = "Enterprise Library Configuration";

		// Token: 0x0400010C RID: 268
		private string configurationSectionName;

		// Token: 0x0400010D RID: 269
		private string configFilePath;
	}
}
