using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002AE RID: 686
	[TypeLibType(4096)]
	[Guid("000208BD-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface Trendlines
	{
		// Token: 0x17001CB0 RID: 7344
		// (get) Token: 0x06003A04 RID: 14852
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CB1 RID: 7345
		// (get) Token: 0x06003A05 RID: 14853
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CB2 RID: 7346
		// (get) Token: 0x06003A06 RID: 14854
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003A07 RID: 14855
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline Add([In] XlTrendlineType Type = XlTrendlineType.xlLinear, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Order, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Period, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Backward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Intercept, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayEquation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayRSquared, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x17001CB3 RID: 7347
		// (get) Token: 0x06003A08 RID: 14856
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003A09 RID: 14857
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003A0A RID: 14858
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06003A0B RID: 14859
		[TypeLibFunc(1024)]
		[DispId(0)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline _Default([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);
	}
}
