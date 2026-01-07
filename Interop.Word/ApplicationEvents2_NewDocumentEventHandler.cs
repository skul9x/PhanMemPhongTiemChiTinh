using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000189 RID: 393
	// (Invoke) Token: 0x060012F8 RID: 4856
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents2_NewDocumentEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);
}
