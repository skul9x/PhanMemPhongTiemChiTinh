using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200012B RID: 299
	[TypeLibType(4288)]
	[Guid("00020975-0000-0000-C000-000000000046")]
	[DefaultMember("Text")]
	[ComImport]
	public interface Selection
	{
		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06000AF3 RID: 2803
		// (set) Token: 0x06000AF4 RID: 2804
		[DispId(0)]
		[IndexerName("Text")]
		string Text { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06000AF5 RID: 2805
		// (set) Token: 0x06000AF6 RID: 2806
		[DispId(2)]
		Range FormattedText { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06000AF7 RID: 2807
		// (set) Token: 0x06000AF8 RID: 2808
		[DispId(3)]
		int Start { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06000AF9 RID: 2809
		// (set) Token: 0x06000AFA RID: 2810
		[DispId(4)]
		int End { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000AFB RID: 2811
		// (set) Token: 0x06000AFC RID: 2812
		[DispId(5)]
		Font Font { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000AFD RID: 2813
		[DispId(6)]
		WdSelectionType Type { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000AFE RID: 2814
		[DispId(7)]
		WdStoryType StoryType { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06000AFF RID: 2815
		// (set) Token: 0x06000B00 RID: 2816
		[DispId(8)]
		object Style { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06000B01 RID: 2817
		[DispId(50)]
		Tables Tables { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06000B02 RID: 2818
		[DispId(51)]
		Words Words { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000B03 RID: 2819
		[DispId(52)]
		Sentences Sentences { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000B04 RID: 2820
		[DispId(53)]
		Characters Characters { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000B05 RID: 2821
		[DispId(54)]
		Footnotes Footnotes { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000B06 RID: 2822
		[DispId(55)]
		Endnotes Endnotes { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000B07 RID: 2823
		[DispId(56)]
		Comments Comments { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000B08 RID: 2824
		[DispId(57)]
		Cells Cells { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000B09 RID: 2825
		[DispId(58)]
		Sections Sections { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000B0A RID: 2826
		[DispId(59)]
		Paragraphs Paragraphs { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06000B0B RID: 2827
		// (set) Token: 0x06000B0C RID: 2828
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06000B0D RID: 2829
		[DispId(61)]
		Shading Shading { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06000B0E RID: 2830
		[DispId(64)]
		Fields Fields { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06000B0F RID: 2831
		[DispId(65)]
		FormFields FormFields { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06000B10 RID: 2832
		[DispId(66)]
		Frames Frames { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06000B11 RID: 2833
		// (set) Token: 0x06000B12 RID: 2834
		[DispId(1102)]
		ParagraphFormat ParagraphFormat { [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06000B13 RID: 2835
		// (set) Token: 0x06000B14 RID: 2836
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06000B15 RID: 2837
		[DispId(75)]
		Bookmarks Bookmarks { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06000B16 RID: 2838
		[DispId(152)]
		int StoryLength { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06000B17 RID: 2839
		// (set) Token: 0x06000B18 RID: 2840
		[DispId(153)]
		WdLanguageID LanguageID { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06000B19 RID: 2841
		// (set) Token: 0x06000B1A RID: 2842
		[DispId(154)]
		WdLanguageID LanguageIDFarEast { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06000B1B RID: 2843
		// (set) Token: 0x06000B1C RID: 2844
		[DispId(155)]
		WdLanguageID LanguageIDOther { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06000B1D RID: 2845
		[DispId(156)]
		Hyperlinks Hyperlinks { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06000B1E RID: 2846
		[DispId(302)]
		Columns Columns { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06000B1F RID: 2847
		[DispId(303)]
		Rows Rows { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06000B20 RID: 2848
		[DispId(306)]
		HeaderFooter HeaderFooter { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06000B21 RID: 2849
		[DispId(307)]
		bool IsEndOfRowMark { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06000B22 RID: 2850
		[DispId(308)]
		int BookmarkID { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06000B23 RID: 2851
		[DispId(309)]
		int PreviousBookmarkID { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06000B24 RID: 2852
		[DispId(262)]
		Find Find { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06000B25 RID: 2853
		[DispId(400)]
		Range Range { [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06000B26 RID: 2854
		[DispId(401)]
		object Information { [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06000B27 RID: 2855
		// (set) Token: 0x06000B28 RID: 2856
		[DispId(402)]
		WdSelectionFlags Flags { [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06000B29 RID: 2857
		[DispId(403)]
		bool Active { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06000B2A RID: 2858
		// (set) Token: 0x06000B2B RID: 2859
		[DispId(404)]
		bool StartIsActive { [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06000B2C RID: 2860
		[DispId(405)]
		bool IPAtEndOfLine { [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06000B2D RID: 2861
		// (set) Token: 0x06000B2E RID: 2862
		[DispId(406)]
		bool ExtendMode { [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06000B2F RID: 2863
		// (set) Token: 0x06000B30 RID: 2864
		[DispId(407)]
		bool ColumnSelectMode { [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06000B31 RID: 2865
		// (set) Token: 0x06000B32 RID: 2866
		[DispId(410)]
		WdTextOrientation Orientation { [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06000B33 RID: 2867
		[DispId(411)]
		InlineShapes InlineShapes { [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06000B34 RID: 2868
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06000B35 RID: 2869
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06000B36 RID: 2870
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06000B37 RID: 2871
		[DispId(1003)]
		Document Document { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06000B38 RID: 2872
		[DispId(1004)]
		ShapeRange ShapeRange { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000B39 RID: 2873
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000B3A RID: 2874
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetRange([In] int Start, [In] int End);

		// Token: 0x06000B3B RID: 2875
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Collapse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Direction);

		// Token: 0x06000B3C RID: 2876
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBefore([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000B3D RID: 2877
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAfter([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000B3E RID: 2878
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Next([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B3F RID: 2879
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Previous([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B40 RID: 2880
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int StartOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000B41 RID: 2881
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int EndOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000B42 RID: 2882
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B43 RID: 2883
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStart([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B44 RID: 2884
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEnd([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B45 RID: 2885
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B46 RID: 2886
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B47 RID: 2887
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B48 RID: 2888
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B49 RID: 2889
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B4A RID: 2890
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B4B RID: 2891
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000B4C RID: 2892
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000B4D RID: 2893
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x06000B4E RID: 2894
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBreak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type);

		// Token: 0x06000B4F RID: 2895
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Attachment);

		// Token: 0x06000B50 RID: 2896
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InStory([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000B51 RID: 2897
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000B52 RID: 2898
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000B53 RID: 2899
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Expand([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit);

		// Token: 0x06000B54 RID: 2900
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraph();

		// Token: 0x06000B55 RID: 2901
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphAfter();

		// Token: 0x06000B56 RID: 2902
		[TypeLibFunc(64)]
		[DispId(162)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTableOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit);

		// Token: 0x06000B57 RID: 2903
		[TypeLibFunc(64)]
		[DispId(163)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTimeOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth);

		// Token: 0x06000B58 RID: 2904
		[DispId(164)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertSymbol([In] int CharacterNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unicode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bias);

		// Token: 0x06000B59 RID: 2905
		[DispId(165)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition);

		// Token: 0x06000B5A RID: 2906
		[DispId(166)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaption([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position);

		// Token: 0x06000B5B RID: 2907
		[DispId(167)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyAsPicture();

		// Token: 0x06000B5C RID: 2908
		[TypeLibFunc(64)]
		[DispId(168)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x06000B5D RID: 2909
		[DispId(169)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortAscending();

		// Token: 0x06000B5E RID: 2910
		[DispId(170)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortDescending();

		// Token: 0x06000B5F RID: 2911
		[DispId(171)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsEqual([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000B60 RID: 2912
		[DispId(172)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float Calculate();

		// Token: 0x06000B61 RID: 2913
		[DispId(173)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x06000B62 RID: 2914
		[DispId(174)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToNext([In] WdGoToItem What);

		// Token: 0x06000B63 RID: 2915
		[DispId(175)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToPrevious([In] WdGoToItem What);

		// Token: 0x06000B64 RID: 2916
		[DispId(176)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Placement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DataType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel);

		// Token: 0x06000B65 RID: 2917
		[DispId(177)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field PreviousField();

		// Token: 0x06000B66 RID: 2918
		[DispId(178)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field NextField();

		// Token: 0x06000B67 RID: 2919
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphBefore();

		// Token: 0x06000B68 RID: 2920
		[DispId(214)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCells([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShiftCells);

		// Token: 0x06000B69 RID: 2921
		[DispId(300)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Extend([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Character);

		// Token: 0x06000B6A RID: 2922
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink();

		// Token: 0x06000B6B RID: 2923
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveLeft([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000B6C RID: 2924
		[DispId(501)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveRight([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000B6D RID: 2925
		[DispId(502)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveUp([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000B6E RID: 2926
		[DispId(503)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveDown([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000B6F RID: 2927
		[DispId(504)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int HomeKey([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000B70 RID: 2928
		[DispId(505)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int EndKey([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000B71 RID: 2929
		[DispId(506)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EscapeKey();

		// Token: 0x06000B72 RID: 2930
		[DispId(507)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TypeText([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000B73 RID: 2931
		[DispId(509)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyFormat();

		// Token: 0x06000B74 RID: 2932
		[DispId(510)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteFormat();

		// Token: 0x06000B75 RID: 2933
		[DispId(512)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TypeParagraph();

		// Token: 0x06000B76 RID: 2934
		[DispId(513)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TypeBackspace();

		// Token: 0x06000B77 RID: 2935
		[DispId(514)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextSubdocument();

		// Token: 0x06000B78 RID: 2936
		[DispId(515)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PreviousSubdocument();

		// Token: 0x06000B79 RID: 2937
		[DispId(516)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectColumn();

		// Token: 0x06000B7A RID: 2938
		[DispId(517)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentFont();

		// Token: 0x06000B7B RID: 2939
		[DispId(518)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentAlignment();

		// Token: 0x06000B7C RID: 2940
		[DispId(519)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentSpacing();

		// Token: 0x06000B7D RID: 2941
		[DispId(520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentIndent();

		// Token: 0x06000B7E RID: 2942
		[DispId(521)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentTabs();

		// Token: 0x06000B7F RID: 2943
		[DispId(522)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentColor();

		// Token: 0x06000B80 RID: 2944
		[DispId(523)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateTextbox();

		// Token: 0x06000B81 RID: 2945
		[DispId(524)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WholeStory();

		// Token: 0x06000B82 RID: 2946
		[DispId(525)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectRow();

		// Token: 0x06000B83 RID: 2947
		[DispId(526)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SplitTable();

		// Token: 0x06000B84 RID: 2948
		[DispId(528)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertRows([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows);

		// Token: 0x06000B85 RID: 2949
		[DispId(529)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertColumns();

		// Token: 0x06000B86 RID: 2950
		[DispId(530)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertFormula([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Formula, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberFormat);

		// Token: 0x06000B87 RID: 2951
		[DispId(531)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Revision NextRevision([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap);

		// Token: 0x06000B88 RID: 2952
		[DispId(532)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Revision PreviousRevision([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap);

		// Token: 0x06000B89 RID: 2953
		[DispId(533)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAsNestedTable();

		// Token: 0x06000B8A RID: 2954
		[DispId(534)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoTextEntry CreateAutoTextEntry([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string StyleName);

		// Token: 0x06000B8B RID: 2955
		[DispId(535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DetectLanguage();

		// Token: 0x06000B8C RID: 2956
		[DispId(536)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCell();

		// Token: 0x06000B8D RID: 2957
		[DispId(537)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertRowsBelow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows);

		// Token: 0x06000B8E RID: 2958
		[DispId(538)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertColumnsRight();

		// Token: 0x06000B8F RID: 2959
		[DispId(539)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertRowsAbove([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows);

		// Token: 0x06000B90 RID: 2960
		[DispId(600)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RtlRun();

		// Token: 0x06000B91 RID: 2961
		[DispId(601)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LtrRun();

		// Token: 0x06000B92 RID: 2962
		[DispId(602)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BoldRun();

		// Token: 0x06000B93 RID: 2963
		[DispId(603)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ItalicRun();

		// Token: 0x06000B94 RID: 2964
		[DispId(605)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RtlPara();

		// Token: 0x06000B95 RID: 2965
		[DispId(606)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LtrPara();

		// Token: 0x06000B96 RID: 2966
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTime([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateLanguage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CalendarType);

		// Token: 0x06000B97 RID: 2967
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x06000B98 RID: 2968
		[DispId(457)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTable([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFitBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultTableBehavior);

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06000B99 RID: 2969
		// (set) Token: 0x06000B9A RID: 2970
		[DispId(1005)]
		int NoProofing { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06000B9B RID: 2971
		[DispId(1006)]
		Tables TopLevelTables { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06000B9C RID: 2972
		// (set) Token: 0x06000B9D RID: 2973
		[DispId(1007)]
		bool LanguageDetected { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06000B9E RID: 2974
		// (set) Token: 0x06000B9F RID: 2975
		[DispId(1008)]
		float FitTextWidth { [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
