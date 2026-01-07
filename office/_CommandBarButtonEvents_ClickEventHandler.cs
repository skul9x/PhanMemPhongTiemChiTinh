using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200009B RID: 155
	// (Invoke) Token: 0x06000603 RID: 1539
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void _CommandBarButtonEvents_ClickEventHandler([MarshalAs(UnmanagedType.Interface)] [In] CommandBarButton Ctrl, [In] [Out] ref bool CancelDefault);
}
