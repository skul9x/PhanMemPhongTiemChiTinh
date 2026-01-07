using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200011D RID: 285
	[DefaultMember("DefaultSize")]
	[Guid("00020918-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Envelope
	{
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060009DA RID: 2522
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060009DB RID: 2523
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060009DC RID: 2524
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060009DD RID: 2525
		[DispId(1)]
		Range Address { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060009DE RID: 2526
		[DispId(2)]
		Range ReturnAddress { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060009DF RID: 2527
		// (set) Token: 0x060009E0 RID: 2528
		[DispId(4)]
		bool DefaultPrintBarCode { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060009E1 RID: 2529
		// (set) Token: 0x060009E2 RID: 2530
		[DispId(5)]
		bool DefaultPrintFIMA { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060009E3 RID: 2531
		// (set) Token: 0x060009E4 RID: 2532
		[DispId(6)]
		float DefaultHeight { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060009E5 RID: 2533
		// (set) Token: 0x060009E6 RID: 2534
		[DispId(7)]
		float DefaultWidth { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060009E7 RID: 2535
		// (set) Token: 0x060009E8 RID: 2536
		[DispId(0)]
		[IndexerName("DefaultSize")]
		string DefaultSize { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060009E9 RID: 2537
		// (set) Token: 0x060009EA RID: 2538
		[DispId(9)]
		bool DefaultOmitReturnAddress { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060009EB RID: 2539
		// (set) Token: 0x060009EC RID: 2540
		[DispId(12)]
		WdPaperTray FeedSource { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060009ED RID: 2541
		// (set) Token: 0x060009EE RID: 2542
		[DispId(13)]
		float AddressFromLeft { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060009EF RID: 2543
		// (set) Token: 0x060009F0 RID: 2544
		[DispId(14)]
		float AddressFromTop { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060009F1 RID: 2545
		// (set) Token: 0x060009F2 RID: 2546
		[DispId(15)]
		float ReturnAddressFromLeft { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060009F3 RID: 2547
		// (set) Token: 0x060009F4 RID: 2548
		[DispId(16)]
		float ReturnAddressFromTop { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060009F5 RID: 2549
		[DispId(17)]
		Style AddressStyle { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060009F6 RID: 2550
		[DispId(18)]
		Style ReturnAddressStyle { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060009F7 RID: 2551
		// (set) Token: 0x060009F8 RID: 2552
		[DispId(19)]
		WdEnvelopeOrientation DefaultOrientation { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060009F9 RID: 2553
		// (set) Token: 0x060009FA RID: 2554
		[DispId(20)]
		bool DefaultFaceUp { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009FB RID: 2555
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation);

		// Token: 0x060009FC RID: 2556
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation);

		// Token: 0x060009FD RID: 2557
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateDocument();
	}
}
