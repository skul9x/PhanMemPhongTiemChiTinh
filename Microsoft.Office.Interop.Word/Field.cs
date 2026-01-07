using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000106 RID: 262
	[Guid("0002092F-0000-0000-C000-000000000046")]
	[DefaultMember("Code")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Field
	{
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060009F8 RID: 2552
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060009F9 RID: 2553
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060009FA RID: 2554
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060009FB RID: 2555
		// (set) Token: 0x060009FC RID: 2556
		[DispId(0)]
		[IndexerName("Code")]
		Range Code { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060009FD RID: 2557
		[DispId(1)]
		WdFieldType Type { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060009FE RID: 2558
		// (set) Token: 0x060009FF RID: 2559
		[DispId(2)]
		bool Locked { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000A00 RID: 2560
		[DispId(3)]
		WdFieldKind Kind { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000A01 RID: 2561
		// (set) Token: 0x06000A02 RID: 2562
		[DispId(4)]
		Range Result { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000A03 RID: 2563
		// (set) Token: 0x06000A04 RID: 2564
		[DispId(5)]
		string Data { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000A05 RID: 2565
		[DispId(6)]
		Field Next { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000A06 RID: 2566
		[DispId(7)]
		Field Previous { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000A07 RID: 2567
		[DispId(8)]
		int Index { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000A08 RID: 2568
		// (set) Token: 0x06000A09 RID: 2569
		[DispId(9)]
		bool ShowCodes { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000A0A RID: 2570
		[DispId(10)]
		LinkFormat LinkFormat { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000A0B RID: 2571
		[DispId(11)]
		OLEFormat OLEFormat { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000A0C RID: 2572
		[DispId(12)]
		InlineShape InlineShape { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000A0D RID: 2573
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000A0E RID: 2574
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Update();

		// Token: 0x06000A0F RID: 2575
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x06000A10 RID: 2576
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateSource();

		// Token: 0x06000A11 RID: 2577
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoClick();

		// Token: 0x06000A12 RID: 2578
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000A13 RID: 2579
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000A14 RID: 2580
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
