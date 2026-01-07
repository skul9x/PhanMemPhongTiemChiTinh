using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UpdateVer.Properties
{
	// Token: 0x0200000F RID: 15
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	[CompilerGenerated]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003F9C File Offset: 0x0000219C
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003FB4 File Offset: 0x000021B4
		[DefaultSettingValue("http://localhost:8068/AdminWS.asmx")]
		[ApplicationScopedSetting]
		[DebuggerNonUserCode]
		[SpecialSetting(SpecialSetting.WebServiceUrl)]
		public string UpdateVer_WS_LoginWS
		{
			get
			{
				return (string)this["UpdateVer_WS_LoginWS"];
			}
		}

		// Token: 0x04000025 RID: 37
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
