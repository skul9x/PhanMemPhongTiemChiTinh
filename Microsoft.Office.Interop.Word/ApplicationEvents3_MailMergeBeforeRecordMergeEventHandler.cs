using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001A2 RID: 418
	// (Invoke) Token: 0x06001794 RID: 6036
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);
}
