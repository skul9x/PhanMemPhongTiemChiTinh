using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200019B RID: 411
	[Guid("000209F3-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[ComImport]
	public interface OCXEvents
	{
		// Token: 0x060014B6 RID: 5302
		[DispId(-2147417888)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void GotFocus();

		// Token: 0x060014B7 RID: 5303
		[DispId(-2147417887)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void LostFocus();
	}
}
