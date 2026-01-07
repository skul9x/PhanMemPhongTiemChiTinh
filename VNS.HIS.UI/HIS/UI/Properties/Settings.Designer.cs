using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace VNS.HIS.UI.Properties
{
	// Token: 0x0200012D RID: 301
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x00404D94 File Offset: 0x00402F94
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x04003555 RID: 13653
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
