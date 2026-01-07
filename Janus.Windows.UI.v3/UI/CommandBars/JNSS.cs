using System;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000A8 RID: 168
	internal interface JNSS
	{
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06001290 RID: 4752
		bool IsInitializing { get; }

		// Token: 0x06001291 RID: 4753
		void OnBarAdded(UICommandBar toolBar);

		// Token: 0x06001292 RID: 4754
		void OnBarRemoved(UICommandBar toolBar);

		// Token: 0x06001293 RID: 4755
		void Invalidate();

		// Token: 0x06001294 RID: 4756
		UICommandManager GetCommandManagerOwner();
	}
}
