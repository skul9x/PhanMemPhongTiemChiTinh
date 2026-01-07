using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace VNSCore.Properties
{
	// Token: 0x02000021 RID: 33
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	[CompilerGenerated]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00010308 File Offset: 0x0000E508
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00010320 File Offset: 0x0000E520
		[DebuggerNonUserCode]
		[ApplicationScopedSetting]
		[SpecialSetting(SpecialSetting.WebServiceUrl)]
		[DefaultSettingValue("http://localhost:1695/AdminWS.asmx")]
		public string Core_AWS_AdminWS
		{
			get
			{
				return (string)this["Core_AWS_AdminWS"];
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00010344 File Offset: 0x0000E544
		[DebuggerNonUserCode]
		[ApplicationScopedSetting]
		[DefaultSettingValue("http://localhost:8068/AdminWS.asmx")]
		[SpecialSetting(SpecialSetting.WebServiceUrl)]
		public string Core_AWS_LoginWS
		{
			get
			{
				return (string)this["Core_AWS_LoginWS"];
			}
		}

		// Token: 0x040000B8 RID: 184
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
