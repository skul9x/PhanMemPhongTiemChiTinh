using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200018D RID: 397
	// (Invoke) Token: 0x06001300 RID: 4864
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents2_WindowBeforeRightClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
}
