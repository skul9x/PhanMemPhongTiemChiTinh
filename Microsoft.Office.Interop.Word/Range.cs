using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D6 RID: 214
	[TypeLibType(4288)]
	[Guid("0002095E-0000-0000-C000-000000000046")]
	[DefaultMember("Text")]
	[ComImport]
	public interface Range
	{
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600041D RID: 1053
		// (set) Token: 0x0600041E RID: 1054
		[DispId(0)]
		[IndexerName("Text")]
		string Text { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600041F RID: 1055
		// (set) Token: 0x06000420 RID: 1056
		[DispId(2)]
		Range FormattedText { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000421 RID: 1057
		// (set) Token: 0x06000422 RID: 1058
		[DispId(3)]
		int Start { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000423 RID: 1059
		// (set) Token: 0x06000424 RID: 1060
		[DispId(4)]
		int End { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000425 RID: 1061
		// (set) Token: 0x06000426 RID: 1062
		[DispId(5)]
		Font Font { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000427 RID: 1063
		[DispId(6)]
		Range Duplicate { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000428 RID: 1064
		[DispId(7)]
		WdStoryType StoryType { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000429 RID: 1065
		[DispId(50)]
		Tables Tables { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600042A RID: 1066
		[DispId(51)]
		Words Words { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600042B RID: 1067
		[DispId(52)]
		Sentences Sentences { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600042C RID: 1068
		[DispId(53)]
		Characters Characters { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600042D RID: 1069
		[DispId(54)]
		Footnotes Footnotes { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600042E RID: 1070
		[DispId(55)]
		Endnotes Endnotes { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600042F RID: 1071
		[DispId(56)]
		Comments Comments { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000430 RID: 1072
		[DispId(57)]
		Cells Cells { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000431 RID: 1073
		[DispId(58)]
		Sections Sections { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000432 RID: 1074
		[DispId(59)]
		Paragraphs Paragraphs { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000433 RID: 1075
		// (set) Token: 0x06000434 RID: 1076
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000435 RID: 1077
		[DispId(61)]
		Shading Shading { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000436 RID: 1078
		// (set) Token: 0x06000437 RID: 1079
		[DispId(62)]
		TextRetrievalMode TextRetrievalMode { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000438 RID: 1080
		[DispId(64)]
		Fields Fields { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000439 RID: 1081
		[DispId(65)]
		FormFields FormFields { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600043A RID: 1082
		[DispId(66)]
		Frames Frames { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600043B RID: 1083
		// (set) Token: 0x0600043C RID: 1084
		[DispId(1102)]
		ParagraphFormat ParagraphFormat { [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600043D RID: 1085
		[DispId(68)]
		ListFormat ListFormat { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600043E RID: 1086
		[DispId(75)]
		Bookmarks Bookmarks { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600043F RID: 1087
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000440 RID: 1088
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000441 RID: 1089
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000442 RID: 1090
		// (set) Token: 0x06000443 RID: 1091
		[DispId(130)]
		int Bold { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000444 RID: 1092
		// (set) Token: 0x06000445 RID: 1093
		[DispId(131)]
		int Italic { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000446 RID: 1094
		// (set) Token: 0x06000447 RID: 1095
		[DispId(139)]
		WdUnderline Underline { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000448 RID: 1096
		// (set) Token: 0x06000449 RID: 1097
		[DispId(140)]
		WdEmphasisMark EmphasisMark { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600044A RID: 1098
		// (set) Token: 0x0600044B RID: 1099
		[DispId(141)]
		bool DisableCharacterSpaceGrid { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x0600044C RID: 1100
		[DispId(150)]
		Revisions Revisions { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600044D RID: 1101
		// (set) Token: 0x0600044E RID: 1102
		[DispId(151)]
		object Style { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600044F RID: 1103
		[DispId(152)]
		int StoryLength { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000450 RID: 1104
		// (set) Token: 0x06000451 RID: 1105
		[DispId(153)]
		WdLanguageID LanguageID { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000452 RID: 1106
		[DispId(155)]
		SynonymInfo SynonymInfo { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000453 RID: 1107
		[DispId(156)]
		Hyperlinks Hyperlinks { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000454 RID: 1108
		[DispId(157)]
		ListParagraphs ListParagraphs { [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000455 RID: 1109
		[DispId(159)]
		Subdocuments Subdocuments { [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000456 RID: 1110
		// (set) Token: 0x06000457 RID: 1111
		[DispId(260)]
		bool GrammarChecked { [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000458 RID: 1112
		// (set) Token: 0x06000459 RID: 1113
		[DispId(261)]
		bool SpellingChecked { [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600045A RID: 1114
		// (set) Token: 0x0600045B RID: 1115
		[DispId(301)]
		WdColorIndex HighlightColorIndex { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600045C RID: 1116
		[DispId(302)]
		Columns Columns { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600045D RID: 1117
		[DispId(303)]
		Rows Rows { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600045E RID: 1118
		[DispId(304)]
		int CanEdit { [DispId(304)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600045F RID: 1119
		[DispId(305)]
		int CanPaste { [TypeLibFunc(64)] [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000460 RID: 1120
		[DispId(307)]
		bool IsEndOfRowMark { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000461 RID: 1121
		[DispId(308)]
		int BookmarkID { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000462 RID: 1122
		[DispId(309)]
		int PreviousBookmarkID { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000463 RID: 1123
		[DispId(262)]
		Find Find { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000464 RID: 1124
		// (set) Token: 0x06000465 RID: 1125
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000466 RID: 1126
		[DispId(311)]
		ShapeRange ShapeRange { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000467 RID: 1127
		// (set) Token: 0x06000468 RID: 1128
		[DispId(312)]
		WdCharacterCase Case { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000469 RID: 1129
		[DispId(313)]
		object Information { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600046A RID: 1130
		[DispId(314)]
		ReadabilityStatistics ReadabilityStatistics { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600046B RID: 1131
		[DispId(315)]
		ProofreadingErrors GrammaticalErrors { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600046C RID: 1132
		[DispId(316)]
		ProofreadingErrors SpellingErrors { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600046D RID: 1133
		// (set) Token: 0x0600046E RID: 1134
		[DispId(317)]
		WdTextOrientation Orientation { [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600046F RID: 1135
		[DispId(319)]
		InlineShapes InlineShapes { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000470 RID: 1136
		[DispId(320)]
		Range NextStoryRange { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000471 RID: 1137
		// (set) Token: 0x06000472 RID: 1138
		[DispId(321)]
		WdLanguageID LanguageIDFarEast { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000473 RID: 1139
		// (set) Token: 0x06000474 RID: 1140
		[DispId(322)]
		WdLanguageID LanguageIDOther { [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000475 RID: 1141
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000476 RID: 1142
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetRange([In] int Start, [In] int End);

		// Token: 0x06000477 RID: 1143
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Collapse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Direction);

		// Token: 0x06000478 RID: 1144
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBefore([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000479 RID: 1145
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAfter([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x0600047A RID: 1146
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Next([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600047B RID: 1147
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Previous([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600047C RID: 1148
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int StartOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x0600047D RID: 1149
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int EndOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x0600047E RID: 1150
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600047F RID: 1151
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStart([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000480 RID: 1152
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEnd([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000481 RID: 1153
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000482 RID: 1154
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000483 RID: 1155
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000484 RID: 1156
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000485 RID: 1157
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000486 RID: 1158
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000487 RID: 1159
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000488 RID: 1160
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000489 RID: 1161
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x0600048A RID: 1162
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBreak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type);

		// Token: 0x0600048B RID: 1163
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Attachment);

		// Token: 0x0600048C RID: 1164
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InStory([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x0600048D RID: 1165
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x0600048E RID: 1166
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x0600048F RID: 1167
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WholeStory();

		// Token: 0x06000490 RID: 1168
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Expand([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit);

		// Token: 0x06000491 RID: 1169
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraph();

		// Token: 0x06000492 RID: 1170
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphAfter();

		// Token: 0x06000493 RID: 1171
		[DispId(162)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTableOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit);

		// Token: 0x06000494 RID: 1172
		[DispId(163)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTimeOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth);

		// Token: 0x06000495 RID: 1173
		[DispId(164)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertSymbol([In] int CharacterNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unicode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bias);

		// Token: 0x06000496 RID: 1174
		[DispId(165)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference_2002([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition);

		// Token: 0x06000497 RID: 1175
		[DispId(166)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaptionXP([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position);

		// Token: 0x06000498 RID: 1176
		[DispId(167)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyAsPicture();

		// Token: 0x06000499 RID: 1177
		[TypeLibFunc(64)]
		[DispId(168)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x0600049A RID: 1178
		[DispId(169)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortAscending();

		// Token: 0x0600049B RID: 1179
		[DispId(170)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortDescending();

		// Token: 0x0600049C RID: 1180
		[DispId(171)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsEqual([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x0600049D RID: 1181
		[DispId(172)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float Calculate();

		// Token: 0x0600049E RID: 1182
		[DispId(173)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x0600049F RID: 1183
		[DispId(174)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToNext([In] WdGoToItem What);

		// Token: 0x060004A0 RID: 1184
		[DispId(175)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToPrevious([In] WdGoToItem What);

		// Token: 0x060004A1 RID: 1185
		[DispId(176)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Placement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DataType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel);

		// Token: 0x060004A2 RID: 1186
		[DispId(177)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LookupNameProperties();

		// Token: 0x060004A3 RID: 1187
		[DispId(178)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ComputeStatistics([In] WdStatistic Statistic);

		// Token: 0x060004A4 RID: 1188
		[DispId(179)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Relocate([In] int Direction);

		// Token: 0x060004A5 RID: 1189
		[DispId(180)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSynonyms();

		// Token: 0x060004A6 RID: 1190
		[TypeLibFunc(64)]
		[DispId(181)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SubscribeTo([MarshalAs(UnmanagedType.BStr)] [In] string Edition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x060004A7 RID: 1191
		[TypeLibFunc(64)]
		[DispId(182)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Edition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContainsText);

		// Token: 0x060004A8 RID: 1192
		[DispId(183)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAutoText();

		// Token: 0x060004A9 RID: 1193
		[DispId(194)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDatabase([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Style, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DataSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeFields);

		// Token: 0x060004AA RID: 1194
		[DispId(195)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat();

		// Token: 0x060004AB RID: 1195
		[DispId(204)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckGrammar();

		// Token: 0x060004AC RID: 1196
		[DispId(205)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060004AD RID: 1197
		[DispId(209)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060004AE RID: 1198
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphBefore();

		// Token: 0x060004AF RID: 1199
		[DispId(219)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextSubdocument();

		// Token: 0x060004B0 RID: 1200
		[DispId(220)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PreviousSubdocument();

		// Token: 0x060004B1 RID: 1201
		[DispId(221)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertHangulAndHanja([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConversionsMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FastConversion, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CheckHangulEnding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EnableRecentOrdering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary);

		// Token: 0x060004B2 RID: 1202
		[DispId(222)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAsNestedTable();

		// Token: 0x060004B3 RID: 1203
		[DispId(223)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyEnclosure([MarshalAs(UnmanagedType.Struct)] [In] ref object Style, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Symbol, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EnclosedText);

		// Token: 0x060004B4 RID: 1204
		[DispId(224)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PhoneticGuide([MarshalAs(UnmanagedType.BStr)] [In] string Text, [In] WdPhoneticGuideAlignmentType Alignment = (WdPhoneticGuideAlignmentType)(-1), [In] int Raise = 0, [In] int FontSize = 0, [MarshalAs(UnmanagedType.BStr)] [In] string FontName = "");

		// Token: 0x060004B5 RID: 1205
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTime([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateLanguage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CalendarType);

		// Token: 0x060004B6 RID: 1206
		[DispId(484)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x060004B7 RID: 1207
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DetectLanguage();

		// Token: 0x060004B8 RID: 1208
		[DispId(498)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTable([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFitBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultTableBehavior);

		// Token: 0x060004B9 RID: 1209
		[DispId(499)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TCSCConverter([In] WdTCSCConverterDirection WdTCSCConverterDirection = WdTCSCConverterDirection.wdTCSCConverterDirectionAuto, [In] bool CommonTerms = false, [In] bool UseVariants = false);

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060004BA RID: 1210
		// (set) Token: 0x060004BB RID: 1211
		[DispId(263)]
		bool LanguageDetected { [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060004BC RID: 1212
		// (set) Token: 0x060004BD RID: 1213
		[DispId(264)]
		float FitTextWidth { [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060004BE RID: 1214
		// (set) Token: 0x060004BF RID: 1215
		[DispId(265)]
		WdHorizontalInVerticalType HorizontalInVertical { [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060004C0 RID: 1216
		// (set) Token: 0x060004C1 RID: 1217
		[DispId(266)]
		WdTwoLinesInOneType TwoLinesInOne { [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060004C2 RID: 1218
		// (set) Token: 0x060004C3 RID: 1219
		[DispId(267)]
		bool CombineCharacters { [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060004C4 RID: 1220
		// (set) Token: 0x060004C5 RID: 1221
		[DispId(323)]
		int NoProofing { [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060004C6 RID: 1222
		[DispId(324)]
		Tables TopLevelTables { [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060004C7 RID: 1223
		[DispId(325)]
		Scripts Scripts { [DispId(325)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060004C8 RID: 1224
		// (set) Token: 0x060004C9 RID: 1225
		[DispId(326)]
		WdCharacterWidth CharacterWidth { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060004CA RID: 1226
		// (set) Token: 0x060004CB RID: 1227
		[DispId(327)]
		WdKana Kana { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x060004CC RID: 1228
		// (set) Token: 0x060004CD RID: 1229
		[DispId(400)]
		int BoldBi { [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x060004CE RID: 1230
		// (set) Token: 0x060004CF RID: 1231
		[DispId(401)]
		int ItalicBi { [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060004D0 RID: 1232
		// (set) Token: 0x060004D1 RID: 1233
		[DispId(405)]
		string ID { [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060004D2 RID: 1234
		[DispId(406)]
		HTMLDivisions HTMLDivisions { [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060004D3 RID: 1235
		[DispId(407)]
		SmartTags SmartTags { [TypeLibFunc(64)] [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060004D4 RID: 1236
		// (set) Token: 0x060004D5 RID: 1237
		[DispId(408)]
		bool ShowAll { [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060004D6 RID: 1238
		[DispId(409)]
		Document Document { [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060004D7 RID: 1239
		[DispId(410)]
		FootnoteOptions FootnoteOptions { [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060004D8 RID: 1240
		[DispId(411)]
		EndnoteOptions EndnoteOptions { [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004D9 RID: 1241
		[DispId(412)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAndFormat([In] WdRecoveryType Type);

		// Token: 0x060004DA RID: 1242
		[DispId(413)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteExcelTable([In] bool LinkedToExcel, [In] bool WordFormatting, [In] bool RTF);

		// Token: 0x060004DB RID: 1243
		[DispId(414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAppendTable();

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060004DC RID: 1244
		[DispId(340)]
		XMLNodes XMLNodes { [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060004DD RID: 1245
		[DispId(341)]
		XMLNode XMLParentNode { [DispId(341)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060004DE RID: 1246
		[DispId(343)]
		Editors Editors { [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060004DF RID: 1247
		[DispId(344)]
		string XML { [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060004E0 RID: 1248
		[DispId(345)]
		object EnhMetaFileBits { [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060004E1 RID: 1249
		[DispId(415)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToEditableRange([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x060004E2 RID: 1250
		[DispId(416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertXML([MarshalAs(UnmanagedType.BStr)] [In] string XML, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Transform);

		// Token: 0x060004E3 RID: 1251
		[DispId(417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaption([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeLabel);

		// Token: 0x060004E4 RID: 1252
		[DispId(418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SeparateNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SeparatorString);

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060004E5 RID: 1253
		[DispId(346)]
		OMaths OMaths { [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060004E6 RID: 1254
		[DispId(420)]
		object CharacterStyle { [DispId(420)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060004E7 RID: 1255
		[DispId(421)]
		object ParagraphStyle { [DispId(421)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060004E8 RID: 1256
		[DispId(422)]
		object ListStyle { [DispId(422)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060004E9 RID: 1257
		[DispId(423)]
		object TableStyle { [DispId(423)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060004EA RID: 1258
		[DispId(424)]
		ContentControls ContentControls { [DispId(424)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004EB RID: 1259
		[DispId(425)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExportFragment([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] WdSaveFormat Format);

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060004EC RID: 1260
		[DispId(426)]
		string WordOpenXML { [DispId(426)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060004ED RID: 1261
		[DispId(427)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetListLevel([In] short Level);

		// Token: 0x060004EE RID: 1262
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAlignmentTab([In] int Alignment, [In] int RelativeTo = 0);

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060004EF RID: 1263
		[DispId(501)]
		ContentControl ParentContentControl { [DispId(501)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004F0 RID: 1264
		[DispId(502)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ImportFragment([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] bool MatchDestination = false);

		// Token: 0x060004F1 RID: 1265
		[DispId(503)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExportAsFixedFormat([MarshalAs(UnmanagedType.BStr)] [In] string OutputFileName, [In] WdExportFormat ExportFormat, [In] bool OpenAfterExport = false, [In] WdExportOptimizeFor OptimizeFor = WdExportOptimizeFor.wdExportOptimizeForPrint, [In] bool ExportCurrentPage = false, [In] WdExportItem Item = WdExportItem.wdExportDocumentContent, [In] bool IncludeDocProps = false, [In] bool KeepIRM = true, [In] WdExportCreateBookmarks CreateBookmarks = WdExportCreateBookmarks.wdExportCreateNoBookmarks, [In] bool DocStructureTags = true, [In] bool BitmapMissingFonts = true, [In] bool UseISO19005_1 = false, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FixedFormatExtClassPtr);

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060004F2 RID: 1266
		[DispId(504)]
		CoAuthLocks Locks { [DispId(504)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060004F3 RID: 1267
		[DispId(505)]
		CoAuthUpdates Updates { [DispId(505)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060004F4 RID: 1268
		[DispId(506)]
		Conflicts Conflicts { [DispId(506)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
