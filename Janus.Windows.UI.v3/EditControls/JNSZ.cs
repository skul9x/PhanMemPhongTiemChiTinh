using System;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000BE RID: 190
	internal interface JNSZ
	{
		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06001701 RID: 5889
		IntPtr DropWindowHandle { get; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001702 RID: 5890
		bool UseCompatibleTextRendering { get; }

		// Token: 0x06001703 RID: 5891
		void OnDropListHide(bool cancel);

		// Token: 0x06001704 RID: 5892
		void OnComputeRows();
	}
}
