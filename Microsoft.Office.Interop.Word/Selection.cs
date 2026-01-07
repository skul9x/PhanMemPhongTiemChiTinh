using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200012B RID: 299
	[TypeLibType(4288)]
	[Guid("00020975-0000-0000-C000-000000000046")]
	[DefaultMember("Text")]
	[ComImport]
	public interface Selection
	{
		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06000CC2 RID: 3266
		// (set) Token: 0x06000CC3 RID: 3267
		[DispId(0)]
		[IndexerName("Text")]
		string Text { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06000CC4 RID: 3268
		// (set) Token: 0x06000CC5 RID: 3269
		[DispId(2)]
		Range FormattedText { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06000CC6 RID: 3270
		// (set) Token: 0x06000CC7 RID: 3271
		[DispId(3)]
		int Start { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06000CC8 RID: 3272
		// (set) Token: 0x06000CC9 RID: 3273
		[DispId(4)]
		int End { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06000CCA RID: 3274
		// (set) Token: 0x06000CCB RID: 3275
		[DispId(5)]
		Font Font { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06000CCC RID: 3276
		[DispId(6)]
		WdSelectionType Type { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06000CCD RID: 3277
		[DispId(7)]
		WdStoryType StoryType { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06000CCE RID: 3278
		// (set) Token: 0x06000CCF RID: 3279
		[DispId(8)]
		object Style { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06000CD0 RID: 3280
		[DispId(50)]
		Tables Tables { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06000CD1 RID: 3281
		[DispId(51)]
		Words Words { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06000CD2 RID: 3282
		[DispId(52)]
		Sentences Sentences { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06000CD3 RID: 3283
		[DispId(53)]
		Characters Characters { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06000CD4 RID: 3284
		[DispId(54)]
		Footnotes Footnotes { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06000CD5 RID: 3285
		[DispId(55)]
		Endnotes Endnotes { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06000CD6 RID: 3286
		[DispId(56)]
		Comments Comments { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06000CD7 RID: 3287
		[DispId(57)]
		Cells Cells { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06000CD8 RID: 3288
		[DispId(58)]
		Sections Sections { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06000CD9 RID: 3289
		[DispId(59)]
		Paragraphs Paragraphs { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06000CDA RID: 3290
		// (set) Token: 0x06000CDB RID: 3291
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06000CDC RID: 3292
		[DispId(61)]
		Shading Shading { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06000CDD RID: 3293
		[DispId(64)]
		Fields Fields { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06000CDE RID: 3294
		[DispId(65)]
		FormFields FormFields { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06000CDF RID: 3295
		[DispId(66)]
		Frames Frames { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06000CE0 RID: 3296
		// (set) Token: 0x06000CE1 RID: 3297
		[DispId(1102)]
		ParagraphFormat ParagraphFormat { [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06000CE2 RID: 3298
		// (set) Token: 0x06000CE3 RID: 3299
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06000CE4 RID: 3300
		[DispId(75)]
		Bookmarks Bookmarks { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06000CE5 RID: 3301
		[DispId(152)]
		int StoryLength { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06000CE6 RID: 3302
		// (set) Token: 0x06000CE7 RID: 3303
		[DispId(153)]
		WdLanguageID LanguageID { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06000CE8 RID: 3304
		// (set) Token: 0x06000CE9 RID: 3305
		[DispId(154)]
		WdLanguageID LanguageIDFarEast { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06000CEA RID: 3306
		// (set) Token: 0x06000CEB RID: 3307
		[DispId(155)]
		WdLanguageID LanguageIDOther { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06000CEC RID: 3308
		[DispId(156)]
		Hyperlinks Hyperlinks { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06000CED RID: 3309
		[DispId(302)]
		Columns Columns { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06000CEE RID: 3310
		[DispId(303)]
		Rows Rows { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06000CEF RID: 3311
		[DispId(306)]
		HeaderFooter HeaderFooter { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06000CF0 RID: 3312
		[DispId(307)]
		bool IsEndOfRowMark { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06000CF1 RID: 3313
		[DispId(308)]
		int BookmarkID { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06000CF2 RID: 3314
		[DispId(309)]
		int PreviousBookmarkID { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06000CF3 RID: 3315
		[DispId(262)]
		Find Find { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06000CF4 RID: 3316
		[DispId(400)]
		Range Range { [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06000CF5 RID: 3317
		[DispId(401)]
		object Information { [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06000CF6 RID: 3318
		// (set) Token: 0x06000CF7 RID: 3319
		[DispId(402)]
		WdSelectionFlags Flags { [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06000CF8 RID: 3320
		[DispId(403)]
		bool Active { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06000CF9 RID: 3321
		// (set) Token: 0x06000CFA RID: 3322
		[DispId(404)]
		bool StartIsActive { [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06000CFB RID: 3323
		[DispId(405)]
		bool IPAtEndOfLine { [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06000CFC RID: 3324
		// (set) Token: 0x06000CFD RID: 3325
		[DispId(406)]
		bool ExtendMode { [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06000CFE RID: 3326
		// (set) Token: 0x06000CFF RID: 3327
		[DispId(407)]
		bool ColumnSelectMode { [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06000D00 RID: 3328
		// (set) Token: 0x06000D01 RID: 3329
		[DispId(410)]
		WdTextOrientation Orientation { [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06000D02 RID: 3330
		[DispId(411)]
		InlineShapes InlineShapes { [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06000D03 RID: 3331
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06000D04 RID: 3332
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06000D05 RID: 3333
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06000D06 RID: 3334
		[DispId(1003)]
		Document Document { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06000D07 RID: 3335
		[DispId(1004)]
		ShapeRange ShapeRange { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000D08 RID: 3336
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000D09 RID: 3337
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetRange([In] int Start, [In] int End);

		// Token: 0x06000D0A RID: 3338
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Collapse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Direction);

		// Token: 0x06000D0B RID: 3339
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBefore([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000D0C RID: 3340
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertAfter([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000D0D RID: 3341
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Next([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D0E RID: 3342
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Previous([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D0F RID: 3343
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int StartOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000D10 RID: 3344
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int EndOf([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000D11 RID: 3345
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D12 RID: 3346
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStart([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D13 RID: 3347
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEnd([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D14 RID: 3348
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D15 RID: 3349
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D16 RID: 3350
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndWhile([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D17 RID: 3351
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D18 RID: 3352
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveStartUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D19 RID: 3353
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveEndUntil([MarshalAs(UnmanagedType.Struct)] [In] ref object Cset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D1A RID: 3354
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000D1B RID: 3355
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000D1C RID: 3356
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x06000D1D RID: 3357
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertBreak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type);

		// Token: 0x06000D1E RID: 3358
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Attachment);

		// Token: 0x06000D1F RID: 3359
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InStory([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000D20 RID: 3360
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool InRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000D21 RID: 3361
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count);

		// Token: 0x06000D22 RID: 3362
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Expand([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit);

		// Token: 0x06000D23 RID: 3363
		[DispId(160)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraph();

		// Token: 0x06000D24 RID: 3364
		[DispId(161)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphAfter();

		// Token: 0x06000D25 RID: 3365
		[DispId(162)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTableOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit);

		// Token: 0x06000D26 RID: 3366
		[DispId(163)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTimeOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth);

		// Token: 0x06000D27 RID: 3367
		[DispId(164)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertSymbol([In] int CharacterNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unicode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Bias);

		// Token: 0x06000D28 RID: 3368
		[DispId(165)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference_2002([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition);

		// Token: 0x06000D29 RID: 3369
		[TypeLibFunc(64)]
		[DispId(166)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaptionXP([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position);

		// Token: 0x06000D2A RID: 3370
		[DispId(167)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyAsPicture();

		// Token: 0x06000D2B RID: 3371
		[DispId(168)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x06000D2C RID: 3372
		[DispId(169)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortAscending();

		// Token: 0x06000D2D RID: 3373
		[DispId(170)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortDescending();

		// Token: 0x06000D2E RID: 3374
		[DispId(171)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsEqual([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000D2F RID: 3375
		[DispId(172)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float Calculate();

		// Token: 0x06000D30 RID: 3376
		[DispId(173)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x06000D31 RID: 3377
		[DispId(174)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToNext([In] WdGoToItem What);

		// Token: 0x06000D32 RID: 3378
		[DispId(175)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToPrevious([In] WdGoToItem What);

		// Token: 0x06000D33 RID: 3379
		[DispId(176)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Placement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DataType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel);

		// Token: 0x06000D34 RID: 3380
		[DispId(177)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field PreviousField();

		// Token: 0x06000D35 RID: 3381
		[DispId(178)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field NextField();

		// Token: 0x06000D36 RID: 3382
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertParagraphBefore();

		// Token: 0x06000D37 RID: 3383
		[DispId(214)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCells([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShiftCells);

		// Token: 0x06000D38 RID: 3384
		[DispId(300)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Extend([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Character);

		// Token: 0x06000D39 RID: 3385
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink();

		// Token: 0x06000D3A RID: 3386
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveLeft([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000D3B RID: 3387
		[DispId(501)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveRight([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000D3C RID: 3388
		[DispId(502)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveUp([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000D3D RID: 3389
		[DispId(503)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MoveDown([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000D3E RID: 3390
		[DispId(504)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int HomeKey([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000D3F RID: 3391
		[DispId(505)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int EndKey([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Unit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Extend);

		// Token: 0x06000D40 RID: 3392
		[DispId(506)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EscapeKey();

		// Token: 0x06000D41 RID: 3393
		[DispId(507)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TypeText([MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x06000D42 RID: 3394
		[DispId(509)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyFormat();

		// Token: 0x06000D43 RID: 3395
		[DispId(510)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteFormat();

		// Token: 0x06000D44 RID: 3396
		[DispId(512)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TypeParagraph();

		// Token: 0x06000D45 RID: 3397
		[DispId(513)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TypeBackspace();

		// Token: 0x06000D46 RID: 3398
		[DispId(514)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextSubdocument();

		// Token: 0x06000D47 RID: 3399
		[DispId(515)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PreviousSubdocument();

		// Token: 0x06000D48 RID: 3400
		[DispId(516)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectColumn();

		// Token: 0x06000D49 RID: 3401
		[DispId(517)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentFont();

		// Token: 0x06000D4A RID: 3402
		[DispId(518)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentAlignment();

		// Token: 0x06000D4B RID: 3403
		[DispId(519)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentSpacing();

		// Token: 0x06000D4C RID: 3404
		[DispId(520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentIndent();

		// Token: 0x06000D4D RID: 3405
		[DispId(521)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentTabs();

		// Token: 0x06000D4E RID: 3406
		[DispId(522)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCurrentColor();

		// Token: 0x06000D4F RID: 3407
		[DispId(523)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateTextbox();

		// Token: 0x06000D50 RID: 3408
		[DispId(524)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WholeStory();

		// Token: 0x06000D51 RID: 3409
		[DispId(525)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectRow();

		// Token: 0x06000D52 RID: 3410
		[DispId(526)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SplitTable();

		// Token: 0x06000D53 RID: 3411
		[DispId(528)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertRows([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows);

		// Token: 0x06000D54 RID: 3412
		[DispId(529)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertColumns();

		// Token: 0x06000D55 RID: 3413
		[DispId(530)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertFormula([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Formula, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberFormat);

		// Token: 0x06000D56 RID: 3414
		[DispId(531)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Revision NextRevision([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap);

		// Token: 0x06000D57 RID: 3415
		[DispId(532)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Revision PreviousRevision([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap);

		// Token: 0x06000D58 RID: 3416
		[DispId(533)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAsNestedTable();

		// Token: 0x06000D59 RID: 3417
		[DispId(534)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoTextEntry CreateAutoTextEntry([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string StyleName);

		// Token: 0x06000D5A RID: 3418
		[DispId(535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DetectLanguage();

		// Token: 0x06000D5B RID: 3419
		[DispId(536)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCell();

		// Token: 0x06000D5C RID: 3420
		[DispId(537)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertRowsBelow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows);

		// Token: 0x06000D5D RID: 3421
		[DispId(538)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertColumnsRight();

		// Token: 0x06000D5E RID: 3422
		[DispId(539)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertRowsAbove([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows);

		// Token: 0x06000D5F RID: 3423
		[DispId(600)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RtlRun();

		// Token: 0x06000D60 RID: 3424
		[DispId(601)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LtrRun();

		// Token: 0x06000D61 RID: 3425
		[DispId(602)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BoldRun();

		// Token: 0x06000D62 RID: 3426
		[DispId(603)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ItalicRun();

		// Token: 0x06000D63 RID: 3427
		[DispId(605)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RtlPara();

		// Token: 0x06000D64 RID: 3428
		[DispId(606)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LtrPara();

		// Token: 0x06000D65 RID: 3429
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertDateTime([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateTimeFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsFullWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DateLanguage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CalendarType);

		// Token: 0x06000D66 RID: 3430
		[TypeLibFunc(64)]
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID);

		// Token: 0x06000D67 RID: 3431
		[DispId(457)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table ConvertToTable([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InitialColumnWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyBorders, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyShading, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFont, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyHeadingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyFirstColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLastColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFitBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultTableBehavior);

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06000D68 RID: 3432
		// (set) Token: 0x06000D69 RID: 3433
		[DispId(1005)]
		int NoProofing { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06000D6A RID: 3434
		[DispId(1006)]
		Tables TopLevelTables { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06000D6B RID: 3435
		// (set) Token: 0x06000D6C RID: 3436
		[DispId(1007)]
		bool LanguageDetected { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06000D6D RID: 3437
		// (set) Token: 0x06000D6E RID: 3438
		[DispId(1008)]
		float FitTextWidth { [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D6F RID: 3439
		[DispId(1009)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearFormatting();

		// Token: 0x06000D70 RID: 3440
		[DispId(1010)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAppendTable();

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06000D71 RID: 3441
		[DispId(1011)]
		HTMLDivisions HTMLDivisions { [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06000D72 RID: 3442
		[DispId(1015)]
		SmartTags SmartTags { [TypeLibFunc(64)] [DispId(1015)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06000D73 RID: 3443
		[DispId(1021)]
		ShapeRange ChildShapeRange { [DispId(1021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06000D74 RID: 3444
		[DispId(1022)]
		bool HasChildShapeRange { [DispId(1022)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06000D75 RID: 3445
		[DispId(1024)]
		FootnoteOptions FootnoteOptions { [DispId(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06000D76 RID: 3446
		[DispId(1025)]
		EndnoteOptions EndnoteOptions { [DispId(1025)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000D77 RID: 3447
		[DispId(1012)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleCharacterCode();

		// Token: 0x06000D78 RID: 3448
		[DispId(1013)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteAndFormat([In] WdRecoveryType Type);

		// Token: 0x06000D79 RID: 3449
		[DispId(1014)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteExcelTable([In] bool LinkedToExcel, [In] bool WordFormatting, [In] bool RTF);

		// Token: 0x06000D7A RID: 3450
		[DispId(1019)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShrinkDiscontiguousSelection();

		// Token: 0x06000D7B RID: 3451
		[DispId(1020)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertStyleSeparator();

		// Token: 0x06000D7C RID: 3452
		[DispId(1023)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeHeader, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FieldNumber3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortFieldType3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortOrder3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SortColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CaseSensitive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BidiSort, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreThe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreHe, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LanguageID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubFieldNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubFieldNumber2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubFieldNumber3);

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06000D7D RID: 3453
		[DispId(310)]
		XMLNodes XMLNodes { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06000D7E RID: 3454
		[DispId(311)]
		XMLNode XMLParentNode { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06000D7F RID: 3455
		[DispId(313)]
		Editors Editors { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06000D80 RID: 3456
		[DispId(314)]
		string XML { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06000D81 RID: 3457
		[DispId(315)]
		object EnhMetaFileBits { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000D82 RID: 3458
		[DispId(1027)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoToEditableRange([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x06000D83 RID: 3459
		[DispId(1028)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertXML([MarshalAs(UnmanagedType.BStr)] [In] string XML, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Transform);

		// Token: 0x06000D84 RID: 3460
		[DispId(417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCaption([MarshalAs(UnmanagedType.Struct)] [In] ref object Label, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TitleAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExcludeLabel);

		// Token: 0x06000D85 RID: 3461
		[DispId(418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertCrossReference([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType, [In] WdReferenceKind ReferenceKind, [MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceItem, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertAsHyperlink, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePosition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SeparateNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SeparatorString);

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06000D86 RID: 3462
		[DispId(316)]
		OMaths OMaths { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06000D87 RID: 3463
		[DispId(317)]
		string WordOpenXML { [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000D88 RID: 3464
		[DispId(1030)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearParagraphStyle();

		// Token: 0x06000D89 RID: 3465
		[DispId(1031)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearCharacterAllFormatting();

		// Token: 0x06000D8A RID: 3466
		[DispId(1032)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearCharacterStyle();

		// Token: 0x06000D8B RID: 3467
		[DispId(1033)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearCharacterDirectFormatting();

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06000D8C RID: 3468
		[DispId(1034)]
		ContentControls ContentControls { [DispId(1034)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06000D8D RID: 3469
		[DispId(1035)]
		ContentControl ParentContentControl { [DispId(1035)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000D8E RID: 3470
		[DispId(1036)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExportAsFixedFormat([MarshalAs(UnmanagedType.BStr)] [In] string OutputFileName, [In] WdExportFormat ExportFormat, [In] bool OpenAfterExport = false, [In] WdExportOptimizeFor OptimizeFor = WdExportOptimizeFor.wdExportOptimizeForPrint, [In] bool ExportCurrentPage = false, [In] WdExportItem Item = WdExportItem.wdExportDocumentContent, [In] bool IncludeDocProps = false, [In] bool KeepIRM = true, [In] WdExportCreateBookmarks CreateBookmarks = WdExportCreateBookmarks.wdExportCreateNoBookmarks, [In] bool DocStructureTags = true, [In] bool BitmapMissingFonts = true, [In] bool UseISO19005_1 = false, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FixedFormatExtClassPtr);

		// Token: 0x06000D8F RID: 3471
		[DispId(1037)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReadingModeGrowFont();

		// Token: 0x06000D90 RID: 3472
		[DispId(1038)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReadingModeShrinkFont();

		// Token: 0x06000D91 RID: 3473
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearParagraphAllFormatting();

		// Token: 0x06000D92 RID: 3474
		[DispId(1040)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearParagraphDirectFormatting();

		// Token: 0x06000D93 RID: 3475
		[DispId(1041)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertNewPage();
	}
}
