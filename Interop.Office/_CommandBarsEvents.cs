using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200008C RID: 140
	[InterfaceType(2)]
	[Guid("000C0352-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface _CommandBarsEvents
	{
		// Token: 0x060004DF RID: 1247
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void OnUpdate();
	}
}
