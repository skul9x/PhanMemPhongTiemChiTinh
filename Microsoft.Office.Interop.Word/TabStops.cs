using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E2 RID: 226
	[Guid("00020955-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TabStops : IEnumerable
	{
		// Token: 0x06000680 RID: 1664
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000681 RID: 1665
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000682 RID: 1666
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000683 RID: 1667
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000684 RID: 1668
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000365 RID: 869
		[DispId(0)]
		TabStop this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000686 RID: 1670
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop Add([In] float Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Alignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Leader);

		// Token: 0x06000687 RID: 1671
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();

		// Token: 0x06000688 RID: 1672
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop Before([In] float Position);

		// Token: 0x06000689 RID: 1673
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop After([In] float Position);
	}
}
