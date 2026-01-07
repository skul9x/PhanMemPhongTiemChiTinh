using System;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000094 RID: 148
	[ComEventInterface(typeof(_CommandBarComboBoxEvents\u0000), typeof(_CommandBarComboBoxEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface _CommandBarComboBoxEvents_Event
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000565 RID: 1381
		// (remove) Token: 0x06000566 RID: 1382
		event _CommandBarComboBoxEvents_ChangeEventHandler Change;
	}
}
