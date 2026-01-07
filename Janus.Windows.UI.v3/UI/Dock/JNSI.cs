using System;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200000E RID: 14
	internal interface JNSI
	{
		// Token: 0x060003BF RID: 959
		bool OnPanelAdd(UIPanelBase panel, int index);

		// Token: 0x060003C0 RID: 960
		void OnPanelAdded(UIPanelBase panel);

		// Token: 0x060003C1 RID: 961
		bool OnPanelRemove(UIPanelBase panel);

		// Token: 0x060003C2 RID: 962
		void OnPanelRemoved(UIPanelBase panel);

		// Token: 0x060003C3 RID: 963
		bool OnPanelMove(UIPanelBase panel, int index);

		// Token: 0x060003C4 RID: 964
		void OnPanelMoved(UIPanelBase panel);

		// Token: 0x060003C5 RID: 965
		void InvalidateLayout();

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003C6 RID: 966
		UIPanelManager PanelManager { get; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003C7 RID: 967
		UIPanelCollection Panels { get; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003C8 RID: 968
		Guid Id { get; }

		// Token: 0x060003C9 RID: 969
		JNSDL GetPanelInfo(PanelDockState dockState);
	}
}
