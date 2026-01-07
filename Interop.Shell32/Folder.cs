using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000011 RID: 17
	[TypeLibType(4160)]
	[DefaultMember("Title")]
	[Guid("BBCBDE60-C3FF-11CE-8350-444553540000")]
	[ComImport]
	public interface Folder
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000048 RID: 72
		[DispId(0)]
		[IndexerName("Title")]
		string Title { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000049 RID: 73
		[DispId(1610743809)]
		object Application { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600004A RID: 74
		[DispId(1610743810)]
		object Parent { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600004B RID: 75
		[DispId(1610743811)]
		Folder ParentFolder { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600004C RID: 76
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItems Items();

		// Token: 0x0600004D RID: 77
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItem ParseName([MarshalAs(UnmanagedType.BStr)] [In] string bName);

		// Token: 0x0600004E RID: 78
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewFolder([MarshalAs(UnmanagedType.BStr)] [In] string bName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOptions);

		// Token: 0x0600004F RID: 79
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveHere([MarshalAs(UnmanagedType.Struct)] [In] object vItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOptions);

		// Token: 0x06000050 RID: 80
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyHere([MarshalAs(UnmanagedType.Struct)] [In] object vItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOptions);

		// Token: 0x06000051 RID: 81
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetDetailsOf([MarshalAs(UnmanagedType.Struct)] [In] object vItem, [In] int iColumn);
	}
}
