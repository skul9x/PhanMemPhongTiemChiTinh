using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200005C RID: 92
	internal class JNSDG : JNSAH
	{
		// Token: 0x06000F82 RID: 3970 RVA: 0x00058EA8 File Offset: 0x000570A8
		internal JNSDG(UIPanelManager manager) : base(manager, false)
		{
			this.a = new JNSDH(PanelVisualStyle.Standard, true, this.a, manager.Office2007ColorScheme, manager.Office2007CustomColor);
		}
	}
}
