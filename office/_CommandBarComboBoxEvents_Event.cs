using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000094 RID: 148
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(_CommandBarComboBoxEvents\u0000), typeof(_CommandBarComboBoxEvents_EventProvider\u0000))]
	public interface _CommandBarComboBoxEvents_Event
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000599 RID: 1433
		// (remove) Token: 0x0600059A RID: 1434
		event _CommandBarComboBoxEvents_ChangeEventHandler Change;
	}
}
