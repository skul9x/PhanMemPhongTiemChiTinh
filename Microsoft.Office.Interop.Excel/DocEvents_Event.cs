using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200036D RID: 877
	[ComVisible(false)]
	[TypeLibType(16)]
	[ComEventInterface(typeof(DocEvents\u0000), typeof(DocEvents_EventProvider\u0000))]
	public interface DocEvents_Event
	{
		// Token: 0x14000066 RID: 102
		// (add) Token: 0x060045C4 RID: 17860
		// (remove) Token: 0x060045C5 RID: 17861
		event DocEvents_SelectionChangeEventHandler SelectionChange;

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x060045C6 RID: 17862
		// (remove) Token: 0x060045C7 RID: 17863
		event DocEvents_BeforeDoubleClickEventHandler BeforeDoubleClick;

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x060045C8 RID: 17864
		// (remove) Token: 0x060045C9 RID: 17865
		event DocEvents_BeforeRightClickEventHandler BeforeRightClick;

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x060045CA RID: 17866
		// (remove) Token: 0x060045CB RID: 17867
		event DocEvents_ActivateEventHandler Activate;

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x060045CC RID: 17868
		// (remove) Token: 0x060045CD RID: 17869
		event DocEvents_DeactivateEventHandler Deactivate;

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x060045CE RID: 17870
		// (remove) Token: 0x060045CF RID: 17871
		event DocEvents_CalculateEventHandler Calculate;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x060045D0 RID: 17872
		// (remove) Token: 0x060045D1 RID: 17873
		event DocEvents_ChangeEventHandler Change;

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x060045D2 RID: 17874
		// (remove) Token: 0x060045D3 RID: 17875
		event DocEvents_FollowHyperlinkEventHandler FollowHyperlink;

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x060045D4 RID: 17876
		// (remove) Token: 0x060045D5 RID: 17877
		event DocEvents_PivotTableUpdateEventHandler PivotTableUpdate;
	}
}
