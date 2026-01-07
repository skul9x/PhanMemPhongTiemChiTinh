using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000012 RID: 18
	[DefaultMember("Title")]
	[Guid("F0D2D8EF-3890-11D2-BF8B-00C04FB93661")]
	[TypeLibType(4160)]
	[ComImport]
	public interface Folder2 : Folder
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000052 RID: 82
		[DispId(0)]
		[IndexerName("Title")]
		string Title { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000053 RID: 83
		[DispId(1610743809)]
		object Application { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000054 RID: 84
		[DispId(1610743810)]
		object Parent { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000055 RID: 85
		[DispId(1610743811)]
		Folder ParentFolder { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000056 RID: 86
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItems Items();

		// Token: 0x06000057 RID: 87
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItem ParseName([MarshalAs(UnmanagedType.BStr)] [In] string bName);

		// Token: 0x06000058 RID: 88
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewFolder([MarshalAs(UnmanagedType.BStr)] [In] string bName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOptions);

		// Token: 0x06000059 RID: 89
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveHere([MarshalAs(UnmanagedType.Struct)] [In] object vItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOptions);

		// Token: 0x0600005A RID: 90
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyHere([MarshalAs(UnmanagedType.Struct)] [In] object vItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOptions);

		// Token: 0x0600005B RID: 91
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetDetailsOf([MarshalAs(UnmanagedType.Struct)] [In] object vItem, [In] int iColumn);

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600005C RID: 92
		[DispId(1610809344)]
		FolderItem Self { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600005D RID: 93
		[DispId(1610809345)]
		int OfflineStatus { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600005E RID: 94
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Synchronize();

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005F RID: 95
		[DispId(1)]
		bool HaveToShowWebViewBarricade { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000060 RID: 96
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DismissedWebViewBarricade();
	}
}
