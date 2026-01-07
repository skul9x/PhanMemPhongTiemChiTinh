using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200001E RID: 30
	[Serializable]
	public class ConfigurationChangedEventArgs : EventArgs
	{
		// Token: 0x060000BD RID: 189 RVA: 0x000035D1 File Offset: 0x000025D1
		public ConfigurationChangedEventArgs(string sectionName)
		{
			this.sectionName = sectionName;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000035E0 File Offset: 0x000025E0
		public string SectionName
		{
			get
			{
				return this.sectionName;
			}
		}

		// Token: 0x04000027 RID: 39
		private readonly string sectionName;
	}
}
