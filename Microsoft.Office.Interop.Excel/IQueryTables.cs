using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000173 RID: 371
	[Guid("00024429-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IQueryTables : IEnumerable
	{
		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x060018DA RID: 6362
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x060018DB RID: 6363
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x060018DC RID: 6364
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x060018DD RID: 6365
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060018DE RID: 6366
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryTable Add([MarshalAs(UnmanagedType.Struct)] [In] object Connection, [MarshalAs(UnmanagedType.Interface)] [In] Range Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sql);

		// Token: 0x060018DF RID: 6367
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryTable Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17000B73 RID: 2931
		[DispId(0)]
		[IndexerName("_Default")]
		QueryTable this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060018E1 RID: 6369
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
