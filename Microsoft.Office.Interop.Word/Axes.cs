using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002FD RID: 765
	[Guid("354AB591-A217-48B4-99E4-14F58F15667D")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Axes : IEnumerable
	{
		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x060023FE RID: 9214
		[DispId(1610743808)]
		int Count { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012C2 RID: 4802
		[DispId(0)]
		Axis this[[In] XlAxisType Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002400 RID: 9216
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x06002401 RID: 9217
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x06002402 RID: 9218
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002403 RID: 9219
		[TypeLibFunc(1024)]
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Axis _Default([In] XlAxisType Type, [In] XlAxisGroup AxisGroup = XlAxisGroup.xlPrimary);

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x06002404 RID: 9220
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
