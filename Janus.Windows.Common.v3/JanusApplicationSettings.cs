using System;
using System.ComponentModel;
using System.Configuration;

namespace Janus.Windows.Common
{
	// Token: 0x02000030 RID: 48
	public partial class JanusApplicationSettings : ApplicationSettingsBase
	{
		// Token: 0x06000263 RID: 611 RVA: 0x0001AB06 File Offset: 0x00019B06
		public JanusApplicationSettings(IComponent component, string settingsKey) : base(component, settingsKey)
		{
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0001AB10 File Offset: 0x00019B10
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0001AB27 File Offset: 0x00019B27
		[UserScopedSetting]
		public byte[] LayoutSettings
		{
			get
			{
				return (byte[])this[a.a("ᒵᓊᓢᓘᓞᓝᒼᓎᓝᓝᓒᓗᓐᓜ")];
			}
			set
			{
				this[a.a("ᒵᓊᓢᓘᓞᓝᒼᓎᓝᓝᓒᓗᓐᓜ")] = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0001AB3A File Offset: 0x00019B3A
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0001AB5B File Offset: 0x00019B5B
		public byte[] DefaultLayoutSettings
		{
			get
			{
				return (byte[])this.Properties[a.a("ᒵᓊᓢᓘᓞᓝᒼᓎᓝᓝᓒᓗᓐᓜ")].DefaultValue;
			}
			set
			{
				this.Properties[a.a("ᒵᓊᓢᓘᓞᓝᒼᓎᓝᓝᓒᓗᓐᓜ")].DefaultValue = value;
			}
		}
	}
}
