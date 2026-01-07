using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000192 RID: 402
	[Guid("000208BD-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ITrendlines : IEnumerable
	{
		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06001BE1 RID: 7137
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06001BE2 RID: 7138
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06001BE3 RID: 7139
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001BE4 RID: 7140
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline Add([In] XlTrendlineType Type = XlTrendlineType.xlLinear, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Order, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Period, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Backward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Intercept, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayEquation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayRSquared, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06001BE5 RID: 7141
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001BE6 RID: 7142
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001BE7 RID: 7143
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001BE8 RID: 7144
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Trendline _Default([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);
	}
}
