using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000047 RID: 71
	public class ConfigurationSettingChangedEventArgs : EventArgs
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00006344 File Offset: 0x00005344
		internal ConfigurationSettingChangedEventArgs(string sectionName)
		{
			this.SectionName = sectionName;
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00006353 File Offset: 0x00005353
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000635B File Offset: 0x0000535B
		public string SectionName { get; private set; }
	}
}
