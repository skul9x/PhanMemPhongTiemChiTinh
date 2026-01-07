using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001BA RID: 442
	// (Invoke) Token: 0x06001808 RID: 6152
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_MailMergeBeforeMergeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int StartRecord, [In] int EndRecord, [In] [Out] ref bool Cancel);
}
