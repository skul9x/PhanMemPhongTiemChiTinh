using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200023F RID: 575
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002441D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PivotCaches
	{
		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x06002885 RID: 10373
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x06002886 RID: 10374
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x06002887 RID: 10375
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x06002888 RID: 10376
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002889 RID: 10377
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17001423 RID: 5155
		[DispId(0)]
		[IndexerName("_Default")]
		PivotCache this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600288B RID: 10379
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600288C RID: 10380
		[DispId(181)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache Add([In] XlPivotTableSourceType SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData);

		// Token: 0x0600288D RID: 10381
		[DispId(1896)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCache Create([In] XlPivotTableSourceType SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Version);
	}
}
