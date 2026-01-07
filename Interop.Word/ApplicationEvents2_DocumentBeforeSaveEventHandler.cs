using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000188 RID: 392
	// (Invoke) Token: 0x060012F6 RID: 4854
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents2_DocumentBeforeSaveEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] ref bool Cancel);
}
