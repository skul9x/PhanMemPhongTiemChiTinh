using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class ConfigurationFileChangingEventArgs : ConfigurationChangingEventArgs
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00003657 File Offset: 0x00002657
		public ConfigurationFileChangingEventArgs(string configurationFile, string sectionName, object oldValue, object newValue) : base(sectionName, oldValue, newValue)
		{
			this.configurationFile = configurationFile;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000366A File Offset: 0x0000266A
		public string ConfigurationFile
		{
			get
			{
				return this.configurationFile;
			}
		}

		// Token: 0x0400002D RID: 45
		private readonly string configurationFile;
	}
}
