using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000229 RID: 553
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024406-0000-0000-C000-000000000046")]
	[ComImport]
	public interface RecentFiles
	{
		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x06002690 RID: 9872
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06002691 RID: 9873
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06002692 RID: 9874
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06002693 RID: 9875
		// (set) Token: 0x06002694 RID: 9876
		[DispId(1423)]
		int Maximum { [DispId(1423)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1423)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06002695 RID: 9877
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x06002696 RID: 9878
		[DispId(170)]
		RecentFile Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700131D RID: 4893
		[DispId(0)]
		[IndexerName("_Default")]
		RecentFile this[[In] int Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002698 RID: 9880
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RecentFile Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06002699 RID: 9881
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
