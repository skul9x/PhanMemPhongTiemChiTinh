using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000028 RID: 40
	[TypeLibType(4176)]
	[Guid("866738B9-6CF2-4DE8-8767-F794EBE74F4E")]
	[ComImport]
	public interface IShellDispatch5 : IShellDispatch4
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001A1 RID: 417
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001A2 RID: 418
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060001A3 RID: 419
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder NameSpace([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x060001A4 RID: 420
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder BrowseForFolder([In] int Hwnd, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [In] int Options, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RootFolder);

		// Token: 0x060001A5 RID: 421
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Windows();

		// Token: 0x060001A6 RID: 422
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x060001A7 RID: 423
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Explore([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x060001A8 RID: 424
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MinimizeAll();

		// Token: 0x060001A9 RID: 425
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UndoMinimizeALL();

		// Token: 0x060001AA RID: 426
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FileRun();

		// Token: 0x060001AB RID: 427
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CascadeWindows();

		// Token: 0x060001AC RID: 428
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileVertically();

		// Token: 0x060001AD RID: 429
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileHorizontally();

		// Token: 0x060001AE RID: 430
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShutdownWindows();

		// Token: 0x060001AF RID: 431
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Suspend();

		// Token: 0x060001B0 RID: 432
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EjectPC();

		// Token: 0x060001B1 RID: 433
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetTime();

		// Token: 0x060001B2 RID: 434
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TrayProperties();

		// Token: 0x060001B3 RID: 435
		[DispId(1610743826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help();

		// Token: 0x060001B4 RID: 436
		[DispId(1610743827)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindFiles();

		// Token: 0x060001B5 RID: 437
		[DispId(1610743828)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindComputer();

		// Token: 0x060001B6 RID: 438
		[DispId(1610743829)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshMenu();

		// Token: 0x060001B7 RID: 439
		[DispId(1610743830)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ControlPanelItem([MarshalAs(UnmanagedType.BStr)] [In] string bstrDir);

		// Token: 0x060001B8 RID: 440
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int IsRestricted([MarshalAs(UnmanagedType.BStr)] [In] string Group, [MarshalAs(UnmanagedType.BStr)] [In] string Restriction);

		// Token: 0x060001B9 RID: 441
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShellExecute([MarshalAs(UnmanagedType.BStr)] [In] string File, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vArgs, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOperation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vShow);

		// Token: 0x060001BA RID: 442
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindPrinter([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string Name, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string location, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string model);

		// Token: 0x060001BB RID: 443
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetSystemInformation([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060001BC RID: 444
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ServiceStart([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x060001BD RID: 445
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ServiceStop([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x060001BE RID: 446
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object IsServiceRunning([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x060001BF RID: 447
		[DispId(1610809351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CanStartStopService([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x060001C0 RID: 448
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowBrowserBar([MarshalAs(UnmanagedType.BStr)] [In] string bstrClsid, [MarshalAs(UnmanagedType.Struct)] [In] object bShow);

		// Token: 0x060001C1 RID: 449
		[DispId(1610874880)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToRecent([MarshalAs(UnmanagedType.Struct)] [In] object varFile, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string bstrCategory);

		// Token: 0x060001C2 RID: 450
		[DispId(1610940416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowsSecurity();

		// Token: 0x060001C3 RID: 451
		[DispId(1610940417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleDesktop();

		// Token: 0x060001C4 RID: 452
		[DispId(1610940418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ExplorerPolicy([MarshalAs(UnmanagedType.BStr)] [In] string bstrPolicyName);

		// Token: 0x060001C5 RID: 453
		[DispId(1610940419)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GetSetting([In] int lSetting);

		// Token: 0x060001C6 RID: 454
		[DispId(1611005952)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSwitcher();
	}
}
