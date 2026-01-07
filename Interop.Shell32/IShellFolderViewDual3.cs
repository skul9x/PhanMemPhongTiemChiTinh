using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000020 RID: 32
	[Guid("29EC8E6C-46D3-411F-BAAA-611A6C9CAC66")]
	[TypeLibType(4176)]
	[ComImport]
	public interface IShellFolderViewDual3 : IShellFolderViewDual2
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000EF RID: 239
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000F0 RID: 240
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000F1 RID: 241
		[DispId(1610743810)]
		Folder Folder { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000F2 RID: 242
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItems SelectedItems();

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000F3 RID: 243
		[DispId(1610743812)]
		FolderItem FocusedItem { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000F4 RID: 244
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectItem([MarshalAs(UnmanagedType.Struct)] [In] ref object pvfi, [In] int dwFlags);

		// Token: 0x060000F5 RID: 245
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string PopupItemMenu([MarshalAs(UnmanagedType.Interface)] [In] FolderItem pfi, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vx, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vy);

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000F6 RID: 246
		[DispId(1610743815)]
		object Script { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F7 RID: 247
		[DispId(1610743816)]
		int ViewOptions { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F8 RID: 248
		// (set) Token: 0x060000F9 RID: 249
		[DispId(1610809344)]
		uint CurrentViewMode { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000FA RID: 250
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectItemRelative([In] int iRelative);

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000FB RID: 251
		// (set) Token: 0x060000FC RID: 252
		[DispId(1610874880)]
		string GroupBy { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000FD RID: 253
		// (set) Token: 0x060000FE RID: 254
		[DispId(1610874882)]
		uint FolderFlags { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000FF RID: 255
		// (set) Token: 0x06000100 RID: 256
		[DispId(1610874884)]
		string SortColumns { [DispId(1610874884)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874884)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000102 RID: 258
		// (set) Token: 0x06000101 RID: 257
		[DispId(1610874886)]
		int IconSize { [DispId(1610874886)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874886)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000103 RID: 259
		[DispId(1610874888)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FilterView([MarshalAs(UnmanagedType.BStr)] [In] string bstrFilterText);
	}
}
