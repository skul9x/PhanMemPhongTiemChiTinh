using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000106 RID: 262
	[Guid("00024404-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IHPageBreaks : IEnumerable
	{
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600068A RID: 1674
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600068B RID: 1675
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600068C RID: 1676
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600068D RID: 1677
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600068E RID: 1678
		[DispId(170)]
		HPageBreak Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002A9 RID: 681
		[DispId(0)]
		[IndexerName("_Default")]
		HPageBreak this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000690 RID: 1680
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000691 RID: 1681
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HPageBreak Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Before);
	}
}
