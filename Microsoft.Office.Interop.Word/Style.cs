using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000109 RID: 265
	[Guid("0002092C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("NameLocal")]
	[ComImport]
	public interface Style
	{
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000A23 RID: 2595
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000A24 RID: 2596
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000A25 RID: 2597
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000A26 RID: 2598
		// (set) Token: 0x06000A27 RID: 2599
		[DispId(0)]
		[IndexerName("NameLocal")]
		string NameLocal { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000A28 RID: 2600
		// (set) Token: 0x06000A29 RID: 2601
		[DispId(1)]
		object BaseStyle { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000A2A RID: 2602
		[DispId(2)]
		string Description { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000A2B RID: 2603
		[DispId(3)]
		WdStyleType Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000A2C RID: 2604
		[DispId(4)]
		bool BuiltIn { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000A2D RID: 2605
		// (set) Token: 0x06000A2E RID: 2606
		[DispId(5)]
		object NextParagraphStyle { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000A2F RID: 2607
		[DispId(6)]
		bool InUse { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000A30 RID: 2608
		[DispId(7)]
		Shading Shading { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000A31 RID: 2609
		// (set) Token: 0x06000A32 RID: 2610
		[DispId(8)]
		Borders Borders { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000A33 RID: 2611
		// (set) Token: 0x06000A34 RID: 2612
		[DispId(9)]
		ParagraphFormat ParagraphFormat { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000A35 RID: 2613
		// (set) Token: 0x06000A36 RID: 2614
		[DispId(10)]
		Font Font { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000A37 RID: 2615
		[DispId(11)]
		Frame Frame { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000A38 RID: 2616
		// (set) Token: 0x06000A39 RID: 2617
		[DispId(12)]
		WdLanguageID LanguageID { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000A3A RID: 2618
		// (set) Token: 0x06000A3B RID: 2619
		[DispId(13)]
		bool AutomaticallyUpdate { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000A3C RID: 2620
		[DispId(14)]
		ListTemplate ListTemplate { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000A3D RID: 2621
		[DispId(15)]
		int ListLevelNumber { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000A3E RID: 2622
		// (set) Token: 0x06000A3F RID: 2623
		[DispId(16)]
		WdLanguageID LanguageIDFarEast { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000A40 RID: 2624
		// (set) Token: 0x06000A41 RID: 2625
		[DispId(17)]
		bool Hidden { [DispId(17)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A42 RID: 2626
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000A43 RID: 2627
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LinkToListTemplate([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ListLevelNumber);

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000A44 RID: 2628
		// (set) Token: 0x06000A45 RID: 2629
		[DispId(18)]
		int NoProofing { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000A46 RID: 2630
		// (set) Token: 0x06000A47 RID: 2631
		[DispId(104)]
		object LinkStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000A48 RID: 2632
		// (set) Token: 0x06000A49 RID: 2633
		[DispId(19)]
		bool Visibility { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000A4A RID: 2634
		// (set) Token: 0x06000A4B RID: 2635
		[DispId(20)]
		bool NoSpaceBetweenParagraphsOfSameStyle { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000A4C RID: 2636
		[DispId(21)]
		TableStyle Table { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000A4D RID: 2637
		// (set) Token: 0x06000A4E RID: 2638
		[DispId(22)]
		bool Locked { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000A4F RID: 2639
		// (set) Token: 0x06000A50 RID: 2640
		[DispId(23)]
		int Priority { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000A51 RID: 2641
		// (set) Token: 0x06000A52 RID: 2642
		[DispId(24)]
		bool UnhideWhenUsed { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000A53 RID: 2643
		// (set) Token: 0x06000A54 RID: 2644
		[DispId(25)]
		bool QuickStyle { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000A55 RID: 2645
		[DispId(26)]
		bool Linked { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
