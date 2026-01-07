using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001BD RID: 445
	// (Invoke) Token: 0x0600180E RID: 6158
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_MailMergeDataSourceValidateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Handled);
}
