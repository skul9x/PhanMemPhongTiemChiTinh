using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001A1 RID: 417
	// (Invoke) Token: 0x06001792 RID: 6034
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents3_MailMergeBeforeMergeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] ref bool Cancel);
}
