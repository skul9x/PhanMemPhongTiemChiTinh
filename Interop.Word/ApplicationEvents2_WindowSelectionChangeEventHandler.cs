using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200018C RID: 396
	// (Invoke) Token: 0x060012FE RID: 4862
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents2_WindowSelectionChangeEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);
}
