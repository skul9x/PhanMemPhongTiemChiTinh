using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200001C RID: 28
	[Guid("11219420-1768-11D1-95BE-00609797EA4F")]
	[ClassInterface(0)]
	[ComImport]
	public class ShellLinkObjectClass : IShellLinkDual2, ShellLinkObject
	{
		// Token: 0x060000C8 RID: 200
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern ShellLinkObjectClass();

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000C9 RID: 201
		// (set) Token: 0x060000CA RID: 202
		[DispId(1610743808)]
		public virtual extern string Path { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000CB RID: 203
		// (set) Token: 0x060000CC RID: 204
		[DispId(1610743810)]
		public virtual extern string Description { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000CD RID: 205
		// (set) Token: 0x060000CE RID: 206
		[DispId(1610743812)]
		public virtual extern string WorkingDirectory { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000CF RID: 207
		// (set) Token: 0x060000D0 RID: 208
		[DispId(1610743814)]
		public virtual extern string Arguments { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000D1 RID: 209
		// (set) Token: 0x060000D2 RID: 210
		[DispId(1610743816)]
		public virtual extern int Hotkey { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000D3 RID: 211
		// (set) Token: 0x060000D4 RID: 212
		[DispId(1610743818)]
		public virtual extern int ShowCommand { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000D5 RID: 213
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Resolve([In] int fFlags);

		// Token: 0x060000D6 RID: 214
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int GetIconLocation([MarshalAs(UnmanagedType.BStr)] out string pbs);

		// Token: 0x060000D7 RID: 215
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetIconLocation([MarshalAs(UnmanagedType.BStr)] [In] string bs, [In] int iIcon);

		// Token: 0x060000D8 RID: 216
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vWhere);

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000D9 RID: 217
		[DispId(1610809344)]
		public virtual extern FolderItem Target { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
