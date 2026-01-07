using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000016 RID: 22
	[DefaultMember("Name")]
	[Guid("2FE352EA-FD1F-11D2-B1F4-00C04F8EEB3E")]
	[ClassInterface(0)]
	[ComImport]
	public class ShellFolderItemClass : FolderItem2, ShellFolderItem
	{
		// Token: 0x06000085 RID: 133
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern ShellFolderItemClass();

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000086 RID: 134
		[DispId(1610743808)]
		public virtual extern object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000087 RID: 135
		[DispId(1610743809)]
		public virtual extern object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000088 RID: 136
		// (set) Token: 0x06000089 RID: 137
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600008A RID: 138
		[DispId(1610743812)]
		public virtual extern string Path { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600008B RID: 139
		[DispId(1610743813)]
		public virtual extern object GetLink { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600008C RID: 140
		[DispId(1610743814)]
		public virtual extern object GetFolder { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600008D RID: 141
		[DispId(1610743815)]
		public virtual extern bool IsLink { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600008E RID: 142
		[DispId(1610743816)]
		public virtual extern bool IsFolder { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600008F RID: 143
		[DispId(1610743817)]
		public virtual extern bool IsFileSystem { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000090 RID: 144
		[DispId(1610743818)]
		public virtual extern bool IsBrowsable { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000091 RID: 145
		// (set) Token: 0x06000092 RID: 146
		[DispId(1610743819)]
		public virtual extern DateTime ModifyDate { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000093 RID: 147
		[DispId(1610743821)]
		public virtual extern int Size { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000094 RID: 148
		[DispId(1610743822)]
		public virtual extern string Type { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000095 RID: 149
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern FolderItemVerbs Verbs();

		// Token: 0x06000096 RID: 150
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void InvokeVerb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vVerb);

		// Token: 0x06000097 RID: 151
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void InvokeVerbEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vVerb, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vArgs);

		// Token: 0x06000098 RID: 152
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ExtendedProperty([MarshalAs(UnmanagedType.BStr)] [In] string bstrPropName);
	}
}
