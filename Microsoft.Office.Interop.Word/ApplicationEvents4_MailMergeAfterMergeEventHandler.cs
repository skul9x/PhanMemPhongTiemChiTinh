using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001B8 RID: 440
	// (Invoke) Token: 0x06001804 RID: 6148
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_MailMergeAfterMergeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Document DocResult);
}
