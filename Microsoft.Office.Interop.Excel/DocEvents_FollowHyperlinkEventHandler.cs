using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000375 RID: 885
	// (Invoke) Token: 0x060045E5 RID: 17893
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocEvents_FollowHyperlinkEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);
}
