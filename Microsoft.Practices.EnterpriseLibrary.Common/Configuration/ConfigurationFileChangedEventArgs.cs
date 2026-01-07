using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class ConfigurationFileChangedEventArgs : ConfigurationChangedEventArgs
	{
		// Token: 0x060000CB RID: 203 RVA: 0x0000363F File Offset: 0x0000263F
		public ConfigurationFileChangedEventArgs(string configurationFile, string sectionName) : base(sectionName)
		{
			this.configurationFile = configurationFile;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000364F File Offset: 0x0000264F
		public string ConfigurationFile
		{
			get
			{
				return this.configurationFile;
			}
		}

		// Token: 0x0400002C RID: 44
		private readonly string configurationFile;
	}
}
