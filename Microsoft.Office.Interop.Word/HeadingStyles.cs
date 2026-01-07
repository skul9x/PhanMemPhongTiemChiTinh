using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000140 RID: 320
	[Guid("0002098A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HeadingStyles : IEnumerable
	{
		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06000E80 RID: 3712
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06000E81 RID: 3713
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06000E82 RID: 3714
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000E83 RID: 3715
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06000E84 RID: 3716
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C5 RID: 1989
		[DispId(0)]
		HeadingStyle this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000E86 RID: 3718
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HeadingStyle Add([MarshalAs(UnmanagedType.Struct)] [In] ref object Style, [In] short Level);
	}
}
