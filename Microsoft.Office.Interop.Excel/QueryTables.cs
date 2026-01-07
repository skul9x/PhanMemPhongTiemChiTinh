using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200028F RID: 655
	[InterfaceType(2)]
	[Guid("00024429-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface QueryTables
	{
		// Token: 0x17001AEB RID: 6891
		// (get) Token: 0x060036FD RID: 14077
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AEC RID: 6892
		// (get) Token: 0x060036FE RID: 14078
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AED RID: 6893
		// (get) Token: 0x060036FF RID: 14079
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001AEE RID: 6894
		// (get) Token: 0x06003700 RID: 14080
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003701 RID: 14081
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryTable Add([MarshalAs(UnmanagedType.Struct)] [In] object Connection, [MarshalAs(UnmanagedType.Interface)] [In] Range Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sql);

		// Token: 0x06003702 RID: 14082
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryTable Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17001AEF RID: 6895
		[DispId(0)]
		[IndexerName("_Default")]
		QueryTable this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003704 RID: 14084
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
