using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000B5 RID: 181
	[ComVisible(false)]
	[ComEventInterface(typeof(IMsoEnvelopeVBEvents\u0000), typeof(IMsoEnvelopeVBEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	public interface IMsoEnvelopeVBEvents_Event
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000684 RID: 1668
		// (remove) Token: 0x06000685 RID: 1669
		event IMsoEnvelopeVBEvents_EnvelopeShowEventHandler EnvelopeShow;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000686 RID: 1670
		// (remove) Token: 0x06000687 RID: 1671
		event IMsoEnvelopeVBEvents_EnvelopeHideEventHandler EnvelopeHide;
	}
}
