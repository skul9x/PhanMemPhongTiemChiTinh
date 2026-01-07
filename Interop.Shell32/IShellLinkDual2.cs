using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200001B RID: 27
	[TypeLibType(4176)]
	[Guid("317EE249-F12E-11D2-B1E4-00C04F8EEB3E")]
	[ComImport]
	public interface IShellLinkDual2 : IShellLinkDual
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000B7 RID: 183
		// (set) Token: 0x060000B8 RID: 184
		[DispId(1610743808)]
		string Path { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B9 RID: 185
		// (set) Token: 0x060000BA RID: 186
		[DispId(1610743810)]
		string Description { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000BB RID: 187
		// (set) Token: 0x060000BC RID: 188
		[DispId(1610743812)]
		string WorkingDirectory { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000BD RID: 189
		// (set) Token: 0x060000BE RID: 190
		[DispId(1610743814)]
		string Arguments { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000BF RID: 191
		// (set) Token: 0x060000C0 RID: 192
		[DispId(1610743816)]
		int Hotkey { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000C1 RID: 193
		// (set) Token: 0x060000C2 RID: 194
		[DispId(1610743818)]
		int ShowCommand { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000C3 RID: 195
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resolve([In] int fFlags);

		// Token: 0x060000C4 RID: 196
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetIconLocation([MarshalAs(UnmanagedType.BStr)] out string pbs);

		// Token: 0x060000C5 RID: 197
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetIconLocation([MarshalAs(UnmanagedType.BStr)] [In] string bs, [In] int iIcon);

		// Token: 0x060000C6 RID: 198
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vWhere);

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000C7 RID: 199
		[DispId(1610809344)]
		FolderItem Target { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
