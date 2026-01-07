using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C5 RID: 453
	// (Invoke) Token: 0x0600181E RID: 6174
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_MailMergeDataSourceValidate2EventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Handled);
}
