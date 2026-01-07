using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000E5 RID: 229
	[TypeLibType(4304)]
	[Guid("00020952-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Font
	{
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060005A2 RID: 1442
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060005A3 RID: 1443
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060005A4 RID: 1444
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060005A5 RID: 1445
		[DispId(10)]
		Font Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060005A6 RID: 1446
		// (set) Token: 0x060005A7 RID: 1447
		[DispId(130)]
		int Bold { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060005A8 RID: 1448
		// (set) Token: 0x060005A9 RID: 1449
		[DispId(131)]
		int Italic { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060005AA RID: 1450
		// (set) Token: 0x060005AB RID: 1451
		[DispId(132)]
		int Hidden { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060005AC RID: 1452
		// (set) Token: 0x060005AD RID: 1453
		[DispId(133)]
		int SmallCaps { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060005AE RID: 1454
		// (set) Token: 0x060005AF RID: 1455
		[DispId(134)]
		int AllCaps { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060005B0 RID: 1456
		// (set) Token: 0x060005B1 RID: 1457
		[DispId(135)]
		int StrikeThrough { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060005B2 RID: 1458
		// (set) Token: 0x060005B3 RID: 1459
		[DispId(136)]
		int DoubleStrikeThrough { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060005B4 RID: 1460
		// (set) Token: 0x060005B5 RID: 1461
		[DispId(137)]
		WdColorIndex ColorIndex { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060005B6 RID: 1462
		// (set) Token: 0x060005B7 RID: 1463
		[DispId(138)]
		int Subscript { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060005B8 RID: 1464
		// (set) Token: 0x060005B9 RID: 1465
		[DispId(139)]
		int Superscript { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060005BA RID: 1466
		// (set) Token: 0x060005BB RID: 1467
		[DispId(140)]
		WdUnderline Underline { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060005BC RID: 1468
		// (set) Token: 0x060005BD RID: 1469
		[DispId(141)]
		float Size { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060005BE RID: 1470
		// (set) Token: 0x060005BF RID: 1471
		[DispId(142)]
		string Name { [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060005C0 RID: 1472
		// (set) Token: 0x060005C1 RID: 1473
		[DispId(143)]
		int Position { [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060005C2 RID: 1474
		// (set) Token: 0x060005C3 RID: 1475
		[DispId(144)]
		float Spacing { [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060005C4 RID: 1476
		// (set) Token: 0x060005C5 RID: 1477
		[DispId(145)]
		int Scaling { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060005C6 RID: 1478
		// (set) Token: 0x060005C7 RID: 1479
		[DispId(146)]
		int Shadow { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060005C8 RID: 1480
		// (set) Token: 0x060005C9 RID: 1481
		[DispId(147)]
		int Outline { [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060005CA RID: 1482
		// (set) Token: 0x060005CB RID: 1483
		[DispId(148)]
		int Emboss { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060005CC RID: 1484
		// (set) Token: 0x060005CD RID: 1485
		[DispId(149)]
		float Kerning { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060005CE RID: 1486
		// (set) Token: 0x060005CF RID: 1487
		[DispId(150)]
		int Engrave { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060005D0 RID: 1488
		// (set) Token: 0x060005D1 RID: 1489
		[DispId(151)]
		WdAnimation Animation { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060005D2 RID: 1490
		// (set) Token: 0x060005D3 RID: 1491
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060005D4 RID: 1492
		[DispId(153)]
		Shading Shading { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060005D5 RID: 1493
		// (set) Token: 0x060005D6 RID: 1494
		[DispId(154)]
		WdEmphasisMark EmphasisMark { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060005D7 RID: 1495
		// (set) Token: 0x060005D8 RID: 1496
		[DispId(155)]
		bool DisableCharacterSpaceGrid { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060005D9 RID: 1497
		// (set) Token: 0x060005DA RID: 1498
		[DispId(156)]
		string NameFarEast { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060005DB RID: 1499
		// (set) Token: 0x060005DC RID: 1500
		[DispId(157)]
		string NameAscii { [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060005DD RID: 1501
		// (set) Token: 0x060005DE RID: 1502
		[DispId(158)]
		string NameOther { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060005DF RID: 1503
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grow();

		// Token: 0x060005E0 RID: 1504
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink();

		// Token: 0x060005E1 RID: 1505
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x060005E2 RID: 1506
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAsTemplateDefault();

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060005E3 RID: 1507
		// (set) Token: 0x060005E4 RID: 1508
		[DispId(159)]
		WdColor Color { [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060005E5 RID: 1509
		// (set) Token: 0x060005E6 RID: 1510
		[DispId(160)]
		int BoldBi { [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060005E7 RID: 1511
		// (set) Token: 0x060005E8 RID: 1512
		[DispId(161)]
		int ItalicBi { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060005E9 RID: 1513
		// (set) Token: 0x060005EA RID: 1514
		[DispId(162)]
		float SizeBi { [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060005EB RID: 1515
		// (set) Token: 0x060005EC RID: 1516
		[DispId(163)]
		string NameBi { [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060005ED RID: 1517
		// (set) Token: 0x060005EE RID: 1518
		[DispId(164)]
		WdColorIndex ColorIndexBi { [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060005EF RID: 1519
		// (set) Token: 0x060005F0 RID: 1520
		[DispId(165)]
		WdColor DiacriticColor { [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060005F1 RID: 1521
		// (set) Token: 0x060005F2 RID: 1522
		[DispId(166)]
		WdColor UnderlineColor { [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
