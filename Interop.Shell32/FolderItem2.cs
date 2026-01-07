using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000015 RID: 21
	[DefaultMember("Name")]
	[Guid("EDC817AA-92B8-11D1-B075-00C04FC33AA5")]
	[TypeLibType(4160)]
	[ComImport]
	public interface FolderItem2 : FolderItem
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000072 RID: 114
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000073 RID: 115
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000074 RID: 116
		// (set) Token: 0x06000075 RID: 117
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000076 RID: 118
		[DispId(1610743812)]
		string Path { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000077 RID: 119
		[DispId(1610743813)]
		object GetLink { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000078 RID: 120
		[DispId(1610743814)]
		object GetFolder { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000079 RID: 121
		[DispId(1610743815)]
		bool IsLink { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007A RID: 122
		[DispId(1610743816)]
		bool IsFolder { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600007B RID: 123
		[DispId(1610743817)]
		bool IsFileSystem { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600007C RID: 124
		[DispId(1610743818)]
		bool IsBrowsable { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600007D RID: 125
		// (set) Token: 0x0600007E RID: 126
		[DispId(1610743819)]
		DateTime ModifyDate { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600007F RID: 127
		[DispId(1610743821)]
		int Size { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000080 RID: 128
		[DispId(1610743822)]
		string Type { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000081 RID: 129
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItemVerbs Verbs();

		// Token: 0x06000082 RID: 130
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InvokeVerb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vVerb);

		// Token: 0x06000083 RID: 131
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InvokeVerbEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vVerb, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vArgs);

		// Token: 0x06000084 RID: 132
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ExtendedProperty([MarshalAs(UnmanagedType.BStr)] [In] string bstrPropName);
	}
}
