using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace Janus.Data.Properties
{
	// Token: 0x02000079 RID: 121
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "9.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x000171B6 File Offset: 0x000161B6
		public static Settings Default
		{
			get
			{
				return Settings.a;
			}
		}

		// Token: 0x04000209 RID: 521
		private static Settings a = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
