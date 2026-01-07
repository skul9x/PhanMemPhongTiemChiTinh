using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000336 RID: 822
	[ComEventInterface(typeof(RefreshEvents\u0000), typeof(RefreshEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface RefreshEvents_Event
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060041C9 RID: 16841
		// (remove) Token: 0x060041CA RID: 16842
		event RefreshEvents_BeforeRefreshEventHandler BeforeRefresh;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060041CB RID: 16843
		// (remove) Token: 0x060041CC RID: 16844
		event RefreshEvents_AfterRefreshEventHandler AfterRefresh;
	}
}
