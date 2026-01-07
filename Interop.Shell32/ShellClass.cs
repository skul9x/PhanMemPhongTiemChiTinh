using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000029 RID: 41
	[Guid("13709620-C279-11CE-A49E-444553540000")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class ShellClass : IShellDispatch5, Shell
	{
		// Token: 0x060001C7 RID: 455
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ShellClass();

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001C8 RID: 456
		[DispId(1610743808)]
		public virtual extern object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001C9 RID: 457
		[DispId(1610743809)]
		public virtual extern object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060001CA RID: 458
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Folder NameSpace([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x060001CB RID: 459
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Folder BrowseForFolder([In] int Hwnd, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [In] int Options, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RootFolder);

		// Token: 0x060001CC RID: 460
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Windows();

		// Token: 0x060001CD RID: 461
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Open([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x060001CE RID: 462
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Explore([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x060001CF RID: 463
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MinimizeAll();

		// Token: 0x060001D0 RID: 464
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UndoMinimizeALL();

		// Token: 0x060001D1 RID: 465
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FileRun();

		// Token: 0x060001D2 RID: 466
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CascadeWindows();

		// Token: 0x060001D3 RID: 467
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TileVertically();

		// Token: 0x060001D4 RID: 468
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TileHorizontally();

		// Token: 0x060001D5 RID: 469
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShutdownWindows();

		// Token: 0x060001D6 RID: 470
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Suspend();

		// Token: 0x060001D7 RID: 471
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EjectPC();

		// Token: 0x060001D8 RID: 472
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetTime();

		// Token: 0x060001D9 RID: 473
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TrayProperties();

		// Token: 0x060001DA RID: 474
		[DispId(1610743826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Help();

		// Token: 0x060001DB RID: 475
		[DispId(1610743827)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FindFiles();

		// Token: 0x060001DC RID: 476
		[DispId(1610743828)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FindComputer();

		// Token: 0x060001DD RID: 477
		[DispId(1610743829)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RefreshMenu();

		// Token: 0x060001DE RID: 478
		[DispId(1610743830)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ControlPanelItem([MarshalAs(UnmanagedType.BStr)] [In] string bstrDir);

		// Token: 0x060001DF RID: 479
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int IsRestricted([MarshalAs(UnmanagedType.BStr)] [In] string Group, [MarshalAs(UnmanagedType.BStr)] [In] string Restriction);

		// Token: 0x060001E0 RID: 480
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShellExecute([MarshalAs(UnmanagedType.BStr)] [In] string File, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vArgs, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOperation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vShow);

		// Token: 0x060001E1 RID: 481
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FindPrinter([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string Name, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string location, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string model);

		// Token: 0x060001E2 RID: 482
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetSystemInformation([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060001E3 RID: 483
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ServiceStart([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x060001E4 RID: 484
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ServiceStop([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x060001E5 RID: 485
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object IsServiceRunning([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x060001E6 RID: 486
		[DispId(1610809351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object CanStartStopService([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x060001E7 RID: 487
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ShowBrowserBar([MarshalAs(UnmanagedType.BStr)] [In] string bstrClsid, [MarshalAs(UnmanagedType.Struct)] [In] object bShow);

		// Token: 0x060001E8 RID: 488
		[DispId(1610874880)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddToRecent([MarshalAs(UnmanagedType.Struct)] [In] object varFile, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string bstrCategory);

		// Token: 0x060001E9 RID: 489
		[DispId(1610940416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void WindowsSecurity();

		// Token: 0x060001EA RID: 490
		[DispId(1610940417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ToggleDesktop();

		// Token: 0x060001EB RID: 491
		[DispId(1610940418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ExplorerPolicy([MarshalAs(UnmanagedType.BStr)] [In] string bstrPolicyName);

		// Token: 0x060001EC RID: 492
		[DispId(1610940419)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool GetSetting([In] int lSetting);

		// Token: 0x060001ED RID: 493
		[DispId(1611005952)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void WindowSwitcher();
	}
}
