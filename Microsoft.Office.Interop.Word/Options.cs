using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000168 RID: 360
	[Guid("000209B7-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Options
	{
		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060011DD RID: 4573
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060011DE RID: 4574
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060011DF RID: 4575
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060011E0 RID: 4576
		// (set) Token: 0x060011E1 RID: 4577
		[DispId(1)]
		bool AllowAccentedUppercase { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060011E2 RID: 4578
		// (set) Token: 0x060011E3 RID: 4579
		[DispId(17)]
		bool WPHelp { [DispId(17)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x060011E4 RID: 4580
		// (set) Token: 0x060011E5 RID: 4581
		[DispId(18)]
		bool WPDocNavKeys { [DispId(18)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x060011E6 RID: 4582
		// (set) Token: 0x060011E7 RID: 4583
		[DispId(19)]
		bool Pagination { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x060011E8 RID: 4584
		// (set) Token: 0x060011E9 RID: 4585
		[DispId(20)]
		bool BlueScreen { [TypeLibFunc(64)] [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x060011EA RID: 4586
		// (set) Token: 0x060011EB RID: 4587
		[DispId(21)]
		bool EnableSound { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x060011EC RID: 4588
		// (set) Token: 0x060011ED RID: 4589
		[DispId(22)]
		bool ConfirmConversions { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x060011EE RID: 4590
		// (set) Token: 0x060011EF RID: 4591
		[DispId(23)]
		bool UpdateLinksAtOpen { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x060011F0 RID: 4592
		// (set) Token: 0x060011F1 RID: 4593
		[DispId(24)]
		bool SendMailAttach { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x060011F2 RID: 4594
		// (set) Token: 0x060011F3 RID: 4595
		[DispId(26)]
		WdMeasurementUnits MeasurementUnit { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x060011F4 RID: 4596
		// (set) Token: 0x060011F5 RID: 4597
		[DispId(27)]
		int ButtonFieldClicks { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x060011F6 RID: 4598
		// (set) Token: 0x060011F7 RID: 4599
		[DispId(28)]
		bool ShortMenuNames { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x060011F8 RID: 4600
		// (set) Token: 0x060011F9 RID: 4601
		[DispId(29)]
		bool RTFInClipboard { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x060011FA RID: 4602
		// (set) Token: 0x060011FB RID: 4603
		[DispId(30)]
		bool UpdateFieldsAtPrint { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x060011FC RID: 4604
		// (set) Token: 0x060011FD RID: 4605
		[DispId(31)]
		bool PrintProperties { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x060011FE RID: 4606
		// (set) Token: 0x060011FF RID: 4607
		[DispId(32)]
		bool PrintFieldCodes { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06001200 RID: 4608
		// (set) Token: 0x06001201 RID: 4609
		[DispId(33)]
		bool PrintComments { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06001202 RID: 4610
		// (set) Token: 0x06001203 RID: 4611
		[DispId(34)]
		bool PrintHiddenText { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06001204 RID: 4612
		[DispId(35)]
		bool EnvelopeFeederInstalled { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06001205 RID: 4613
		// (set) Token: 0x06001206 RID: 4614
		[DispId(36)]
		bool UpdateLinksAtPrint { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06001207 RID: 4615
		// (set) Token: 0x06001208 RID: 4616
		[DispId(37)]
		bool PrintBackground { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06001209 RID: 4617
		// (set) Token: 0x0600120A RID: 4618
		[DispId(38)]
		bool PrintDrawingObjects { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x0600120B RID: 4619
		// (set) Token: 0x0600120C RID: 4620
		[DispId(39)]
		string DefaultTray { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x0600120D RID: 4621
		// (set) Token: 0x0600120E RID: 4622
		[DispId(40)]
		int DefaultTrayID { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x0600120F RID: 4623
		// (set) Token: 0x06001210 RID: 4624
		[DispId(41)]
		bool CreateBackup { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06001211 RID: 4625
		// (set) Token: 0x06001212 RID: 4626
		[DispId(42)]
		bool AllowFastSave { [DispId(42)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06001213 RID: 4627
		// (set) Token: 0x06001214 RID: 4628
		[DispId(43)]
		bool SavePropertiesPrompt { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06001215 RID: 4629
		// (set) Token: 0x06001216 RID: 4630
		[DispId(44)]
		bool SaveNormalPrompt { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06001217 RID: 4631
		// (set) Token: 0x06001218 RID: 4632
		[DispId(45)]
		int SaveInterval { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06001219 RID: 4633
		// (set) Token: 0x0600121A RID: 4634
		[DispId(46)]
		bool BackgroundSave { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x0600121B RID: 4635
		// (set) Token: 0x0600121C RID: 4636
		[DispId(57)]
		WdInsertedTextMark InsertedTextMark { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x0600121D RID: 4637
		// (set) Token: 0x0600121E RID: 4638
		[DispId(58)]
		WdDeletedTextMark DeletedTextMark { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x0600121F RID: 4639
		// (set) Token: 0x06001220 RID: 4640
		[DispId(59)]
		WdRevisedLinesMark RevisedLinesMark { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06001221 RID: 4641
		// (set) Token: 0x06001222 RID: 4642
		[DispId(60)]
		WdColorIndex InsertedTextColor { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06001223 RID: 4643
		// (set) Token: 0x06001224 RID: 4644
		[DispId(61)]
		WdColorIndex DeletedTextColor { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06001225 RID: 4645
		// (set) Token: 0x06001226 RID: 4646
		[DispId(62)]
		WdColorIndex RevisedLinesColor { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06001227 RID: 4647
		// (set) Token: 0x06001228 RID: 4648
		[DispId(65)]
		string DefaultFilePath { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06001229 RID: 4649
		// (set) Token: 0x0600122A RID: 4650
		[DispId(66)]
		bool Overtype { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600122B RID: 4651
		// (set) Token: 0x0600122C RID: 4652
		[DispId(67)]
		bool ReplaceSelection { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600122D RID: 4653
		// (set) Token: 0x0600122E RID: 4654
		[DispId(68)]
		bool AllowDragAndDrop { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x0600122F RID: 4655
		// (set) Token: 0x06001230 RID: 4656
		[DispId(69)]
		bool AutoWordSelection { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06001231 RID: 4657
		// (set) Token: 0x06001232 RID: 4658
		[DispId(70)]
		bool INSKeyForPaste { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06001233 RID: 4659
		// (set) Token: 0x06001234 RID: 4660
		[DispId(71)]
		bool SmartCutPaste { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06001235 RID: 4661
		// (set) Token: 0x06001236 RID: 4662
		[DispId(72)]
		bool TabIndentKey { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06001237 RID: 4663
		// (set) Token: 0x06001238 RID: 4664
		[DispId(73)]
		string PictureEditor { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06001239 RID: 4665
		// (set) Token: 0x0600123A RID: 4666
		[DispId(74)]
		bool AnimateScreenMovements { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x0600123B RID: 4667
		// (set) Token: 0x0600123C RID: 4668
		[DispId(75)]
		bool VirusProtection { [TypeLibFunc(64)] [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x0600123D RID: 4669
		// (set) Token: 0x0600123E RID: 4670
		[DispId(76)]
		WdRevisedPropertiesMark RevisedPropertiesMark { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x0600123F RID: 4671
		// (set) Token: 0x06001240 RID: 4672
		[DispId(77)]
		WdColorIndex RevisedPropertiesColor { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06001241 RID: 4673
		// (set) Token: 0x06001242 RID: 4674
		[DispId(79)]
		bool SnapToGrid { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06001243 RID: 4675
		// (set) Token: 0x06001244 RID: 4676
		[DispId(80)]
		bool SnapToShapes { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06001245 RID: 4677
		// (set) Token: 0x06001246 RID: 4678
		[DispId(81)]
		float GridDistanceHorizontal { [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06001247 RID: 4679
		// (set) Token: 0x06001248 RID: 4680
		[DispId(82)]
		float GridDistanceVertical { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06001249 RID: 4681
		// (set) Token: 0x0600124A RID: 4682
		[DispId(83)]
		float GridOriginHorizontal { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x0600124B RID: 4683
		// (set) Token: 0x0600124C RID: 4684
		[DispId(84)]
		float GridOriginVertical { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x0600124D RID: 4685
		// (set) Token: 0x0600124E RID: 4686
		[DispId(86)]
		bool InlineConversion { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x0600124F RID: 4687
		// (set) Token: 0x06001250 RID: 4688
		[DispId(87)]
		bool IMEAutomaticControl { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06001251 RID: 4689
		// (set) Token: 0x06001252 RID: 4690
		[DispId(250)]
		bool AutoFormatApplyHeadings { [DispId(250)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(250)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06001253 RID: 4691
		// (set) Token: 0x06001254 RID: 4692
		[DispId(251)]
		bool AutoFormatApplyLists { [DispId(251)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(251)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06001255 RID: 4693
		// (set) Token: 0x06001256 RID: 4694
		[DispId(252)]
		bool AutoFormatApplyBulletedLists { [DispId(252)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(252)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06001257 RID: 4695
		// (set) Token: 0x06001258 RID: 4696
		[DispId(253)]
		bool AutoFormatApplyOtherParas { [DispId(253)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(253)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06001259 RID: 4697
		// (set) Token: 0x0600125A RID: 4698
		[DispId(254)]
		bool AutoFormatReplaceQuotes { [DispId(254)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(254)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x0600125B RID: 4699
		// (set) Token: 0x0600125C RID: 4700
		[DispId(255)]
		bool AutoFormatReplaceSymbols { [DispId(255)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(255)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x0600125D RID: 4701
		// (set) Token: 0x0600125E RID: 4702
		[DispId(256)]
		bool AutoFormatReplaceOrdinals { [DispId(256)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(256)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x0600125F RID: 4703
		// (set) Token: 0x06001260 RID: 4704
		[DispId(257)]
		bool AutoFormatReplaceFractions { [DispId(257)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(257)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06001261 RID: 4705
		// (set) Token: 0x06001262 RID: 4706
		[DispId(258)]
		bool AutoFormatReplacePlainTextEmphasis { [DispId(258)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(258)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06001263 RID: 4707
		// (set) Token: 0x06001264 RID: 4708
		[DispId(259)]
		bool AutoFormatPreserveStyles { [DispId(259)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(259)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06001265 RID: 4709
		// (set) Token: 0x06001266 RID: 4710
		[DispId(260)]
		bool AutoFormatAsYouTypeApplyHeadings { [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06001267 RID: 4711
		// (set) Token: 0x06001268 RID: 4712
		[DispId(261)]
		bool AutoFormatAsYouTypeApplyBorders { [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06001269 RID: 4713
		// (set) Token: 0x0600126A RID: 4714
		[DispId(262)]
		bool AutoFormatAsYouTypeApplyBulletedLists { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x0600126B RID: 4715
		// (set) Token: 0x0600126C RID: 4716
		[DispId(263)]
		bool AutoFormatAsYouTypeApplyNumberedLists { [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x0600126D RID: 4717
		// (set) Token: 0x0600126E RID: 4718
		[DispId(264)]
		bool AutoFormatAsYouTypeReplaceQuotes { [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x0600126F RID: 4719
		// (set) Token: 0x06001270 RID: 4720
		[DispId(265)]
		bool AutoFormatAsYouTypeReplaceSymbols { [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06001271 RID: 4721
		// (set) Token: 0x06001272 RID: 4722
		[DispId(266)]
		bool AutoFormatAsYouTypeReplaceOrdinals { [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06001273 RID: 4723
		// (set) Token: 0x06001274 RID: 4724
		[DispId(267)]
		bool AutoFormatAsYouTypeReplaceFractions { [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06001275 RID: 4725
		// (set) Token: 0x06001276 RID: 4726
		[DispId(268)]
		bool AutoFormatAsYouTypeReplacePlainTextEmphasis { [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06001277 RID: 4727
		// (set) Token: 0x06001278 RID: 4728
		[DispId(269)]
		bool AutoFormatAsYouTypeFormatListItemBeginning { [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06001279 RID: 4729
		// (set) Token: 0x0600127A RID: 4730
		[DispId(270)]
		bool AutoFormatAsYouTypeDefineStyles { [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x0600127B RID: 4731
		// (set) Token: 0x0600127C RID: 4732
		[DispId(271)]
		bool AutoFormatPlainTextWordMail { [DispId(271)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(271)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x0600127D RID: 4733
		// (set) Token: 0x0600127E RID: 4734
		[DispId(272)]
		bool AutoFormatAsYouTypeReplaceHyperlinks { [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x0600127F RID: 4735
		// (set) Token: 0x06001280 RID: 4736
		[DispId(273)]
		bool AutoFormatReplaceHyperlinks { [DispId(273)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(273)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06001281 RID: 4737
		// (set) Token: 0x06001282 RID: 4738
		[DispId(274)]
		WdColorIndex DefaultHighlightColorIndex { [DispId(274)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(274)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06001283 RID: 4739
		// (set) Token: 0x06001284 RID: 4740
		[DispId(275)]
		WdLineStyle DefaultBorderLineStyle { [DispId(275)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(275)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06001285 RID: 4741
		// (set) Token: 0x06001286 RID: 4742
		[DispId(276)]
		bool CheckSpellingAsYouType { [DispId(276)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(276)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06001287 RID: 4743
		// (set) Token: 0x06001288 RID: 4744
		[DispId(277)]
		bool CheckGrammarAsYouType { [DispId(277)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(277)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06001289 RID: 4745
		// (set) Token: 0x0600128A RID: 4746
		[DispId(278)]
		bool IgnoreInternetAndFileAddresses { [DispId(278)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(278)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x0600128B RID: 4747
		// (set) Token: 0x0600128C RID: 4748
		[DispId(279)]
		bool ShowReadabilityStatistics { [DispId(279)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(279)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x0600128D RID: 4749
		// (set) Token: 0x0600128E RID: 4750
		[DispId(280)]
		bool IgnoreUppercase { [DispId(280)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(280)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x0600128F RID: 4751
		// (set) Token: 0x06001290 RID: 4752
		[DispId(281)]
		bool IgnoreMixedDigits { [DispId(281)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(281)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06001291 RID: 4753
		// (set) Token: 0x06001292 RID: 4754
		[DispId(282)]
		bool SuggestFromMainDictionaryOnly { [DispId(282)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(282)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06001293 RID: 4755
		// (set) Token: 0x06001294 RID: 4756
		[DispId(283)]
		bool SuggestSpellingCorrections { [DispId(283)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(283)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06001295 RID: 4757
		// (set) Token: 0x06001296 RID: 4758
		[DispId(284)]
		WdLineWidth DefaultBorderLineWidth { [DispId(284)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(284)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06001297 RID: 4759
		// (set) Token: 0x06001298 RID: 4760
		[DispId(285)]
		bool CheckGrammarWithSpelling { [DispId(285)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(285)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06001299 RID: 4761
		// (set) Token: 0x0600129A RID: 4762
		[DispId(286)]
		WdOpenFormat DefaultOpenFormat { [DispId(286)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(286)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x0600129B RID: 4763
		// (set) Token: 0x0600129C RID: 4764
		[DispId(287)]
		bool PrintDraft { [DispId(287)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(287)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x0600129D RID: 4765
		// (set) Token: 0x0600129E RID: 4766
		[DispId(288)]
		bool PrintReverse { [DispId(288)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(288)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x0600129F RID: 4767
		// (set) Token: 0x060012A0 RID: 4768
		[DispId(289)]
		bool MapPaperSize { [DispId(289)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(289)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x060012A1 RID: 4769
		// (set) Token: 0x060012A2 RID: 4770
		[DispId(290)]
		bool AutoFormatAsYouTypeApplyTables { [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x060012A3 RID: 4771
		// (set) Token: 0x060012A4 RID: 4772
		[DispId(291)]
		bool AutoFormatApplyFirstIndents { [DispId(291)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(291)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x060012A5 RID: 4773
		// (set) Token: 0x060012A6 RID: 4774
		[DispId(294)]
		bool AutoFormatMatchParentheses { [DispId(294)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(294)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x060012A7 RID: 4775
		// (set) Token: 0x060012A8 RID: 4776
		[DispId(295)]
		bool AutoFormatReplaceFarEastDashes { [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x060012A9 RID: 4777
		// (set) Token: 0x060012AA RID: 4778
		[DispId(296)]
		bool AutoFormatDeleteAutoSpaces { [DispId(296)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(296)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x060012AB RID: 4779
		// (set) Token: 0x060012AC RID: 4780
		[DispId(297)]
		bool AutoFormatAsYouTypeApplyFirstIndents { [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x060012AD RID: 4781
		// (set) Token: 0x060012AE RID: 4782
		[DispId(298)]
		bool AutoFormatAsYouTypeApplyDates { [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x060012AF RID: 4783
		// (set) Token: 0x060012B0 RID: 4784
		[DispId(299)]
		bool AutoFormatAsYouTypeApplyClosings { [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x060012B1 RID: 4785
		// (set) Token: 0x060012B2 RID: 4786
		[DispId(300)]
		bool AutoFormatAsYouTypeMatchParentheses { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x060012B3 RID: 4787
		// (set) Token: 0x060012B4 RID: 4788
		[DispId(301)]
		bool AutoFormatAsYouTypeReplaceFarEastDashes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x060012B5 RID: 4789
		// (set) Token: 0x060012B6 RID: 4790
		[DispId(302)]
		bool AutoFormatAsYouTypeDeleteAutoSpaces { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x060012B7 RID: 4791
		// (set) Token: 0x060012B8 RID: 4792
		[DispId(303)]
		bool AutoFormatAsYouTypeInsertClosings { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x060012B9 RID: 4793
		// (set) Token: 0x060012BA RID: 4794
		[DispId(304)]
		bool AutoFormatAsYouTypeAutoLetterWizard { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x060012BB RID: 4795
		// (set) Token: 0x060012BC RID: 4796
		[DispId(305)]
		bool AutoFormatAsYouTypeInsertOvers { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x060012BD RID: 4797
		// (set) Token: 0x060012BE RID: 4798
		[DispId(306)]
		bool DisplayGridLines { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x060012BF RID: 4799
		// (set) Token: 0x060012C0 RID: 4800
		[DispId(309)]
		bool MatchFuzzyCase { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x060012C1 RID: 4801
		// (set) Token: 0x060012C2 RID: 4802
		[DispId(310)]
		bool MatchFuzzyByte { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x060012C3 RID: 4803
		// (set) Token: 0x060012C4 RID: 4804
		[DispId(311)]
		bool MatchFuzzyHiragana { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x060012C5 RID: 4805
		// (set) Token: 0x060012C6 RID: 4806
		[DispId(312)]
		bool MatchFuzzySmallKana { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x060012C7 RID: 4807
		// (set) Token: 0x060012C8 RID: 4808
		[DispId(313)]
		bool MatchFuzzyDash { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x060012C9 RID: 4809
		// (set) Token: 0x060012CA RID: 4810
		[DispId(314)]
		bool MatchFuzzyIterationMark { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x060012CB RID: 4811
		// (set) Token: 0x060012CC RID: 4812
		[DispId(315)]
		bool MatchFuzzyKanji { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x060012CD RID: 4813
		// (set) Token: 0x060012CE RID: 4814
		[DispId(316)]
		bool MatchFuzzyOldKana { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x060012CF RID: 4815
		// (set) Token: 0x060012D0 RID: 4816
		[DispId(317)]
		bool MatchFuzzyProlongedSoundMark { [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x060012D1 RID: 4817
		// (set) Token: 0x060012D2 RID: 4818
		[DispId(318)]
		bool MatchFuzzyDZ { [DispId(318)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(318)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x060012D3 RID: 4819
		// (set) Token: 0x060012D4 RID: 4820
		[DispId(319)]
		bool MatchFuzzyBV { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x060012D5 RID: 4821
		// (set) Token: 0x060012D6 RID: 4822
		[DispId(320)]
		bool MatchFuzzyTC { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x060012D7 RID: 4823
		// (set) Token: 0x060012D8 RID: 4824
		[DispId(321)]
		bool MatchFuzzyHF { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x060012D9 RID: 4825
		// (set) Token: 0x060012DA RID: 4826
		[DispId(322)]
		bool MatchFuzzyZJ { [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x060012DB RID: 4827
		// (set) Token: 0x060012DC RID: 4828
		[DispId(323)]
		bool MatchFuzzyAY { [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x060012DD RID: 4829
		// (set) Token: 0x060012DE RID: 4830
		[DispId(324)]
		bool MatchFuzzyKiKu { [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x060012DF RID: 4831
		// (set) Token: 0x060012E0 RID: 4832
		[DispId(325)]
		bool MatchFuzzyPunctuation { [DispId(325)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(325)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x060012E1 RID: 4833
		// (set) Token: 0x060012E2 RID: 4834
		[DispId(326)]
		bool MatchFuzzySpace { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x060012E3 RID: 4835
		// (set) Token: 0x060012E4 RID: 4836
		[DispId(327)]
		bool ApplyFarEastFontsToAscii { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x060012E5 RID: 4837
		// (set) Token: 0x060012E6 RID: 4838
		[DispId(328)]
		bool ConvertHighAnsiToFarEast { [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x060012E7 RID: 4839
		// (set) Token: 0x060012E8 RID: 4840
		[DispId(330)]
		bool PrintOddPagesInAscendingOrder { [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x060012E9 RID: 4841
		// (set) Token: 0x060012EA RID: 4842
		[DispId(331)]
		bool PrintEvenPagesInAscendingOrder { [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x060012EB RID: 4843
		// (set) Token: 0x060012EC RID: 4844
		[DispId(337)]
		WdColorIndex DefaultBorderColorIndex { [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x060012ED RID: 4845
		// (set) Token: 0x060012EE RID: 4846
		[DispId(338)]
		bool EnableMisusedWordsDictionary { [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x060012EF RID: 4847
		// (set) Token: 0x060012F0 RID: 4848
		[DispId(339)]
		bool AllowCombinedAuxiliaryForms { [DispId(339)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(339)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x060012F1 RID: 4849
		// (set) Token: 0x060012F2 RID: 4850
		[DispId(340)]
		bool HangulHanjaFastConversion { [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x060012F3 RID: 4851
		// (set) Token: 0x060012F4 RID: 4852
		[DispId(341)]
		bool CheckHangulEndings { [DispId(341)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(341)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x060012F5 RID: 4853
		// (set) Token: 0x060012F6 RID: 4854
		[DispId(342)]
		bool EnableHangulHanjaRecentOrdering { [DispId(342)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(342)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x060012F7 RID: 4855
		// (set) Token: 0x060012F8 RID: 4856
		[DispId(343)]
		WdMultipleWordConversionsMode MultipleWordConversionsMode { [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012F9 RID: 4857
		[TypeLibFunc(64)]
		[DispId(333)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWPHelpOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CommandKeyHelp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocNavigationKeys, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MouseSimulation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DemoGuidance, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DemoSpeed, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HelpType);

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x060012FA RID: 4858
		// (set) Token: 0x060012FB RID: 4859
		[DispId(344)]
		WdColor DefaultBorderColor { [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x060012FC RID: 4860
		// (set) Token: 0x060012FD RID: 4861
		[DispId(345)]
		bool AllowPixelUnits { [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x060012FE RID: 4862
		// (set) Token: 0x060012FF RID: 4863
		[DispId(346)]
		bool UseCharacterUnit { [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06001300 RID: 4864
		// (set) Token: 0x06001301 RID: 4865
		[DispId(347)]
		bool AllowCompoundNounProcessing { [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06001302 RID: 4866
		// (set) Token: 0x06001303 RID: 4867
		[DispId(399)]
		bool AutoKeyboardSwitching { [DispId(399)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(399)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06001304 RID: 4868
		// (set) Token: 0x06001305 RID: 4869
		[DispId(400)]
		WdDocumentViewDirection DocumentViewDirection { [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06001306 RID: 4870
		// (set) Token: 0x06001307 RID: 4871
		[DispId(401)]
		WdArabicNumeral ArabicNumeral { [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06001308 RID: 4872
		// (set) Token: 0x06001309 RID: 4873
		[DispId(402)]
		WdMonthNames MonthNames { [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x0600130A RID: 4874
		// (set) Token: 0x0600130B RID: 4875
		[DispId(403)]
		WdCursorMovement CursorMovement { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x0600130C RID: 4876
		// (set) Token: 0x0600130D RID: 4877
		[DispId(404)]
		WdVisualSelection VisualSelection { [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x0600130E RID: 4878
		// (set) Token: 0x0600130F RID: 4879
		[DispId(405)]
		bool ShowDiacritics { [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06001310 RID: 4880
		// (set) Token: 0x06001311 RID: 4881
		[DispId(406)]
		bool ShowControlCharacters { [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06001312 RID: 4882
		// (set) Token: 0x06001313 RID: 4883
		[DispId(407)]
		bool AddControlCharacters { [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06001314 RID: 4884
		// (set) Token: 0x06001315 RID: 4885
		[DispId(408)]
		bool AddBiDirectionalMarksWhenSavingTextFile { [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06001316 RID: 4886
		// (set) Token: 0x06001317 RID: 4887
		[DispId(409)]
		bool StrictInitialAlefHamza { [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06001318 RID: 4888
		// (set) Token: 0x06001319 RID: 4889
		[DispId(410)]
		bool StrictFinalYaa { [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x0600131A RID: 4890
		// (set) Token: 0x0600131B RID: 4891
		[DispId(411)]
		WdHebSpellStart HebrewMode { [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x0600131C RID: 4892
		// (set) Token: 0x0600131D RID: 4893
		[DispId(412)]
		WdAraSpeller ArabicMode { [DispId(412)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(412)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x0600131E RID: 4894
		// (set) Token: 0x0600131F RID: 4895
		[DispId(413)]
		bool AllowClickAndTypeMouse { [DispId(413)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(413)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06001320 RID: 4896
		// (set) Token: 0x06001321 RID: 4897
		[DispId(415)]
		bool UseGermanSpellingReform { [DispId(415)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(415)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06001322 RID: 4898
		// (set) Token: 0x06001323 RID: 4899
		[DispId(418)]
		WdHighAnsiText InterpretHighAnsi { [DispId(418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06001324 RID: 4900
		// (set) Token: 0x06001325 RID: 4901
		[DispId(419)]
		bool AddHebDoubleQuote { [DispId(419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06001326 RID: 4902
		// (set) Token: 0x06001327 RID: 4903
		[DispId(420)]
		bool UseDiffDiacColor { [DispId(420)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(420)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06001328 RID: 4904
		// (set) Token: 0x06001329 RID: 4905
		[DispId(421)]
		WdColor DiacriticColorVal { [DispId(421)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(421)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x0600132A RID: 4906
		// (set) Token: 0x0600132B RID: 4907
		[DispId(423)]
		bool OptimizeForWord97byDefault { [DispId(423)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(423)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x0600132C RID: 4908
		// (set) Token: 0x0600132D RID: 4909
		[DispId(424)]
		bool LocalNetworkFile { [DispId(424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x0600132E RID: 4910
		// (set) Token: 0x0600132F RID: 4911
		[DispId(425)]
		bool TypeNReplace { [DispId(425)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(425)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06001330 RID: 4912
		// (set) Token: 0x06001331 RID: 4913
		[DispId(426)]
		bool SequenceCheck { [DispId(426)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(426)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06001332 RID: 4914
		// (set) Token: 0x06001333 RID: 4915
		[DispId(427)]
		bool BackgroundOpen { [TypeLibFunc(64)] [DispId(427)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(427)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06001334 RID: 4916
		// (set) Token: 0x06001335 RID: 4917
		[DispId(428)]
		bool DisableFeaturesbyDefault { [DispId(428)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(428)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06001336 RID: 4918
		// (set) Token: 0x06001337 RID: 4919
		[DispId(429)]
		bool PasteAdjustWordSpacing { [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06001338 RID: 4920
		// (set) Token: 0x06001339 RID: 4921
		[DispId(430)]
		bool PasteAdjustParagraphSpacing { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x0600133A RID: 4922
		// (set) Token: 0x0600133B RID: 4923
		[DispId(431)]
		bool PasteAdjustTableFormatting { [DispId(431)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(431)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x0600133C RID: 4924
		// (set) Token: 0x0600133D RID: 4925
		[DispId(432)]
		bool PasteSmartStyleBehavior { [DispId(432)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(432)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x0600133E RID: 4926
		// (set) Token: 0x0600133F RID: 4927
		[DispId(433)]
		bool PasteMergeFromPPT { [DispId(433)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(433)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06001340 RID: 4928
		// (set) Token: 0x06001341 RID: 4929
		[DispId(434)]
		bool PasteMergeFromXL { [DispId(434)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(434)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06001342 RID: 4930
		// (set) Token: 0x06001343 RID: 4931
		[DispId(435)]
		bool CtrlClickHyperlinkToOpen { [DispId(435)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(435)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06001344 RID: 4932
		// (set) Token: 0x06001345 RID: 4933
		[DispId(436)]
		WdWrapTypeMerged PictureWrapType { [DispId(436)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(436)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06001346 RID: 4934
		// (set) Token: 0x06001347 RID: 4935
		[DispId(437)]
		WdDisableFeaturesIntroducedAfter DisableFeaturesIntroducedAfterbyDefault { [DispId(437)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(437)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06001348 RID: 4936
		// (set) Token: 0x06001349 RID: 4937
		[DispId(438)]
		bool PasteSmartCutPaste { [DispId(438)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(438)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x0600134A RID: 4938
		// (set) Token: 0x0600134B RID: 4939
		[DispId(439)]
		bool DisplayPasteOptions { [DispId(439)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(439)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x0600134C RID: 4940
		// (set) Token: 0x0600134D RID: 4941
		[DispId(441)]
		bool PromptUpdateStyle { [DispId(441)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(441)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x0600134E RID: 4942
		// (set) Token: 0x0600134F RID: 4943
		[DispId(442)]
		string DefaultEPostageApp { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06001350 RID: 4944
		// (set) Token: 0x06001351 RID: 4945
		[DispId(443)]
		MsoEncoding DefaultTextEncoding { [DispId(443)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(443)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06001352 RID: 4946
		// (set) Token: 0x06001353 RID: 4947
		[DispId(444)]
		bool LabelSmartTags { [DispId(444)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(444)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06001354 RID: 4948
		// (set) Token: 0x06001355 RID: 4949
		[DispId(445)]
		bool DisplaySmartTagButtons { [TypeLibFunc(64)] [DispId(445)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(445)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06001356 RID: 4950
		// (set) Token: 0x06001357 RID: 4951
		[DispId(446)]
		bool WarnBeforeSavingPrintingSendingMarkup { [DispId(446)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(446)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06001358 RID: 4952
		// (set) Token: 0x06001359 RID: 4953
		[DispId(447)]
		bool StoreRSIDOnSave { [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600135A RID: 4954
		// (set) Token: 0x0600135B RID: 4955
		[DispId(448)]
		bool ShowFormatError { [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x0600135C RID: 4956
		// (set) Token: 0x0600135D RID: 4957
		[DispId(449)]
		bool FormatScanning { [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x0600135E RID: 4958
		// (set) Token: 0x0600135F RID: 4959
		[DispId(450)]
		bool PasteMergeLists { [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06001360 RID: 4960
		// (set) Token: 0x06001361 RID: 4961
		[DispId(451)]
		bool AutoCreateNewDrawings { [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06001362 RID: 4962
		// (set) Token: 0x06001363 RID: 4963
		[DispId(452)]
		bool SmartParaSelection { [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06001364 RID: 4964
		// (set) Token: 0x06001365 RID: 4965
		[DispId(453)]
		WdRevisionsBalloonPrintOrientation RevisionsBalloonPrintOrientation { [DispId(453)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(453)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06001366 RID: 4966
		// (set) Token: 0x06001367 RID: 4967
		[DispId(454)]
		WdColorIndex CommentsColor { [DispId(454)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(454)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06001368 RID: 4968
		// (set) Token: 0x06001369 RID: 4969
		[DispId(455)]
		bool PrintXMLTag { [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x0600136A RID: 4970
		// (set) Token: 0x0600136B RID: 4971
		[DispId(456)]
		bool PrintBackgrounds { [DispId(456)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(456)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x0600136C RID: 4972
		// (set) Token: 0x0600136D RID: 4973
		[DispId(457)]
		bool AllowReadingMode { [DispId(457)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(457)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600136E RID: 4974
		// (set) Token: 0x0600136F RID: 4975
		[DispId(458)]
		bool ShowMarkupOpenSave { [DispId(458)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(458)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06001370 RID: 4976
		// (set) Token: 0x06001371 RID: 4977
		[DispId(459)]
		bool SmartCursoring { [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06001372 RID: 4978
		// (set) Token: 0x06001373 RID: 4979
		[DispId(460)]
		WdMoveToTextMark MoveToTextMark { [DispId(460)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(460)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06001374 RID: 4980
		// (set) Token: 0x06001375 RID: 4981
		[DispId(461)]
		WdMoveFromTextMark MoveFromTextMark { [DispId(461)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(461)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06001376 RID: 4982
		// (set) Token: 0x06001377 RID: 4983
		[DispId(462)]
		string BibliographyStyle { [DispId(462)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(462)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06001378 RID: 4984
		// (set) Token: 0x06001379 RID: 4985
		[DispId(463)]
		string BibliographySort { [DispId(463)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(463)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x0600137A RID: 4986
		// (set) Token: 0x0600137B RID: 4987
		[DispId(464)]
		WdCellColor InsertedCellColor { [DispId(464)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(464)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x0600137C RID: 4988
		// (set) Token: 0x0600137D RID: 4989
		[DispId(465)]
		WdCellColor DeletedCellColor { [DispId(465)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(465)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x0600137E RID: 4990
		// (set) Token: 0x0600137F RID: 4991
		[DispId(466)]
		WdCellColor MergedCellColor { [DispId(466)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(466)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06001380 RID: 4992
		// (set) Token: 0x06001381 RID: 4993
		[DispId(467)]
		WdCellColor SplitCellColor { [DispId(467)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(467)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06001382 RID: 4994
		// (set) Token: 0x06001383 RID: 4995
		[DispId(468)]
		bool ShowSelectionFloaties { [DispId(468)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(468)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06001384 RID: 4996
		// (set) Token: 0x06001385 RID: 4997
		[DispId(469)]
		bool ShowMenuFloaties { [DispId(469)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(469)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06001386 RID: 4998
		// (set) Token: 0x06001387 RID: 4999
		[DispId(470)]
		bool ShowDevTools { [DispId(470)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(470)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06001388 RID: 5000
		// (set) Token: 0x06001389 RID: 5001
		[DispId(472)]
		bool EnableLivePreview { [DispId(472)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(472)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x0600138A RID: 5002
		// (set) Token: 0x0600138B RID: 5003
		[DispId(474)]
		bool OMathAutoBuildUp { [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x0600138C RID: 5004
		// (set) Token: 0x0600138D RID: 5005
		[DispId(476)]
		bool AlwaysUseClearType { [DispId(476)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(476)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x0600138E RID: 5006
		// (set) Token: 0x0600138F RID: 5007
		[DispId(477)]
		WdPasteOptions PasteFormatWithinDocument { [DispId(477)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(477)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06001390 RID: 5008
		// (set) Token: 0x06001391 RID: 5009
		[DispId(478)]
		WdPasteOptions PasteFormatBetweenDocuments { [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06001392 RID: 5010
		// (set) Token: 0x06001393 RID: 5011
		[DispId(479)]
		WdPasteOptions PasteFormatBetweenStyledDocuments { [DispId(479)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(479)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06001394 RID: 5012
		// (set) Token: 0x06001395 RID: 5013
		[DispId(480)]
		WdPasteOptions PasteFormatFromExternalSource { [DispId(480)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(480)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06001396 RID: 5014
		// (set) Token: 0x06001397 RID: 5015
		[DispId(481)]
		bool PasteOptionKeepBulletsAndNumbers { [DispId(481)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(481)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06001398 RID: 5016
		// (set) Token: 0x06001399 RID: 5017
		[DispId(482)]
		bool INSKeyForOvertype { [DispId(482)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(482)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x0600139A RID: 5018
		// (set) Token: 0x0600139B RID: 5019
		[DispId(483)]
		bool RepeatWord { [DispId(483)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(483)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x0600139C RID: 5020
		// (set) Token: 0x0600139D RID: 5021
		[DispId(484)]
		WdFrenchSpeller FrenchReform { [DispId(484)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(484)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x0600139E RID: 5022
		// (set) Token: 0x0600139F RID: 5023
		[DispId(485)]
		bool ContextualSpeller { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060013A0 RID: 5024
		// (set) Token: 0x060013A1 RID: 5025
		[DispId(486)]
		WdColorIndex MoveToTextColor { [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060013A2 RID: 5026
		// (set) Token: 0x060013A3 RID: 5027
		[DispId(487)]
		WdColorIndex MoveFromTextColor { [DispId(487)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(487)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060013A4 RID: 5028
		// (set) Token: 0x060013A5 RID: 5029
		[DispId(488)]
		bool OMathCopyLF { [DispId(488)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(488)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x060013A6 RID: 5030
		// (set) Token: 0x060013A7 RID: 5031
		[DispId(489)]
		bool UseNormalStyleForList { [DispId(489)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(489)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060013A8 RID: 5032
		// (set) Token: 0x060013A9 RID: 5033
		[DispId(490)]
		bool AllowOpenInDraftView { [DispId(490)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(490)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060013AA RID: 5034
		// (set) Token: 0x060013AB RID: 5035
		[DispId(492)]
		bool EnableLegacyIMEMode { [DispId(492)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(492)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060013AC RID: 5036
		// (set) Token: 0x060013AD RID: 5037
		[DispId(493)]
		bool DoNotPromptForConvert { [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060013AE RID: 5038
		// (set) Token: 0x060013AF RID: 5039
		[DispId(494)]
		bool PrecisePositioning { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060013B0 RID: 5040
		// (set) Token: 0x060013B1 RID: 5041
		[DispId(495)]
		WdUpdateStyleListBehavior UpdateStyleListBehavior { [DispId(495)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(495)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060013B2 RID: 5042
		// (set) Token: 0x060013B3 RID: 5043
		[DispId(496)]
		bool StrictTaaMarboota { [DispId(496)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(496)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x060013B4 RID: 5044
		// (set) Token: 0x060013B5 RID: 5045
		[DispId(497)]
		bool StrictRussianE { [DispId(497)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(497)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x060013B6 RID: 5046
		// (set) Token: 0x060013B7 RID: 5047
		[DispId(498)]
		WdSpanishSpeller SpanishMode { [DispId(498)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(498)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x060013B8 RID: 5048
		// (set) Token: 0x060013B9 RID: 5049
		[DispId(501)]
		WdPortugueseReform PortugalReform { [DispId(501)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(501)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x060013BA RID: 5050
		// (set) Token: 0x060013BB RID: 5051
		[DispId(502)]
		WdPortugueseReform BrazilReform { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x060013BC RID: 5052
		// (set) Token: 0x060013BD RID: 5053
		[DispId(503)]
		bool UpdateFieldsWithTrackedChangesAtPrint { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
