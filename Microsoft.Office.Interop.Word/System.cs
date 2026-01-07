using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000101 RID: 257
	[Guid("00020935-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface System
	{
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000998 RID: 2456
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000999 RID: 2457
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x0600099A RID: 2458
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x0600099B RID: 2459
		[DispId(1)]
		string OperatingSystem { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x0600099C RID: 2460
		[DispId(2)]
		string ProcessorType { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600099D RID: 2461
		[DispId(3)]
		string Version { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x0600099E RID: 2462
		[DispId(4)]
		int FreeDiskSpace { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x0600099F RID: 2463
		[DispId(5)]
		WdCountry Country { [DispId(5)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060009A0 RID: 2464
		[DispId(6)]
		string LanguageDesignation { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060009A1 RID: 2465
		[DispId(7)]
		int HorizontalResolution { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060009A2 RID: 2466
		[DispId(8)]
		int VerticalResolution { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060009A3 RID: 2467
		// (set) Token: 0x060009A4 RID: 2468
		[DispId(9)]
		string ProfileString { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060009A5 RID: 2469
		// (set) Token: 0x060009A6 RID: 2470
		[DispId(10)]
		string PrivateProfileString { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060009A7 RID: 2471
		[DispId(11)]
		bool MathCoprocessorInstalled { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060009A8 RID: 2472
		[DispId(12)]
		string ComputerType { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060009A9 RID: 2473
		[DispId(14)]
		string MacintoshName { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060009AA RID: 2474
		[DispId(15)]
		bool QuickDrawInstalled { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060009AB RID: 2475
		// (set) Token: 0x060009AC RID: 2476
		[DispId(16)]
		WdCursorType Cursor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009AD RID: 2477
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MSInfo();

		// Token: 0x060009AE RID: 2478
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Connect([MarshalAs(UnmanagedType.BStr)] [In] string Path, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Drive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060009AF RID: 2479
		[DispId(103)]
		WdCountry CountryRegion { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
