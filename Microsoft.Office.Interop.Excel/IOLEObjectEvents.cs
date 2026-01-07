using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000155 RID: 341
	[Guid("00024410-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IOLEObjectEvents
	{
		// Token: 0x06001408 RID: 5128
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GotFocus();

		// Token: 0x06001409 RID: 5129
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LostFocus();
	}
}
