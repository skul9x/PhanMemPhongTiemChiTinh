using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace Janus.Windows.FilterEditor.Properties
{
	// Token: 0x02000010 RID: 16
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "9.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00005DBC File Offset: 0x00003FBC
		public static Settings Default
		{
			get
			{
				return Settings.a;
			}
		}

		// Token: 0x0400006A RID: 106
		private static Settings a = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
