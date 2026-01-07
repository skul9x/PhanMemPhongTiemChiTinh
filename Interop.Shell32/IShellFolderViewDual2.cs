using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200001F RID: 31
	[TypeLibType(4176)]
	[Guid("31C147B6-0ADE-4A3C-B514-DDF932EF6D17")]
	[ComImport]
	public interface IShellFolderViewDual2 : IShellFolderViewDual
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000E3 RID: 227
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000E4 RID: 228
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000E5 RID: 229
		[DispId(1610743810)]
		Folder Folder { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000E6 RID: 230
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItems SelectedItems();

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000E7 RID: 231
		[DispId(1610743812)]
		FolderItem FocusedItem { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000E8 RID: 232
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectItem([MarshalAs(UnmanagedType.Struct)] [In] ref object pvfi, [In] int dwFlags);

		// Token: 0x060000E9 RID: 233
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string PopupItemMenu([MarshalAs(UnmanagedType.Interface)] [In] FolderItem pfi, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vx, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vy);

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000EA RID: 234
		[DispId(1610743815)]
		object Script { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000EB RID: 235
		[DispId(1610743816)]
		int ViewOptions { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000EC RID: 236
		// (set) Token: 0x060000ED RID: 237
		[DispId(1610809344)]
		uint CurrentViewMode { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000EE RID: 238
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectItemRelative([In] int iRelative);
	}
}
