using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200019F RID: 415
	// (Invoke) Token: 0x0600178E RID: 6030
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents3_MailMergeAfterMergeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);
}
