using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VBIDE
{
	// Token: 0x02000015 RID: 21
	[TypeLibType(4096)]
	[Guid("0002E118-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface _dispReferencesEvents
	{
		// Token: 0x06000055 RID: 85
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemAdded([MarshalAs(UnmanagedType.Interface)] [In] Reference Reference);

		// Token: 0x06000056 RID: 86
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemRemoved([MarshalAs(UnmanagedType.Interface)] [In] Reference Reference);
	}
}
