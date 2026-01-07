using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000214 RID: 532
	[TypeLibType(4112)]
	[Guid("000244AA-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISortFields : IEnumerable
	{
		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06002351 RID: 9041
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06002352 RID: 9042
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06002353 RID: 9043
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002354 RID: 9044
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SortField Add([MarshalAs(UnmanagedType.Interface)] [In] Range Key, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SortOn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Order, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DataOption);

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06002355 RID: 9045
		[DispId(170)]
		SortField Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06002356 RID: 9046
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002357 RID: 9047
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x1700120D RID: 4621
		[DispId(0)]
		[IndexerName("_Default")]
		SortField this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002359 RID: 9049
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
