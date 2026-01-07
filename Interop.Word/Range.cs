using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x020000D6 RID: 214
	[DefaultMember("Text")]
	[Guid("0002095E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Range
	{
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000315 RID: 789
		// (set) Token: 0x06000316 RID: 790
		[DispId(0)]
		[IndexerName("Text")]
		string Text { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000317 RID: 791
		// (set) Token: 0x06000318 RID: 792
		[DispId(2)]
		Range FormattedText { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000319 RID: 793
		// (set) Token: 0x0600031A RID: 794
		[DispId(3)]
		int Start { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600031B RID: 795
		// (set) Token: 0x0600031C RID: 796
		[DispId(4)]
		int End { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600031D RID: 797
		// (set) Token: 0x0600031E RID: 798
		[DispId(5)]
		Font Font { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600031F RID: 799
		[DispId(6)]
		Range Duplicate { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000320 RID: 800
		[DispId(7)]
		WdStoryType StoryType { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000321 RID: 801
		[DispId(50)]
		Tables Tables { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000322 RID: 802
		[DispId(51)]
		Words Words { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000323 RID: 803
		[DispId(52)]
		Sentences Sentences { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000324 RID: 804
		[DispId(53)]
		Characters Characters { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000325 RID: 805
		[DispId(54)]
		Footnotes Footnotes { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000326 RID: 806
		[DispId(55)]
		Endnotes Endnotes { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000327 RID: 807
		[DispId(56)]
		Comments Comments { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000328 RID: 808
		[DispId(57)]
		Cells Cells { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000329 RID: 809
		[DispId(58)]
		Sections Sections { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600032A RID: 810
		[DispId(59)]
		Paragraphs Paragraphs { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600032B RID: 811
		// (set) Token: 0x0600032C RID: 812
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600032D RID: 813
		[DispId(61)]
		Shading Shading { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600032E RID: 814
		// (set) Token: 0x0600032F RID: 815
		[DispId(62)]
		TextRetrievalMode TextRetrievalMode { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000330 RID: 816
		[DispId(64)]
		Fields Fields { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000331 RID: 817
		[DispId(65)]
		FormFields FormFields { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000332 RID: 818
		[DispId(66)]
		Frames Frames { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000333 RID: 819
		// (set) Token: 0x06000334 RID: 820
		[DispId(1102)]
		ParagraphFormat ParagraphFormat { [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000335 RID: 821
		[DispId(68)]
		ListFormat ListFormat { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000336 RID: 822
		[DispId(75)]
		Bookmarks Bookmarks { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000337 RID: 823
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000338 RID: 824
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000339 RID: 825
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600033A RID: 826
		// (set) Token: 0x0600033B RID: 827
		[DispId(130)]
		int Bold { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600033C RID: 828
		// (set) Token: 0x0600033D RID: 829
		[DispId(131)]
		int Italic { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600033E RID: 830
		// (set) Token: 0x0600033F RID: 831
		[DispId(139)]
		WdUnderline Underline { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000340 RID: 832
		// (set) Token: 0x06000341 RID: 833
		[DispId(140)]
		WdEmphasisMark EmphasisMark { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000342 RID: 834
		// (set) Token: 0x06000343 RID: 835
		[DispId(141)]
		bool DisableCharacterSpaceGrid { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000344 RID: 836
		[DispId(150)]
		Revisions Revisions { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000345 RID: 837
		// (set) Token: 0x06000346 RID: 838
		[DispId(151)]
		object Style { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000347 RID: 839
		[DispId(152)]
		int StoryLength { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000348 RID: 840
		// (set) Token: 0x06000349 RID: 841
		[DispId(153)]
		WdLanguageID LanguageID { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600034A RID: 842
		[DispId(155)]
		SynonymInfo SynonymInfo { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600034B RID: 843
		[DispId(156)]
		Hyperlinks Hyperlinks { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600034C RID: 844
		[DispId(157)]
		ListParagraphs ListParagraphs { [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600034D RID: 845
		[DispId(159)]
		Subdocuments Subdocuments { [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600034E RID: 846
		// (set) Token: 0x0600034F RID: 847
		[DispId(260)]
		bool GrammarChecked { [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000350 RID: 848
		// (set) Token: 0x06000351 RID: 849
		[DispId(261)]
		bool SpellingChecked { [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000352 RID: 850
		// (set) Token: 0x06000353 RID: 851
		[DispId(301)]
		WdColorIndex HighlightColorIndex { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000354 RID: 852
		[DispId(302)]
		Columns Columns { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000355 RID: 853
		[DispId(303)]
		Rows Rows { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000356 RID: 854
		[DispId(304)]
		int CanEdit { [DispId(304)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000357 RID: 855
		[DispId(305)]
		int CanPaste { [TypeLibFunc(64)] [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000358 RID: 856
		[DispId(307)]
		bool IsEndOfRowMark { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000359 RID: 857
		[DispId(308)]
		int BookmarkID { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600035A RID: 858
		[DispId(309)]
		int PreviousBookmarkID { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600035B RID: 859
		[DispId(262)]
		Find Find { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600035C RID: 860
		// (set) Token: 0x0600035D RID: 861
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600035E RID: 862
		[DispId(311)]
		ShapeRange ShapeRange { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600035F RID: 863
		// (set) Token: 0x06000360 RID: 864
		[DispId(312)]
		WdCharacterCase Case { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000361 RID: 865
		[DispId(313)]
		object Information { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000362 RID: 866
		[DispId(314)]
		ReadabilityStatistics ReadabilityStatistics { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000363 RID: 867
		[DispId(315)]
		ProofreadingErrors GrammaticalErrors { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000364 RID: 868
		[DispId(316)]
		ProofreadingErrors SpellingErrors { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000365 RID: 869
		// (set) Token: 0x06000366 RID: 870
		[DispId(317)]
		WdTextOrientation Orientation { [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000367 RID: 871
		[DispId(319)]
		InlineShapes InlineShapes { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000368 RID: 872
		[DispId(320)]
		Range NextStoryRange { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000369 RID: 873
		// (set) Token: 0x0600036A RID: 874
		[DispId(321)]
		WdLanguageID LanguageIDFarEast { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600036B RID: 875
		// (set) Token: 0x0600036C RID: 876
		[DispId(322)]
		WdLanguageID LanguageIDOther { [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600036D RID: 877
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x0600036E RID: 878
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetRange([In] int Start, [In] int End);

		// Token: 0x0600036F RID: 879
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Collapse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Direction);

		// Token: 0x06000370 RID: 880
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBefore([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000371 RID: 881
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAfter([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000372 RID: 882
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Next([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000373 RID: 883
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Previous([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000374 RID: 884
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int StartOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000375 RID: 885
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int EndOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000376 RID: 886
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000377 RID: 887
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStart([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000378 RID: 888
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEnd([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000379 RID: 889
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600037A RID: 890
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600037B RID: 891
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600037C RID: 892
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600037D RID: 893
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600037E RID: 894
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600037F RID: 895
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000380 RID: 896
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000381 RID: 897
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x06000382 RID: 898
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBreak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type);

		// Token: 0x06000383 RID: 899
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Attachment);

		// Token: 0x06000384 RID: 900
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InStory([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000385 RID: 901
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000386 RID: 902
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000387 RID: 903
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WholeStory();

		// Token: 0x06000388 RID: 904
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Expand([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit);

		// Token: 0x06000389 RID: 905
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraph();

		// Token: 0x0600038A RID: 906
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphAfter();

		// Token: 0x0600038B RID: 907
		[TypeLibFunc(64)]
		[DispId(162)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTableOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit);

		// Token: 0x0600038C RID: 908
		[DispId(163)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTimeOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth);

		// Token: 0x0600038D RID: 909
		[DispId(164)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertSymbol([In] int CharacterNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unicode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bias);

		// Token: 0x0600038E RID: 910
		[DispId(165)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition);

		// Token: 0x0600038F RID: 911
		[DispId(166)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaption([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position);

		// Token: 0x06000390 RID: 912
		[DispId(167)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyAsPicture();

		// Token: 0x06000391 RID: 913
		[TypeLibFunc(64)]
		[DispId(168)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x06000392 RID: 914
		[DispId(169)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortAscending();

		// Token: 0x06000393 RID: 915
		[DispId(170)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortDescending();

		// Token: 0x06000394 RID: 916
		[DispId(171)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsEqual([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000395 RID: 917
		[DispId(172)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float Calculate();

		// Token: 0x06000396 RID: 918
		[DispId(173)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x06000397 RID: 919
		[DispId(174)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToNext([In] WdGoToItem What);

		// Token: 0x06000398 RID: 920
		[DispId(175)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToPrevious([In] WdGoToItem What);

		// Token: 0x06000399 RID: 921
		[DispId(176)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Placement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DataType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel);

		// Token: 0x0600039A RID: 922
		[DispId(177)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LookupNameProperties();

		// Token: 0x0600039B RID: 923
		[DispId(178)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ComputeStatistics([In] WdStatistic Statistic);

		// Token: 0x0600039C RID: 924
		[DispId(179)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Relocate([In] int Direction);

		// Token: 0x0600039D RID: 925
		[DispId(180)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSynonyms();

		// Token: 0x0600039E RID: 926
		[DispId(181)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SubscribeTo([MarshalAs(UnmanagedType.BStr)] [In] string Edition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x0600039F RID: 927
		[DispId(182)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Edition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContainsText);

		// Token: 0x060003A0 RID: 928
		[DispId(183)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAutoText();

		// Token: 0x060003A1 RID: 929
		[DispId(194)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDatabase([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Style, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DataSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeFields);

		// Token: 0x060003A2 RID: 930
		[DispId(195)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat();

		// Token: 0x060003A3 RID: 931
		[DispId(204)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckGrammar();

		// Token: 0x060003A4 RID: 932
		[DispId(205)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060003A5 RID: 933
		[DispId(209)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060003A6 RID: 934
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphBefore();

		// Token: 0x060003A7 RID: 935
		[DispId(219)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextSubdocument();

		// Token: 0x060003A8 RID: 936
		[DispId(220)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PreviousSubdocument();

		// Token: 0x060003A9 RID: 937
		[DispId(221)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertHangulAndHanja([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConversionsMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FastConversion, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CheckHangulEnding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EnableRecentOrdering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary);

		// Token: 0x060003AA RID: 938
		[DispId(222)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAsNestedTable();

		// Token: 0x060003AB RID: 939
		[DispId(223)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyEnclosure([MarshalAs(UnmanagedType.Struct)] [In] ref object Style, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Symbol, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EnclosedText);

		// Token: 0x060003AC RID: 940
		[DispId(224)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PhoneticGuide([MarshalAs(UnmanagedType.BStr)] [In] string Text, [In] WdPhoneticGuideAlignmentType Alignment = (WdPhoneticGuideAlignmentType)(-1), [In] int Raise = 0, [In] int FontSize = 0, [MarshalAs(UnmanagedType.BStr)] [In] string FontName = "");

		// Token: 0x060003AD RID: 941
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTime([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateLanguage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CalendarType);

		// Token: 0x060003AE RID: 942
		[DispId(484)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x060003AF RID: 943
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DetectLanguage();

		// Token: 0x060003B0 RID: 944
		[DispId(498)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTable([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFitBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultTableBehavior);

		// Token: 0x060003B1 RID: 945
		[DispId(499)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TCSCConverter([In] WdTCSCConverterDirection WdTCSCConverterDirection = WdTCSCConverterDirection.wdTCSCConverterDirectionAuto, [In] bool CommonTerms = false, [In] bool UseVariants = false);

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060003B2 RID: 946
		// (set) Token: 0x060003B3 RID: 947
		[DispId(263)]
		bool LanguageDetected { [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060003B4 RID: 948
		// (set) Token: 0x060003B5 RID: 949
		[DispId(264)]
		float FitTextWidth { [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060003B6 RID: 950
		// (set) Token: 0x060003B7 RID: 951
		[DispId(265)]
		WdHorizontalInVerticalType HorizontalInVertical { [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060003B8 RID: 952
		// (set) Token: 0x060003B9 RID: 953
		[DispId(266)]
		WdTwoLinesInOneType TwoLinesInOne { [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060003BA RID: 954
		// (set) Token: 0x060003BB RID: 955
		[DispId(267)]
		bool CombineCharacters { [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060003BC RID: 956
		// (set) Token: 0x060003BD RID: 957
		[DispId(323)]
		int NoProofing { [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060003BE RID: 958
		[DispId(324)]
		Tables TopLevelTables { [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060003BF RID: 959
		[DispId(325)]
		Scripts Scripts { [DispId(325)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060003C0 RID: 960
		// (set) Token: 0x060003C1 RID: 961
		[DispId(326)]
		WdCharacterWidth CharacterWidth { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060003C2 RID: 962
		// (set) Token: 0x060003C3 RID: 963
		[DispId(327)]
		WdKana Kana { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060003C4 RID: 964
		// (set) Token: 0x060003C5 RID: 965
		[DispId(400)]
		int BoldBi { [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060003C6 RID: 966
		// (set) Token: 0x060003C7 RID: 967
		[DispId(401)]
		int ItalicBi { [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060003C8 RID: 968
		// (set) Token: 0x060003C9 RID: 969
		[DispId(405)]
		string ID { [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
