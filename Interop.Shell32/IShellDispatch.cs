using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000024 RID: 36
	[Guid("D8F015C0-C278-11CE-A49E-444553540000")]
	[TypeLibType(4176)]
	[ComImport]
	public interface IShellDispatch
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000124 RID: 292
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000125 RID: 293
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000126 RID: 294
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder NameSpace([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x06000127 RID: 295
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder BrowseForFolder([In] int Hwnd, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [In] int Options, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RootFolder);

		// Token: 0x06000128 RID: 296
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Windows();

		// Token: 0x06000129 RID: 297
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x0600012A RID: 298
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Explore([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x0600012B RID: 299
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MinimizeAll();

		// Token: 0x0600012C RID: 300
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UndoMinimizeALL();

		// Token: 0x0600012D RID: 301
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FileRun();

		// Token: 0x0600012E RID: 302
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CascadeWindows();

		// Token: 0x0600012F RID: 303
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileVertically();

		// Token: 0x06000130 RID: 304
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileHorizontally();

		// Token: 0x06000131 RID: 305
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShutdownWindows();

		// Token: 0x06000132 RID: 306
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Suspend();

		// Token: 0x06000133 RID: 307
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EjectPC();

		// Token: 0x06000134 RID: 308
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetTime();

		// Token: 0x06000135 RID: 309
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TrayProperties();

		// Token: 0x06000136 RID: 310
		[DispId(1610743826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help();

		// Token: 0x06000137 RID: 311
		[DispId(1610743827)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindFiles();

		// Token: 0x06000138 RID: 312
		[DispId(1610743828)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindComputer();

		// Token: 0x06000139 RID: 313
		[DispId(1610743829)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshMenu();

		// Token: 0x0600013A RID: 314
		[DispId(1610743830)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ControlPanelItem([MarshalAs(UnmanagedType.BStr)] [In] string bstrDir);
	}
}
