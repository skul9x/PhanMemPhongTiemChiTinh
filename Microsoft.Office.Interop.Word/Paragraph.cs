using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E0 RID: 224
	[Guid("00020957-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Range")]
	[ComImport]
	public interface Paragraph
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000604 RID: 1540
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000605 RID: 1541
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000606 RID: 1542
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000607 RID: 1543
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000608 RID: 1544
		// (set) Token: 0x06000609 RID: 1545
		[DispId(1102)]
		ParagraphFormat Format { [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600060A RID: 1546
		// (set) Token: 0x0600060B RID: 1547
		[DispId(1103)]
		TabStops TabStops { [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600060C RID: 1548
		// (set) Token: 0x0600060D RID: 1549
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600060E RID: 1550
		[DispId(13)]
		DropCap DropCap { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600060F RID: 1551
		// (set) Token: 0x06000610 RID: 1552
		[DispId(100)]
		object Style { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000611 RID: 1553
		// (set) Token: 0x06000612 RID: 1554
		[DispId(101)]
		WdParagraphAlignment Alignment { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000613 RID: 1555
		// (set) Token: 0x06000614 RID: 1556
		[DispId(102)]
		int KeepTogether { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000615 RID: 1557
		// (set) Token: 0x06000616 RID: 1558
		[DispId(103)]
		int KeepWithNext { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000617 RID: 1559
		// (set) Token: 0x06000618 RID: 1560
		[DispId(104)]
		int PageBreakBefore { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000619 RID: 1561
		// (set) Token: 0x0600061A RID: 1562
		[DispId(105)]
		int NoLineNumber { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600061B RID: 1563
		// (set) Token: 0x0600061C RID: 1564
		[DispId(106)]
		float RightIndent { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600061D RID: 1565
		// (set) Token: 0x0600061E RID: 1566
		[DispId(107)]
		float LeftIndent { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600061F RID: 1567
		// (set) Token: 0x06000620 RID: 1568
		[DispId(108)]
		float FirstLineIndent { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000621 RID: 1569
		// (set) Token: 0x06000622 RID: 1570
		[DispId(109)]
		float LineSpacing { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000623 RID: 1571
		// (set) Token: 0x06000624 RID: 1572
		[DispId(110)]
		WdLineSpacing LineSpacingRule { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000625 RID: 1573
		// (set) Token: 0x06000626 RID: 1574
		[DispId(111)]
		float SpaceBefore { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000627 RID: 1575
		// (set) Token: 0x06000628 RID: 1576
		[DispId(112)]
		float SpaceAfter { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000629 RID: 1577
		// (set) Token: 0x0600062A RID: 1578
		[DispId(113)]
		int Hyphenation { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600062B RID: 1579
		// (set) Token: 0x0600062C RID: 1580
		[DispId(114)]
		int WidowControl { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x0600062D RID: 1581
		[DispId(116)]
		Shading Shading { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x0600062E RID: 1582
		// (set) Token: 0x0600062F RID: 1583
		[DispId(117)]
		int FarEastLineBreakControl { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000630 RID: 1584
		// (set) Token: 0x06000631 RID: 1585
		[DispId(118)]
		int WordWrap { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000632 RID: 1586
		// (set) Token: 0x06000633 RID: 1587
		[DispId(119)]
		int HangingPunctuation { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000634 RID: 1588
		// (set) Token: 0x06000635 RID: 1589
		[DispId(120)]
		int HalfWidthPunctuationOnTopOfLine { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000636 RID: 1590
		// (set) Token: 0x06000637 RID: 1591
		[DispId(121)]
		int AddSpaceBetweenFarEastAndAlpha { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000638 RID: 1592
		// (set) Token: 0x06000639 RID: 1593
		[DispId(122)]
		int AddSpaceBetweenFarEastAndDigit { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x0600063A RID: 1594
		// (set) Token: 0x0600063B RID: 1595
		[DispId(123)]
		WdBaselineAlignment BaseLineAlignment { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x0600063C RID: 1596
		// (set) Token: 0x0600063D RID: 1597
		[DispId(124)]
		int AutoAdjustRightIndent { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x0600063E RID: 1598
		// (set) Token: 0x0600063F RID: 1599
		[DispId(125)]
		int DisableLineHeightGrid { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000640 RID: 1600
		// (set) Token: 0x06000641 RID: 1601
		[DispId(202)]
		WdOutlineLevel OutlineLevel { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000642 RID: 1602
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CloseUp();

		// Token: 0x06000643 RID: 1603
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenUp();

		// Token: 0x06000644 RID: 1604
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenOrCloseUp();

		// Token: 0x06000645 RID: 1605
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabHangingIndent([In] short Count);

		// Token: 0x06000646 RID: 1606
		[DispId(306)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabIndent([In] short Count);

		// Token: 0x06000647 RID: 1607
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06000648 RID: 1608
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space1();

		// Token: 0x06000649 RID: 1609
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space15();

		// Token: 0x0600064A RID: 1610
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space2();

		// Token: 0x0600064B RID: 1611
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentCharWidth([In] short Count);

		// Token: 0x0600064C RID: 1612
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentFirstLineCharWidth([In] short Count);

		// Token: 0x0600064D RID: 1613
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Paragraph Next([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600064E RID: 1614
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Paragraph Previous([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600064F RID: 1615
		[DispId(326)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OutlinePromote();

		// Token: 0x06000650 RID: 1616
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OutlineDemote();

		// Token: 0x06000651 RID: 1617
		[DispId(328)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OutlineDemoteToBody();

		// Token: 0x06000652 RID: 1618
		[DispId(333)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Indent();

		// Token: 0x06000653 RID: 1619
		[DispId(334)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Outdent();

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000654 RID: 1620
		// (set) Token: 0x06000655 RID: 1621
		[DispId(126)]
		float CharacterUnitRightIndent { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000656 RID: 1622
		// (set) Token: 0x06000657 RID: 1623
		[DispId(127)]
		float CharacterUnitLeftIndent { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000658 RID: 1624
		// (set) Token: 0x06000659 RID: 1625
		[DispId(128)]
		float CharacterUnitFirstLineIndent { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600065A RID: 1626
		// (set) Token: 0x0600065B RID: 1627
		[DispId(129)]
		float LineUnitBefore { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600065C RID: 1628
		// (set) Token: 0x0600065D RID: 1629
		[DispId(130)]
		float LineUnitAfter { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x0600065E RID: 1630
		// (set) Token: 0x0600065F RID: 1631
		[DispId(203)]
		WdReadingOrder ReadingOrder { [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000660 RID: 1632
		// (set) Token: 0x06000661 RID: 1633
		[DispId(204)]
		string ID { [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000662 RID: 1634
		// (set) Token: 0x06000663 RID: 1635
		[DispId(132)]
		int SpaceBeforeAuto { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000664 RID: 1636
		// (set) Token: 0x06000665 RID: 1637
		[DispId(133)]
		int SpaceAfterAuto { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000666 RID: 1638
		[DispId(134)]
		bool IsStyleSeparator { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000667 RID: 1639
		[DispId(335)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectNumber();

		// Token: 0x06000668 RID: 1640
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListAdvanceTo([In] short Level1 = 0, [In] short Level2 = 0, [In] short Level3 = 0, [In] short Level4 = 0, [In] short Level5 = 0, [In] short Level6 = 0, [In] short Level7 = 0, [In] short Level8 = 0, [In] short Level9 = 0);

		// Token: 0x06000669 RID: 1641
		[DispId(337)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetAdvanceTo();

		// Token: 0x0600066A RID: 1642
		[DispId(338)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SeparateList();

		// Token: 0x0600066B RID: 1643
		[DispId(339)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void JoinList();

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600066C RID: 1644
		// (set) Token: 0x0600066D RID: 1645
		[DispId(135)]
		int MirrorIndents { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600066E RID: 1646
		// (set) Token: 0x0600066F RID: 1647
		[DispId(136)]
		WdTextboxTightWrap TextboxTightWrap { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000670 RID: 1648
		[DispId(137)]
		short ListNumberOriginal { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000671 RID: 1649
		[DispId(138)]
		int ParaID { [TypeLibFunc(64)] [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000672 RID: 1650
		[DispId(140)]
		int TextID { [DispId(140)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
