using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200018B RID: 395
	// (Invoke) Token: 0x060012FC RID: 4860
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_WindowDeactivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
