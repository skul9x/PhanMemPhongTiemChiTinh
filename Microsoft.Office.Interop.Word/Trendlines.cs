using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F8 RID: 760
	[Guid("54B7061A-D56C-40E5-B85B-58146446C782")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Trendlines : IEnumerable
	{
		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x0600233E RID: 9022
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600233F RID: 9023
		[DispId(181)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline Add([In] XlTrendlineType Type = XlTrendlineType.xlLinear, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Order, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Period, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Backward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Intercept, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayEquation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayRSquared, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x06002340 RID: 9024
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001255 RID: 4693
		[DispId(0)]
		Trendline this[[MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002342 RID: 9026
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x06002343 RID: 9027
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x06002344 RID: 9028
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002345 RID: 9029
		[DispId(1610743815)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline _Default([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);
	}
}
