using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace xvlibs.Properties
{
	// Token: 0x0200005E RID: 94
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "10.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000F890 File Offset: 0x0000DA90
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x040002A1 RID: 673
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
