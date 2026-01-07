using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace VMS.API.Binding.Properties
{
	// Token: 0x0200001E RID: 30
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	[CompilerGenerated]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00005B7C File Offset: 0x00003D7C
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x040000BD RID: 189
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
