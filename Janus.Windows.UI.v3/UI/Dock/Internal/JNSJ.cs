using System;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000087 RID: 135
	internal interface JNSJ
	{
		// Token: 0x060010DB RID: 4315
		void EraseSizingBar();

		// Token: 0x060010DC RID: 4316
		void CancelSizing();

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060010DD RID: 4317
		bool AllowCancelDrag { get; }
	}
}
