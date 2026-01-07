using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000E4 RID: 228
	[Guid("00020953-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _ParagraphFormat
	{
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600054C RID: 1356
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600054D RID: 1357
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600054E RID: 1358
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600054F RID: 1359
		[DispId(10)]
		ParagraphFormat Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000550 RID: 1360
		// (set) Token: 0x06000551 RID: 1361
		[DispId(100)]
		object Style { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000552 RID: 1362
		// (set) Token: 0x06000553 RID: 1363
		[DispId(101)]
		WdParagraphAlignment Alignment { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000554 RID: 1364
		// (set) Token: 0x06000555 RID: 1365
		[DispId(102)]
		int KeepTogether { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000556 RID: 1366
		// (set) Token: 0x06000557 RID: 1367
		[DispId(103)]
		int KeepWithNext { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000558 RID: 1368
		// (set) Token: 0x06000559 RID: 1369
		[DispId(104)]
		int PageBreakBefore { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600055A RID: 1370
		// (set) Token: 0x0600055B RID: 1371
		[DispId(105)]
		int NoLineNumber { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600055C RID: 1372
		// (set) Token: 0x0600055D RID: 1373
		[DispId(106)]
		float RightIndent { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600055E RID: 1374
		// (set) Token: 0x0600055F RID: 1375
		[DispId(107)]
		float LeftIndent { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000560 RID: 1376
		// (set) Token: 0x06000561 RID: 1377
		[DispId(108)]
		float FirstLineIndent { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000562 RID: 1378
		// (set) Token: 0x06000563 RID: 1379
		[DispId(109)]
		float LineSpacing { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000564 RID: 1380
		// (set) Token: 0x06000565 RID: 1381
		[DispId(110)]
		WdLineSpacing LineSpacingRule { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000566 RID: 1382
		// (set) Token: 0x06000567 RID: 1383
		[DispId(111)]
		float SpaceBefore { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000568 RID: 1384
		// (set) Token: 0x06000569 RID: 1385
		[DispId(112)]
		float SpaceAfter { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600056A RID: 1386
		// (set) Token: 0x0600056B RID: 1387
		[DispId(113)]
		int Hyphenation { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600056C RID: 1388
		// (set) Token: 0x0600056D RID: 1389
		[DispId(114)]
		int WidowControl { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x0600056E RID: 1390
		// (set) Token: 0x0600056F RID: 1391
		[DispId(117)]
		int FarEastLineBreakControl { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000570 RID: 1392
		// (set) Token: 0x06000571 RID: 1393
		[DispId(118)]
		int WordWrap { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000572 RID: 1394
		// (set) Token: 0x06000573 RID: 1395
		[DispId(119)]
		int HangingPunctuation { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000574 RID: 1396
		// (set) Token: 0x06000575 RID: 1397
		[DispId(120)]
		int HalfWidthPunctuationOnTopOfLine { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000576 RID: 1398
		// (set) Token: 0x06000577 RID: 1399
		[DispId(121)]
		int AddSpaceBetweenFarEastAndAlpha { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000578 RID: 1400
		// (set) Token: 0x06000579 RID: 1401
		[DispId(122)]
		int AddSpaceBetweenFarEastAndDigit { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600057A RID: 1402
		// (set) Token: 0x0600057B RID: 1403
		[DispId(123)]
		WdBaselineAlignment BaseLineAlignment { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600057C RID: 1404
		// (set) Token: 0x0600057D RID: 1405
		[DispId(124)]
		int AutoAdjustRightIndent { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600057E RID: 1406
		// (set) Token: 0x0600057F RID: 1407
		[DispId(125)]
		int DisableLineHeightGrid { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000580 RID: 1408
		// (set) Token: 0x06000581 RID: 1409
		[DispId(1103)]
		TabStops TabStops { [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000582 RID: 1410
		// (set) Token: 0x06000583 RID: 1411
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000584 RID: 1412
		[DispId(1101)]
		Shading Shading { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000585 RID: 1413
		// (set) Token: 0x06000586 RID: 1414
		[DispId(202)]
		WdOutlineLevel OutlineLevel { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000587 RID: 1415
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CloseUp();

		// Token: 0x06000588 RID: 1416
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenUp();

		// Token: 0x06000589 RID: 1417
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenOrCloseUp();

		// Token: 0x0600058A RID: 1418
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabHangingIndent([In] short Count);

		// Token: 0x0600058B RID: 1419
		[DispId(306)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TabIndent([In] short Count);

		// Token: 0x0600058C RID: 1420
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x0600058D RID: 1421
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space1();

		// Token: 0x0600058E RID: 1422
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space15();

		// Token: 0x0600058F RID: 1423
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Space2();

		// Token: 0x06000590 RID: 1424
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentCharWidth([In] short Count);

		// Token: 0x06000591 RID: 1425
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IndentFirstLineCharWidth([In] short Count);

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000592 RID: 1426
		// (set) Token: 0x06000593 RID: 1427
		[DispId(126)]
		float CharacterUnitRightIndent { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000594 RID: 1428
		// (set) Token: 0x06000595 RID: 1429
		[DispId(127)]
		float CharacterUnitLeftIndent { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000596 RID: 1430
		// (set) Token: 0x06000597 RID: 1431
		[DispId(128)]
		float CharacterUnitFirstLineIndent { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000598 RID: 1432
		// (set) Token: 0x06000599 RID: 1433
		[DispId(129)]
		float LineUnitBefore { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x0600059A RID: 1434
		// (set) Token: 0x0600059B RID: 1435
		[DispId(130)]
		float LineUnitAfter { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600059C RID: 1436
		// (set) Token: 0x0600059D RID: 1437
		[DispId(131)]
		WdReadingOrder ReadingOrder { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600059E RID: 1438
		// (set) Token: 0x0600059F RID: 1439
		[DispId(132)]
		int SpaceBeforeAuto { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060005A0 RID: 1440
		// (set) Token: 0x060005A1 RID: 1441
		[DispId(133)]
		int SpaceAfterAuto { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
