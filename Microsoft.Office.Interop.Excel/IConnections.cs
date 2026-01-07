using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001F1 RID: 497
	[Guid("00024486-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IConnections : IEnumerable
	{
		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06002192 RID: 8594
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06002193 RID: 8595
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06002194 RID: 8596
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06002195 RID: 8597
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002196 RID: 8598
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		WorkbookConnection AddFromFile([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x06002197 RID: 8599
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		WorkbookConnection Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.Struct)] [In] object ConnectionString, [MarshalAs(UnmanagedType.Struct)] [In] object CommandText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object lCmdtype);

		// Token: 0x06002198 RID: 8600
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		WorkbookConnection Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x170010EB RID: 4331
		[DispId(0)]
		[IndexerName("_Default")]
		WorkbookConnection this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600219A RID: 8602
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
