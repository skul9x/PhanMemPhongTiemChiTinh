using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000109 RID: 265
	[TypeLibType(4112)]
	[Guid("00024406-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IRecentFiles : IEnumerable
	{
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060006A2 RID: 1698
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060006A3 RID: 1699
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060006A4 RID: 1700
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060006A5 RID: 1701
		// (set) Token: 0x060006A6 RID: 1702
		[DispId(1423)]
		int Maximum { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060006A7 RID: 1703
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060006A8 RID: 1704
		[DispId(170)]
		RecentFile Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002BC RID: 700
		[DispId(0)]
		[IndexerName("_Default")]
		RecentFile this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060006AA RID: 1706
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RecentFile Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060006AB RID: 1707
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
