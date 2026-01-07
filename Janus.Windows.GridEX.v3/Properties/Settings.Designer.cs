using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace Janus.Windows.GridEX.Properties
{
	// Token: 0x020000E7 RID: 231
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "9.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x0008C89C File Offset: 0x0008AA9C
		public static Settings Default
		{
			get
			{
				return Settings.a;
			}
		}

		// Token: 0x0400087C RID: 2172
		private static Settings a = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
