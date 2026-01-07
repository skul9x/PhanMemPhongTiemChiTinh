using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000123 RID: 291
	[TypeLibType(4112)]
	[Guid("0002441D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotCaches : IEnumerable
	{
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000A62 RID: 2658
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000A63 RID: 2659
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000A64 RID: 2660
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000A65 RID: 2661
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A66 RID: 2662
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x170004A7 RID: 1191
		[DispId(0)]
		[IndexerName("_Default")]
		PivotCache this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000A68 RID: 2664
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000A69 RID: 2665
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache Add([In] XlPivotTableSourceType SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData);

		// Token: 0x06000A6A RID: 2666
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache Create([In] XlPivotTableSourceType SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Version);
	}
}
