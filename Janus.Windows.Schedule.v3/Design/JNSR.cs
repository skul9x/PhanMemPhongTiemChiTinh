using System;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000059 RID: 89
	internal interface JNSR
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000991 RID: 2449
		// (set) Token: 0x06000992 RID: 2450
		Schedule Schedule { get; set; }

		// Token: 0x06000993 RID: 2451
		bool CommitChanges();

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06000994 RID: 2452
		// (remove) Token: 0x06000995 RID: 2453
		event EventHandler SelectTab;

		// Token: 0x06000996 RID: 2454
		void Unload();
	}
}
