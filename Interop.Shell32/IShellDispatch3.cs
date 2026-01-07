using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000026 RID: 38
	[Guid("177160CA-BB5A-411C-841D-BD38FACDEAA0")]
	[TypeLibType(4176)]
	[ComImport]
	public interface IShellDispatch3 : IShellDispatch2
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600015B RID: 347
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600015C RID: 348
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600015D RID: 349
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder NameSpace([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x0600015E RID: 350
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder BrowseForFolder([In] int Hwnd, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [In] int Options, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RootFolder);

		// Token: 0x0600015F RID: 351
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Windows();

		// Token: 0x06000160 RID: 352
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x06000161 RID: 353
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Explore([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x06000162 RID: 354
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MinimizeAll();

		// Token: 0x06000163 RID: 355
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UndoMinimizeALL();

		// Token: 0x06000164 RID: 356
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FileRun();

		// Token: 0x06000165 RID: 357
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CascadeWindows();

		// Token: 0x06000166 RID: 358
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileVertically();

		// Token: 0x06000167 RID: 359
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileHorizontally();

		// Token: 0x06000168 RID: 360
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShutdownWindows();

		// Token: 0x06000169 RID: 361
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Suspend();

		// Token: 0x0600016A RID: 362
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EjectPC();

		// Token: 0x0600016B RID: 363
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetTime();

		// Token: 0x0600016C RID: 364
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TrayProperties();

		// Token: 0x0600016D RID: 365
		[DispId(1610743826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help();

		// Token: 0x0600016E RID: 366
		[DispId(1610743827)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindFiles();

		// Token: 0x0600016F RID: 367
		[DispId(1610743828)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindComputer();

		// Token: 0x06000170 RID: 368
		[DispId(1610743829)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshMenu();

		// Token: 0x06000171 RID: 369
		[DispId(1610743830)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ControlPanelItem([MarshalAs(UnmanagedType.BStr)] [In] string bstrDir);

		// Token: 0x06000172 RID: 370
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int IsRestricted([MarshalAs(UnmanagedType.BStr)] [In] string Group, [MarshalAs(UnmanagedType.BStr)] [In] string Restriction);

		// Token: 0x06000173 RID: 371
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShellExecute([MarshalAs(UnmanagedType.BStr)] [In] string File, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vArgs, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOperation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vShow);

		// Token: 0x06000174 RID: 372
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindPrinter([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string Name, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string location, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string model);

		// Token: 0x06000175 RID: 373
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetSystemInformation([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000176 RID: 374
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ServiceStart([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x06000177 RID: 375
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ServiceStop([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x06000178 RID: 376
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object IsServiceRunning([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x06000179 RID: 377
		[DispId(1610809351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CanStartStopService([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x0600017A RID: 378
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowBrowserBar([MarshalAs(UnmanagedType.BStr)] [In] string bstrClsid, [MarshalAs(UnmanagedType.Struct)] [In] object bShow);

		// Token: 0x0600017B RID: 379
		[DispId(1610874880)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToRecent([MarshalAs(UnmanagedType.Struct)] [In] object varFile, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string bstrCategory);
	}
}
