using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200001E RID: 30
	[TypeLibType(4176)]
	[Guid("E7A1AF80-4D96-11CF-960C-0080C7F4EE85")]
	[ComImport]
	public interface IShellFolderViewDual
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000DA RID: 218
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000DB RID: 219
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000DC RID: 220
		[DispId(1610743810)]
		Folder Folder { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000DD RID: 221
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItems SelectedItems();

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000DE RID: 222
		[DispId(1610743812)]
		FolderItem FocusedItem { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000DF RID: 223
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectItem([MarshalAs(UnmanagedType.Struct)] [In] ref object pvfi, [In] int dwFlags);

		// Token: 0x060000E0 RID: 224
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string PopupItemMenu([MarshalAs(UnmanagedType.Interface)] [In] FolderItem pfi, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vx, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vy);

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000E1 RID: 225
		[DispId(1610743815)]
		object Script { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000E2 RID: 226
		[DispId(1610743816)]
		int ViewOptions { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
