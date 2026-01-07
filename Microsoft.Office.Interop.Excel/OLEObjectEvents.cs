using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000271 RID: 625
	[InterfaceType(2)]
	[Guid("00024410-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface OLEObjectEvents
	{
		// Token: 0x0600322B RID: 12843
		[DispId(1541)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void GotFocus();

		// Token: 0x0600322C RID: 12844
		[DispId(1542)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void LostFocus();
	}
}
