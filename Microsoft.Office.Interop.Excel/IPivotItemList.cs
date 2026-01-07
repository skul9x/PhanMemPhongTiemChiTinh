using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D3 RID: 467
	[Guid("00024468-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotItemList : IEnumerable
	{
		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06002054 RID: 8276
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06002055 RID: 8277
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06002056 RID: 8278
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06002057 RID: 8279
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002058 RID: 8280
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotItem Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17001007 RID: 4103
		[DispId(0)]
		[IndexerName("_Default")]
		PivotItem this[[MarshalAs(UnmanagedType.Struct)] [In] object Field]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600205A RID: 8282
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
