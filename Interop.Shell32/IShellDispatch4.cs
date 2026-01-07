using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000027 RID: 39
	[Guid("EFD84B2D-4BCF-4298-BE25-EB542A59FBDA")]
	[TypeLibType(4176)]
	[ComImport]
	public interface IShellDispatch4 : IShellDispatch3
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600017C RID: 380
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600017D RID: 381
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600017E RID: 382
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder NameSpace([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x0600017F RID: 383
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Folder BrowseForFolder([In] int Hwnd, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [In] int Options, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RootFolder);

		// Token: 0x06000180 RID: 384
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Windows();

		// Token: 0x06000181 RID: 385
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x06000182 RID: 386
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Explore([MarshalAs(UnmanagedType.Struct)] [In] object vDir);

		// Token: 0x06000183 RID: 387
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MinimizeAll();

		// Token: 0x06000184 RID: 388
		[DispId(1610743816)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UndoMinimizeALL();

		// Token: 0x06000185 RID: 389
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FileRun();

		// Token: 0x06000186 RID: 390
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CascadeWindows();

		// Token: 0x06000187 RID: 391
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileVertically();

		// Token: 0x06000188 RID: 392
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TileHorizontally();

		// Token: 0x06000189 RID: 393
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShutdownWindows();

		// Token: 0x0600018A RID: 394
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Suspend();

		// Token: 0x0600018B RID: 395
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EjectPC();

		// Token: 0x0600018C RID: 396
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetTime();

		// Token: 0x0600018D RID: 397
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TrayProperties();

		// Token: 0x0600018E RID: 398
		[DispId(1610743826)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help();

		// Token: 0x0600018F RID: 399
		[DispId(1610743827)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindFiles();

		// Token: 0x06000190 RID: 400
		[DispId(1610743828)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindComputer();

		// Token: 0x06000191 RID: 401
		[DispId(1610743829)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshMenu();

		// Token: 0x06000192 RID: 402
		[DispId(1610743830)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ControlPanelItem([MarshalAs(UnmanagedType.BStr)] [In] string bstrDir);

		// Token: 0x06000193 RID: 403
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int IsRestricted([MarshalAs(UnmanagedType.BStr)] [In] string Group, [MarshalAs(UnmanagedType.BStr)] [In] string Restriction);

		// Token: 0x06000194 RID: 404
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShellExecute([MarshalAs(UnmanagedType.BStr)] [In] string File, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vArgs, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vOperation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vShow);

		// Token: 0x06000195 RID: 405
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FindPrinter([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string Name, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string location, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string model);

		// Token: 0x06000196 RID: 406
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetSystemInformation([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000197 RID: 407
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ServiceStart([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x06000198 RID: 408
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ServiceStop([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName, [MarshalAs(UnmanagedType.Struct)] [In] object Persistent);

		// Token: 0x06000199 RID: 409
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object IsServiceRunning([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x0600019A RID: 410
		[DispId(1610809351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CanStartStopService([MarshalAs(UnmanagedType.BStr)] [In] string ServiceName);

		// Token: 0x0600019B RID: 411
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowBrowserBar([MarshalAs(UnmanagedType.BStr)] [In] string bstrClsid, [MarshalAs(UnmanagedType.Struct)] [In] object bShow);

		// Token: 0x0600019C RID: 412
		[DispId(1610874880)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToRecent([MarshalAs(UnmanagedType.Struct)] [In] object varFile, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string bstrCategory);

		// Token: 0x0600019D RID: 413
		[DispId(1610940416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowsSecurity();

		// Token: 0x0600019E RID: 414
		[DispId(1610940417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleDesktop();

		// Token: 0x0600019F RID: 415
		[DispId(1610940418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ExplorerPolicy([MarshalAs(UnmanagedType.BStr)] [In] string bstrPolicyName);

		// Token: 0x060001A0 RID: 416
		[DispId(1610940419)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GetSetting([In] int lSetting);
	}
}
