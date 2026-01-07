using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x020000A1 RID: 161
	[TypeLibType(4288)]
	[Guid("000C0914-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebPageFonts : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060005D6 RID: 1494
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060005D7 RID: 1495
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060005D8 RID: 1496
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000335 RID: 821
		[DispId(0)]
		WebPageFont this[[In] MsoCharacterSet Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060005DA RID: 1498
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
