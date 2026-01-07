using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001E6 RID: 486
	[Guid("000209F3-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[ComImport]
	public interface OCXEvents
	{
		// Token: 0x06001B01 RID: 6913
		[DispId(-2147417888)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void GotFocus();

		// Token: 0x06001B02 RID: 6914
		[DispId(-2147417887)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void LostFocus();
	}
}
