using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200000D RID: 13
	[TypeLibType(4160)]
	[DefaultMember("Name")]
	[Guid("FAC32C80-CBE4-11CE-8350-444553540000")]
	[ComImport]
	public interface FolderItem
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000029 RID: 41
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002A RID: 42
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002B RID: 43
		// (set) Token: 0x0600002C RID: 44
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002D RID: 45
		[DispId(1610743812)]
		string Path { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002E RID: 46
		[DispId(1610743813)]
		object GetLink { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002F RID: 47
		[DispId(1610743814)]
		object GetFolder { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000030 RID: 48
		[DispId(1610743815)]
		bool IsLink { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000031 RID: 49
		[DispId(1610743816)]
		bool IsFolder { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000032 RID: 50
		[DispId(1610743817)]
		bool IsFileSystem { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000033 RID: 51
		[DispId(1610743818)]
		bool IsBrowsable { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000034 RID: 52
		// (set) Token: 0x06000035 RID: 53
		[DispId(1610743819)]
		DateTime ModifyDate { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000036 RID: 54
		[DispId(1610743821)]
		int Size { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000037 RID: 55
		[DispId(1610743822)]
		string Type { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000038 RID: 56
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItemVerbs Verbs();

		// Token: 0x06000039 RID: 57
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InvokeVerb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vVerb);
	}
}
