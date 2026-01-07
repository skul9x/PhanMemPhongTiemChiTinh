using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001DF RID: 479
	[Guid("00024474-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IListRows : IEnumerable
	{
		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x060020E0 RID: 8416
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x060020E1 RID: 8417
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x060020E2 RID: 8418
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060020E3 RID: 8419
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListRow Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);

		// Token: 0x1700105D RID: 4189
		[DispId(0)]
		[IndexerName("_Default")]
		ListRow this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060020E5 RID: 8421
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x060020E6 RID: 8422
		[DispId(170)]
		ListRow Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x060020E7 RID: 8423
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060020E8 RID: 8424
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListRow AddEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysInsert);
	}
}
