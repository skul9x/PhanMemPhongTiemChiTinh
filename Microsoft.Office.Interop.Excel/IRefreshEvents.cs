using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000171 RID: 369
	[Guid("0002441B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IRefreshEvents
	{
		// Token: 0x0600185D RID: 6237
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeRefresh([In] [Out] ref bool Cancel);

		// Token: 0x0600185E RID: 6238
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AfterRefresh([In] bool Success);
	}
}
