using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000014 RID: 20
	[DefaultMember("Title")]
	[Guid("A7AE5F64-C4D7-4D7F-9307-4D24EE54B841")]
	[TypeLibType(4160)]
	[ComImport]
	public interface Folder3 : Folder2
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000061 RID: 97
		[DispId(0)]
		[IndexerName("Title")]
		string Title { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000062 RID: 98
		[DispId(1610743809)]
		object Application { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000063 RID: 99
		[DispId(1610743810)]
		object Parent { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000064 RID: 100
		[DispId(1610743811)]
		Folder ParentFolder { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000065 RID: 101
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItems Items();

		// Token: 0x06000066 RID: 102
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItem ParseName([MarshalAs(UnmanagedType.BStr)] [In] string bName);

		// Token: 0x06000067 RID: 103
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewFolder([MarshalAs(UnmanagedType.BStr)] [In] string bName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOptions);

		// Token: 0x06000068 RID: 104
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveHere([MarshalAs(UnmanagedType.Struct)] [In] object vItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOptions);

		// Token: 0x06000069 RID: 105
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyHere([MarshalAs(UnmanagedType.Struct)] [In] object vItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOptions);

		// Token: 0x0600006A RID: 106
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetDetailsOf([MarshalAs(UnmanagedType.Struct)] [In] object vItem, [In] int iColumn);

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600006B RID: 107
		[DispId(1610809344)]
		FolderItem Self { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600006C RID: 108
		[DispId(1610809345)]
		int OfflineStatus { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600006D RID: 109
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Synchronize();

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600006E RID: 110
		[DispId(1)]
		bool HaveToShowWebViewBarricade { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600006F RID: 111
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DismissedWebViewBarricade();

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000070 RID: 112
		// (set) Token: 0x06000071 RID: 113
		[DispId(2)]
		bool ShowWebViewBarricade { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
