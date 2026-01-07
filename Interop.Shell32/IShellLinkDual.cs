using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200001A RID: 26
	[TypeLibType(4176)]
	[Guid("88A05C00-F000-11CE-8350-444553540000")]
	[ComImport]
	public interface IShellLinkDual
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A7 RID: 167
		// (set) Token: 0x060000A8 RID: 168
		[DispId(1610743808)]
		string Path { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A9 RID: 169
		// (set) Token: 0x060000AA RID: 170
		[DispId(1610743810)]
		string Description { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000AB RID: 171
		// (set) Token: 0x060000AC RID: 172
		[DispId(1610743812)]
		string WorkingDirectory { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000AD RID: 173
		// (set) Token: 0x060000AE RID: 174
		[DispId(1610743814)]
		string Arguments { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000AF RID: 175
		// (set) Token: 0x060000B0 RID: 176
		[DispId(1610743816)]
		int Hotkey { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000B1 RID: 177
		// (set) Token: 0x060000B2 RID: 178
		[DispId(1610743818)]
		int ShowCommand { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000B3 RID: 179
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resolve([In] int fFlags);

		// Token: 0x060000B4 RID: 180
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetIconLocation([MarshalAs(UnmanagedType.BStr)] out string pbs);

		// Token: 0x060000B5 RID: 181
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetIconLocation([MarshalAs(UnmanagedType.BStr)] [In] string bs, [In] int iIcon);

		// Token: 0x060000B6 RID: 182
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vWhere);
	}
}
