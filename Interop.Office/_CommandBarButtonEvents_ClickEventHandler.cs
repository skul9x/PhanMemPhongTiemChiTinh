using System;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200009B RID: 155
	// (Invoke) Token: 0x060005CB RID: 1483
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void _CommandBarButtonEvents_ClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] CommandBarButton Ctrl, [In] [Out] ref bool CancelDefault);
}
