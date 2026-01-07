using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000021 RID: 33
	[ComSourceInterfaces("Shell32.DShellFolderViewEvents\0\0")]
	[Guid("62112AA1-EBE4-11CF-A5FB-0020AFE7292D")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class ShellFolderViewClass : IShellFolderViewDual3, ShellFolderView, DShellFolderViewEvents_Event
	{
		// Token: 0x06000104 RID: 260
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ShellFolderViewClass();

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000105 RID: 261
		[DispId(1610743808)]
		public virtual extern object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000106 RID: 262
		[DispId(1610743809)]
		public virtual extern object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000107 RID: 263
		[DispId(1610743810)]
		public virtual extern Folder Folder { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000108 RID: 264
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern FolderItems SelectedItems();

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000109 RID: 265
		[DispId(1610743812)]
		public virtual extern FolderItem FocusedItem { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600010A RID: 266
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SelectItem([MarshalAs(UnmanagedType.Struct)] [In] ref object pvfi, [In] int dwFlags);

		// Token: 0x0600010B RID: 267
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string PopupItemMenu([MarshalAs(UnmanagedType.Interface)] [In] FolderItem pfi, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vx, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vy);

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600010C RID: 268
		[DispId(1610743815)]
		public virtual extern object Script { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600010D RID: 269
		[DispId(1610743816)]
		public virtual extern int ViewOptions { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600010E RID: 270
		// (set) Token: 0x0600010F RID: 271
		[DispId(1610809344)]
		public virtual extern uint CurrentViewMode { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000110 RID: 272
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SelectItemRelative([In] int iRelative);

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000111 RID: 273
		// (set) Token: 0x06000112 RID: 274
		[DispId(1610874880)]
		public virtual extern string GroupBy { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000113 RID: 275
		// (set) Token: 0x06000114 RID: 276
		[DispId(1610874882)]
		public virtual extern uint FolderFlags { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000115 RID: 277
		// (set) Token: 0x06000116 RID: 278
		[DispId(1610874884)]
		public virtual extern string SortColumns { [DispId(1610874884)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874884)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000118 RID: 280
		// (set) Token: 0x06000117 RID: 279
		[DispId(1610874886)]
		public virtual extern int IconSize { [DispId(1610874886)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874886)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000119 RID: 281
		[DispId(1610874888)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FilterView([MarshalAs(UnmanagedType.BStr)] [In] string bstrFilterText);

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600011A RID: 282
		// (remove) Token: 0x0600011B RID: 283
		public virtual extern event DShellFolderViewEvents_SelectionChangedEventHandler SelectionChanged;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600011C RID: 284
		// (remove) Token: 0x0600011D RID: 285
		public virtual extern event DShellFolderViewEvents_EnumDoneEventHandler EnumDone;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600011E RID: 286
		// (remove) Token: 0x0600011F RID: 287
		public virtual extern event DShellFolderViewEvents_VerbInvokedEventHandler VerbInvoked;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000120 RID: 288
		// (remove) Token: 0x06000121 RID: 289
		public virtual extern event DShellFolderViewEvents_DefaultVerbInvokedEventHandler DefaultVerbInvoked;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000122 RID: 290
		// (remove) Token: 0x06000123 RID: 291
		public virtual extern event DShellFolderViewEvents_BeginDragEventHandler BeginDrag;
	}
}
