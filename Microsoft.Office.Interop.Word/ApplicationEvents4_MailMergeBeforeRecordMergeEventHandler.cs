using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001BB RID: 443
	// (Invoke) Token: 0x0600180A RID: 6154
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);
}
