using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000152 RID: 338
	[Guid("0002099C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Hyperlinks : IEnumerable
	{
		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06000F33 RID: 3891
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06000F34 RID: 3892
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06000F35 RID: 3893
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06000F36 RID: 3894
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F37 RID: 3895
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000848 RID: 2120
		[DispId(0)]
		Hyperlink this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000F39 RID: 3897
		[DispId(100)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Hyperlink _Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Anchor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubAddress);

		// Token: 0x06000F3A RID: 3898
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Hyperlink Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Anchor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ScreenTip, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TextToDisplay, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Target);
	}
}
