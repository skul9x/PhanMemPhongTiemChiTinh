using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D8 RID: 216
	[TypeLibType(4288)]
	[Guid("000209B0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Find
	{
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000511 RID: 1297
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000512 RID: 1298
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000513 RID: 1299
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000514 RID: 1300
		// (set) Token: 0x06000515 RID: 1301
		[DispId(10)]
		bool Forward { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000516 RID: 1302
		// (set) Token: 0x06000517 RID: 1303
		[DispId(11)]
		Font Font { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000518 RID: 1304
		[DispId(12)]
		bool Found { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000519 RID: 1305
		// (set) Token: 0x0600051A RID: 1306
		[DispId(13)]
		bool MatchAllWordForms { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600051B RID: 1307
		// (set) Token: 0x0600051C RID: 1308
		[DispId(14)]
		bool MatchCase { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600051D RID: 1309
		// (set) Token: 0x0600051E RID: 1310
		[DispId(15)]
		bool MatchWildcards { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600051F RID: 1311
		// (set) Token: 0x06000520 RID: 1312
		[DispId(16)]
		bool MatchSoundsLike { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000521 RID: 1313
		// (set) Token: 0x06000522 RID: 1314
		[DispId(17)]
		bool MatchWholeWord { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000523 RID: 1315
		// (set) Token: 0x06000524 RID: 1316
		[DispId(40)]
		bool MatchFuzzy { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000525 RID: 1317
		// (set) Token: 0x06000526 RID: 1318
		[DispId(41)]
		bool MatchByte { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000527 RID: 1319
		// (set) Token: 0x06000528 RID: 1320
		[DispId(18)]
		ParagraphFormat ParagraphFormat { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000529 RID: 1321
		// (set) Token: 0x0600052A RID: 1322
		[DispId(19)]
		object Style { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600052B RID: 1323
		// (set) Token: 0x0600052C RID: 1324
		[DispId(22)]
		string Text { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600052D RID: 1325
		// (set) Token: 0x0600052E RID: 1326
		[DispId(23)]
		WdLanguageID LanguageID { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600052F RID: 1327
		// (set) Token: 0x06000530 RID: 1328
		[DispId(24)]
		int Highlight { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000531 RID: 1329
		[DispId(25)]
		Replacement Replacement { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000532 RID: 1330
		[DispId(26)]
		Frame Frame { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000533 RID: 1331
		// (set) Token: 0x06000534 RID: 1332
		[DispId(27)]
		WdFindWrap Wrap { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000535 RID: 1333
		// (set) Token: 0x06000536 RID: 1334
		[DispId(28)]
		bool Format { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000537 RID: 1335
		// (set) Token: 0x06000538 RID: 1336
		[DispId(29)]
		WdLanguageID LanguageIDFarEast { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000539 RID: 1337
		// (set) Token: 0x0600053A RID: 1338
		[DispId(60)]
		WdLanguageID LanguageIDOther { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600053B RID: 1339
		// (set) Token: 0x0600053C RID: 1340
		[DispId(61)]
		bool CorrectHangulEndings { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600053D RID: 1341
		[DispId(30)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ExecuteOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWholeWord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWildcards, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSoundsLike, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAllWordForms, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReplaceWith, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace);

		// Token: 0x0600053E RID: 1342
		[DispId(31)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearFormatting();

		// Token: 0x0600053F RID: 1343
		[DispId(32)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAllFuzzyOptions();

		// Token: 0x06000540 RID: 1344
		[DispId(33)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAllFuzzyOptions();

		// Token: 0x06000541 RID: 1345
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Execute([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWholeWord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWildcards, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSoundsLike, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAllWordForms, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReplaceWith, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAlefHamza, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchControl);

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000542 RID: 1346
		// (set) Token: 0x06000543 RID: 1347
		[DispId(34)]
		int NoProofing { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000544 RID: 1348
		// (set) Token: 0x06000545 RID: 1349
		[DispId(100)]
		bool MatchKashida { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000546 RID: 1350
		// (set) Token: 0x06000547 RID: 1351
		[DispId(101)]
		bool MatchDiacritics { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000548 RID: 1352
		// (set) Token: 0x06000549 RID: 1353
		[DispId(102)]
		bool MatchAlefHamza { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600054A RID: 1354
		// (set) Token: 0x0600054B RID: 1355
		[DispId(103)]
		bool MatchControl { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x0600054C RID: 1356
		// (set) Token: 0x0600054D RID: 1357
		[DispId(104)]
		bool MatchPhrase { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x0600054E RID: 1358
		// (set) Token: 0x0600054F RID: 1359
		[DispId(105)]
		bool MatchPrefix { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000550 RID: 1360
		// (set) Token: 0x06000551 RID: 1361
		[DispId(106)]
		bool MatchSuffix { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000552 RID: 1362
		// (set) Token: 0x06000553 RID: 1363
		[DispId(107)]
		bool IgnoreSpace { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000554 RID: 1364
		// (set) Token: 0x06000555 RID: 1365
		[DispId(108)]
		bool IgnorePunct { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000556 RID: 1366
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool HitHighlight([MarshalAs(UnmanagedType.Struct)] [In] ref object FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HighlightColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TextColor, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWholeWord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchPrefix, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSuffix, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchPhrase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWildcards, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSoundsLike, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAllWordForms, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchByte, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchFuzzy, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAlefHamza, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchControl, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreSpace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnorePunct, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HanjaPhoneticHangul);

		// Token: 0x06000557 RID: 1367
		[DispId(446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ClearHitHighlight();

		// Token: 0x06000558 RID: 1368
		[DispId(447)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Execute2007([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWholeWord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWildcards, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSoundsLike, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAllWordForms, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReplaceWith, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAlefHamza, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchControl, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchPrefix, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSuffix, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchPhrase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreSpace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnorePunct);

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000559 RID: 1369
		// (set) Token: 0x0600055A RID: 1370
		[DispId(109)]
		bool HanjaPhoneticHangul { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
