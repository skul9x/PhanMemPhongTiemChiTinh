using System;
using System.Configuration;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000400 RID: 1024
	internal partial class ToolStripSettings : ApplicationSettingsBase
	{
		// Token: 0x060046C2 RID: 18114 RVA: 0x00128BCE File Offset: 0x00126DCE
		internal ToolStripSettings(string settingsKey) : base(settingsKey)
		{
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x060046C5 RID: 18117 RVA: 0x00128BFC File Offset: 0x00126DFC
		// (set) Token: 0x060046C6 RID: 18118 RVA: 0x00128C0E File Offset: 0x00126E0E
		[UserScopedSetting]
		public string ItemOrder
		{
			get
			{
				return this["ItemOrder"] as string;
			}
			set
			{
				this["ItemOrder"] = value;
			}
		}

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x060046C7 RID: 18119 RVA: 0x00128C1C File Offset: 0x00126E1C
		// (set) Token: 0x060046C8 RID: 18120 RVA: 0x00128C2E File Offset: 0x00126E2E
		[UserScopedSetting]
		public string Name
		{
			get
			{
				return this["Name"] as string;
			}
			set
			{
				this["Name"] = value;
			}
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x060046CD RID: 18125 RVA: 0x00128C86 File Offset: 0x00126E86
		// (set) Token: 0x060046CE RID: 18126 RVA: 0x00128C98 File Offset: 0x00126E98
		[UserScopedSetting]
		public string ToolStripPanelName
		{
			get
			{
				return this["ToolStripPanelName"] as string;
			}
			set
			{
				this["ToolStripPanelName"] = value;
			}
		}

		// Token: 0x060046D1 RID: 18129 RVA: 0x00128CCB File Offset: 0x00126ECB
		public override void Save()
		{
			this.IsDefault = false;
			base.Save();
		}
	}
}
