using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002E1 RID: 737
	[InterfaceType(2)]
	[Guid("00024460-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4096)]
	[ComImport]
	public interface SmartTag
	{
		// Token: 0x17001EEC RID: 7916
		// (get) Token: 0x06003D92 RID: 15762
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EED RID: 7917
		// (get) Token: 0x06003D93 RID: 15763
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EEE RID: 7918
		// (get) Token: 0x06003D94 RID: 15764
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001EEF RID: 7919
		// (get) Token: 0x06003D95 RID: 15765
		[DispId(2212)]
		string DownloadURL { [DispId(2212)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001EF0 RID: 7920
		// (get) Token: 0x06003D96 RID: 15766
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001EF1 RID: 7921
		// (get) Token: 0x06003D97 RID: 15767
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001EF2 RID: 7922
		// (get) Token: 0x06003D98 RID: 15768
		[DispId(2213)]
		string XML { [DispId(2213)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001EF3 RID: 7923
		// (get) Token: 0x06003D99 RID: 15769
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003D9A RID: 15770
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001EF4 RID: 7924
		// (get) Token: 0x06003D9B RID: 15771
		[DispId(2214)]
		SmartTagActions SmartTagActions { [DispId(2214)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EF5 RID: 7925
		// (get) Token: 0x06003D9C RID: 15772
		[DispId(2135)]
		CustomProperties Properties { [DispId(2135)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
