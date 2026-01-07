using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000025 RID: 37
	[Guid("A4C6892C-3BA9-11D2-9DEA-00C04FB16162")]
	[TypeLibType(4176)]
	[ComImport]
	public interface IShellDispatch2 : IShellDispatch
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600013B RID: 315
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600013C RID: 316
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600013D RID: 317
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder NameSpace([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x0600013E RID: 318
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder BrowseForFolder([In] int Hwnd, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [In] int Options, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RootFolder);

		// Token: 0x0600013F RID: 319
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Windows();

		// Token: 0x06000140 RID: 320
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x06000141 RID: 321
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Explore([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x06000142 RID: 322
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MinimizeAll();

		// Token: 0x06000143 RID: 323
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UndoMinimizeALL();

		// Token: 0x06000144 RID: 324
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FileRun();

		// Token: 0x06000145 RID: 325
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CascadeWindows();

		// Token: 0x06000146 RID: 326
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileVertically();

		// Token: 0x06000147 RID: 327
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileHorizontally();

		// Token: 0x06000148 RID: 328
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShutdownWindows();

		// Token: 0x06000149 RID: 329
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Suspend();

		// Token: 0x0600014A RID: 330
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EjectPC();

		// Token: 0x0600014B RID: 331
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetTime();

		// Token: 0x0600014C RID: 332
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TrayProperties();

		// Token: 0x0600014D RID: 333
		[DispId(1610743826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help();

		// Token: 0x0600014E RID: 334
		[DispId(1610743827)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindFiles();

		// Token: 0x0600014F RID: 335
		[DispId(1610743828)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindComputer();

		// Token: 0x06000150 RID: 336
		[DispId(1610743829)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshMenu();

		// Token: 0x06000151 RID: 337
		[DispId(1610743830)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ControlPanelItem([MarshalAs(UnmanagedType.BStr)] [In] string bstrDir);

		// Token: 0x06000152 RID: 338
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int IsRestricted([MarshalAs(UnmanagedType.BStr)] [In] string Group, [MarshalAs(UnmanagedType.BStr)] [In] string Restriction);

		// Token: 0x06000153 RID: 339
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShellExecute([MarshalAs(UnmanagedType.BStr)] [In] string File, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vArgs, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOperation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vShow);

		// Token: 0x06000154 RID: 340
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindPrinter([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string Name, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string location, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string model);

		// Token: 0x06000155 RID: 341
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetSystemInformation([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000156 RID: 342
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ServiceStart([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x06000157 RID: 343
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ServiceStop([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x06000158 RID: 344
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object IsServiceRunning([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x06000159 RID: 345
		[DispId(1610809351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CanStartStopService([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x0600015A RID: 346
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowBrowserBar([MarshalAs(UnmanagedType.BStr)] [In] string bstrClsid, [MarshalAs(UnmanagedType.Struct)] [In] object bShow);
	}
}
