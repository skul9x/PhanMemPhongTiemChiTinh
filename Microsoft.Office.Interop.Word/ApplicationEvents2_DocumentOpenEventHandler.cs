using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000185 RID: 389
	// (Invoke) Token: 0x0600172C RID: 5932
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_DocumentOpenEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);
}
