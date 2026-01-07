using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace CheckHoSoThongTuyen.Properties
{
	// Token: 0x0200002B RID: 43
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00005D08 File Offset: 0x00003F08
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x0400013E RID: 318
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
