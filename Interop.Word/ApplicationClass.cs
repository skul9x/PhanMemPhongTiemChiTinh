using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;
using VBIDE;

namespace Word
{
	// Token: 0x0200017F RID: 383
	[TypeLibType(2)]
	[DefaultMember("Name")]
	[ComSourceInterfaces("Word.ApplicationEvents2\0Word.ApplicationEvents\0\0")]
	[Guid("000209FF-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[ComImport]
	public class ApplicationClass : _Application, Application, ApplicationEvents2_Event, ApplicationEvents_Event
	{
		// Token: 0x060011F8 RID: 4600
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ApplicationClass();

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x060011F9 RID: 4601
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x060011FA RID: 4602
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x060011FB RID: 4603
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x060011FC RID: 4604
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x060011FD RID: 4605
		[DispId(6)]
		public virtual extern Documents Documents { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x060011FE RID: 4606
		[DispId(2)]
		public virtual extern Windows Windows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x060011FF RID: 4607
		[DispId(3)]
		public virtual extern Document ActiveDocument { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06001200 RID: 4608
		[DispId(4)]
		public virtual extern Window ActiveWindow { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06001201 RID: 4609
		[DispId(5)]
		public virtual extern Selection Selection { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06001202 RID: 4610
		[DispId(1)]
		public virtual extern object WordBasic { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06001203 RID: 4611
		[DispId(7)]
		public virtual extern RecentFiles RecentFiles { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06001204 RID: 4612
		[DispId(8)]
		public virtual extern Template NormalTemplate { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06001205 RID: 4613
		[DispId(9)]
		public virtual extern System System { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06001206 RID: 4614
		[DispId(10)]
		public virtual extern AutoCorrect AutoCorrect { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06001207 RID: 4615
		[DispId(11)]
		public virtual extern FontNames FontNames { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06001208 RID: 4616
		[DispId(12)]
		public virtual extern FontNames LandscapeFontNames { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06001209 RID: 4617
		[DispId(13)]
		public virtual extern FontNames PortraitFontNames { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x0600120A RID: 4618
		[DispId(14)]
		public virtual extern Languages Languages { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x0600120B RID: 4619
		[DispId(15)]
		public virtual extern Assistant Assistant { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x0600120C RID: 4620
		[DispId(16)]
		public virtual extern Browser Browser { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x0600120D RID: 4621
		[DispId(17)]
		public virtual extern FileConverters FileConverters { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x0600120E RID: 4622
		[DispId(18)]
		public virtual extern MailingLabel MailingLabel { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x0600120F RID: 4623
		[DispId(19)]
		public virtual extern Dialogs Dialogs { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06001210 RID: 4624
		[DispId(20)]
		public virtual extern CaptionLabels CaptionLabels { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06001211 RID: 4625
		[DispId(21)]
		public virtual extern AutoCaptions AutoCaptions { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06001212 RID: 4626
		[DispId(22)]
		public virtual extern AddIns AddIns { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06001213 RID: 4627
		// (set) Token: 0x06001214 RID: 4628
		[DispId(23)]
		public virtual extern bool Visible { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06001215 RID: 4629
		[DispId(24)]
		public virtual extern string Version { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06001216 RID: 4630
		// (set) Token: 0x06001217 RID: 4631
		[DispId(26)]
		public virtual extern bool ScreenUpdating { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06001218 RID: 4632
		// (set) Token: 0x06001219 RID: 4633
		[DispId(27)]
		public virtual extern bool PrintPreview { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x0600121A RID: 4634
		[DispId(28)]
		public virtual extern Tasks Tasks { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x0600121B RID: 4635
		// (set) Token: 0x0600121C RID: 4636
		[DispId(29)]
		public virtual extern bool DisplayStatusBar { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x0600121D RID: 4637
		[DispId(30)]
		public virtual extern bool SpecialMode { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x0600121E RID: 4638
		[DispId(33)]
		public virtual extern int UsableWidth { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x0600121F RID: 4639
		[DispId(34)]
		public virtual extern int UsableHeight { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06001220 RID: 4640
		[DispId(36)]
		public virtual extern bool MathCoprocessorAvailable { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06001221 RID: 4641
		[DispId(37)]
		public virtual extern bool MouseAvailable { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06001222 RID: 4642
		[DispId(46)]
		public virtual extern object International { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06001223 RID: 4643
		[DispId(47)]
		public virtual extern string Build { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06001224 RID: 4644
		[DispId(48)]
		public virtual extern bool CapsLock { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06001225 RID: 4645
		[DispId(49)]
		public virtual extern bool NumLock { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06001226 RID: 4646
		// (set) Token: 0x06001227 RID: 4647
		[DispId(52)]
		public virtual extern string UserName { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06001228 RID: 4648
		// (set) Token: 0x06001229 RID: 4649
		[DispId(53)]
		public virtual extern string UserInitials { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x0600122A RID: 4650
		// (set) Token: 0x0600122B RID: 4651
		[DispId(54)]
		public virtual extern string UserAddress { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x0600122C RID: 4652
		[DispId(55)]
		public virtual extern object MacroContainer { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x0600122D RID: 4653
		// (set) Token: 0x0600122E RID: 4654
		[DispId(56)]
		public virtual extern bool DisplayRecentFiles { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x0600122F RID: 4655
		[DispId(57)]
		public virtual extern CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06001230 RID: 4656
		[DispId(59)]
		public virtual extern SynonymInfo SynonymInfo { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06001231 RID: 4657
		[DispId(61)]
		public virtual extern VBE VBE { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06001232 RID: 4658
		// (set) Token: 0x06001233 RID: 4659
		[DispId(64)]
		public virtual extern string DefaultSaveFormat { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06001234 RID: 4660
		[DispId(65)]
		public virtual extern ListGalleries ListGalleries { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06001235 RID: 4661
		// (set) Token: 0x06001236 RID: 4662
		[DispId(66)]
		public virtual extern string ActivePrinter { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06001237 RID: 4663
		[DispId(67)]
		public virtual extern Templates Templates { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06001238 RID: 4664
		// (set) Token: 0x06001239 RID: 4665
		[DispId(68)]
		public virtual extern object CustomizationContext { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x0600123A RID: 4666
		[DispId(69)]
		public virtual extern KeyBindings KeyBindings { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600123B RID: 4667
		[DispId(70)]
		public virtual extern KeysBoundTo KeysBoundTo { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x0600123C RID: 4668
		[DispId(71)]
		public virtual extern KeyBinding FindKey { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x0600123D RID: 4669
		// (set) Token: 0x0600123E RID: 4670
		[DispId(80)]
		public virtual extern string Caption { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x0600123F RID: 4671
		[DispId(81)]
		public virtual extern string Path { [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06001240 RID: 4672
		// (set) Token: 0x06001241 RID: 4673
		[DispId(82)]
		public virtual extern bool DisplayScrollBars { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06001242 RID: 4674
		// (set) Token: 0x06001243 RID: 4675
		[DispId(83)]
		public virtual extern string StartupPath { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06001244 RID: 4676
		[DispId(85)]
		public virtual extern int BackgroundSavingStatus { [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06001245 RID: 4677
		[DispId(86)]
		public virtual extern int BackgroundPrintingStatus { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06001246 RID: 4678
		// (set) Token: 0x06001247 RID: 4679
		[DispId(87)]
		public virtual extern int Left { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06001248 RID: 4680
		// (set) Token: 0x06001249 RID: 4681
		[DispId(88)]
		public virtual extern int Top { [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x0600124A RID: 4682
		// (set) Token: 0x0600124B RID: 4683
		[DispId(89)]
		public virtual extern int Width { [DispId(89)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(89)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x0600124C RID: 4684
		// (set) Token: 0x0600124D RID: 4685
		[DispId(90)]
		public virtual extern int Height { [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x0600124E RID: 4686
		// (set) Token: 0x0600124F RID: 4687
		[DispId(91)]
		public virtual extern WdWindowState WindowState { [DispId(91)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(91)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06001250 RID: 4688
		// (set) Token: 0x06001251 RID: 4689
		[DispId(92)]
		public virtual extern bool DisplayAutoCompleteTips { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06001252 RID: 4690
		[DispId(93)]
		public virtual extern Options Options { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06001253 RID: 4691
		// (set) Token: 0x06001254 RID: 4692
		[DispId(94)]
		public virtual extern WdAlertLevel DisplayAlerts { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06001255 RID: 4693
		[DispId(95)]
		public virtual extern Dictionaries CustomDictionaries { [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06001256 RID: 4694
		[DispId(96)]
		public virtual extern string PathSeparator { [DispId(96)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009F6 RID: 2550
		// (set) Token: 0x06001257 RID: 4695
		[DispId(97)]
		public virtual extern string StatusBar { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06001258 RID: 4696
		[DispId(98)]
		public virtual extern bool MAPIAvailable { [DispId(98)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06001259 RID: 4697
		// (set) Token: 0x0600125A RID: 4698
		[DispId(99)]
		public virtual extern bool DisplayScreenTips { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x0600125B RID: 4699
		// (set) Token: 0x0600125C RID: 4700
		[DispId(100)]
		public virtual extern WdEnableCancelKey EnableCancelKey { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x0600125D RID: 4701
		[DispId(101)]
		public virtual extern bool UserControl { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x0600125E RID: 4702
		[DispId(103)]
		public virtual extern FileSearch FileSearch { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x0600125F RID: 4703
		[DispId(104)]
		public virtual extern WdMailSystem MailSystem { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06001260 RID: 4704
		// (set) Token: 0x06001261 RID: 4705
		[DispId(105)]
		public virtual extern string DefaultTableSeparator { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06001262 RID: 4706
		// (set) Token: 0x06001263 RID: 4707
		[DispId(106)]
		public virtual extern bool ShowVisualBasicEditor { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06001264 RID: 4708
		// (set) Token: 0x06001265 RID: 4709
		[DispId(108)]
		public virtual extern string BrowseExtraFileTypes { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06001266 RID: 4710
		[DispId(109)]
		public virtual extern bool IsObjectValid { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06001267 RID: 4711
		[DispId(110)]
		public virtual extern HangulHanjaConversionDictionaries HangulHanjaDictionaries { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06001268 RID: 4712
		[DispId(348)]
		public virtual extern MailMessage MailMessage { [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06001269 RID: 4713
		[DispId(386)]
		public virtual extern bool FocusInMailHeader { [DispId(386)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600126A RID: 4714
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Quit([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x0600126B RID: 4715
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ScreenRefresh();

		// Token: 0x0600126C RID: 4716
		[DispId(302)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x0600126D RID: 4717
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void LookupNameProperties([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x0600126E RID: 4718
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SubstituteFont([MarshalAs(UnmanagedType.BStr)] [In] string UnavailableFont, [MarshalAs(UnmanagedType.BStr)] [In] string SubstituteFont);

		// Token: 0x0600126F RID: 4719
		[DispId(305)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Repeat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x06001270 RID: 4720
		[DispId(310)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x06001271 RID: 4721
		[DispId(311)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x06001272 RID: 4722
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.BStr)] [In] string Data);

		// Token: 0x06001273 RID: 4723
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x06001274 RID: 4724
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x06001275 RID: 4725
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminateAll();

		// Token: 0x06001276 RID: 4726
		[DispId(316)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int BuildKeyCode([In] WdKey Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg4);

		// Token: 0x06001277 RID: 4727
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string KeyString([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);

		// Token: 0x06001278 RID: 4728
		[DispId(318)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OrganizerCopy([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Destination, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdOrganizerObject Object);

		// Token: 0x06001279 RID: 4729
		[DispId(319)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OrganizerDelete([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdOrganizerObject Object);

		// Token: 0x0600127A RID: 4730
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OrganizerRename([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string NewName, [In] WdOrganizerObject Object);

		// Token: 0x0600127B RID: 4731
		[DispId(321)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddAddress([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] ref Array TagID, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] ref Array Value);

		// Token: 0x0600127C RID: 4732
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetAddress([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplaySelectDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SelectDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CheckNamesDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecentAddressesChoice, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpdateRecentAddresses);

		// Token: 0x0600127D RID: 4733
		[DispId(323)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckGrammar([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x0600127E RID: 4734
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x0600127F RID: 4735
		[DispId(326)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetIgnoreAll();

		// Token: 0x06001280 RID: 4736
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06001281 RID: 4737
		[DispId(328)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GoBack();

		// Token: 0x06001282 RID: 4738
		[DispId(329)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Help([MarshalAs(UnmanagedType.Struct)] [In] ref object HelpType);

		// Token: 0x06001283 RID: 4739
		[DispId(330)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AutomaticChange();

		// Token: 0x06001284 RID: 4740
		[DispId(331)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowMe();

		// Token: 0x06001285 RID: 4741
		[DispId(332)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void HelpTool();

		// Token: 0x06001286 RID: 4742
		[DispId(345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window NewWindow();

		// Token: 0x06001287 RID: 4743
		[DispId(346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ListCommands([In] bool ListAllCommands);

		// Token: 0x06001288 RID: 4744
		[DispId(349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowClipboard();

		// Token: 0x06001289 RID: 4745
		[DispId(350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnTime([MarshalAs(UnmanagedType.Struct)] [In] ref object When, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Tolerance);

		// Token: 0x0600128A RID: 4746
		[DispId(351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void NextLetter();

		// Token: 0x0600128B RID: 4747
		[DispId(353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern short MountVolume([MarshalAs(UnmanagedType.BStr)] [In] string Zone, [MarshalAs(UnmanagedType.BStr)] [In] string Server, [MarshalAs(UnmanagedType.BStr)] [In] string Volume, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object User, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UserPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object VolumePassword);

		// Token: 0x0600128C RID: 4748
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CleanString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x0600128D RID: 4749
		[DispId(356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFax();

		// Token: 0x0600128E RID: 4750
		[DispId(357)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeFileOpenDirectory([MarshalAs(UnmanagedType.BStr)] [In] string Path);

		// Token: 0x0600128F RID: 4751
		[TypeLibFunc(64)]
		[DispId(358)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunOld([MarshalAs(UnmanagedType.BStr)] [In] string MacroName);

		// Token: 0x06001290 RID: 4752
		[DispId(359)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GoForward();

		// Token: 0x06001291 RID: 4753
		[DispId(360)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Move([In] int Left, [In] int Top);

		// Token: 0x06001292 RID: 4754
		[DispId(361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Resize([In] int Width, [In] int Height);

		// Token: 0x06001293 RID: 4755
		[DispId(370)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float InchesToPoints([In] float Inches);

		// Token: 0x06001294 RID: 4756
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float CentimetersToPoints([In] float Centimeters);

		// Token: 0x06001295 RID: 4757
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float MillimetersToPoints([In] float Millimeters);

		// Token: 0x06001296 RID: 4758
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PicasToPoints([In] float Picas);

		// Token: 0x06001297 RID: 4759
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float LinesToPoints([In] float Lines);

		// Token: 0x06001298 RID: 4760
		[DispId(380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToInches([In] float Points);

		// Token: 0x06001299 RID: 4761
		[DispId(381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToCentimeters([In] float Points);

		// Token: 0x0600129A RID: 4762
		[DispId(382)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToMillimeters([In] float Points);

		// Token: 0x0600129B RID: 4763
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPicas([In] float Points);

		// Token: 0x0600129C RID: 4764
		[DispId(384)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToLines([In] float Points);

		// Token: 0x0600129D RID: 4765
		[DispId(385)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x0600129E RID: 4766
		[DispId(387)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPixels([In] float Points, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x0600129F RID: 4767
		[DispId(388)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PixelsToPoints([In] float Pixels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x060012A0 RID: 4768
		[DispId(400)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KeyboardLatin();

		// Token: 0x060012A1 RID: 4769
		[DispId(401)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KeyboardBidi();

		// Token: 0x060012A2 RID: 4770
		[DispId(402)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ToggleKeyboard();

		// Token: 0x060012A3 RID: 4771
		[DispId(446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int Keyboard([In] int LangId = 0);

		// Token: 0x060012A4 RID: 4772
		[DispId(404)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ProductCode();

		// Token: 0x060012A5 RID: 4773
		[DispId(405)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern DefaultWebOptions DefaultWebOptions();

		// Token: 0x060012A6 RID: 4774
		[TypeLibFunc(64)]
		[DispId(407)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DiscussionSupport([MarshalAs(UnmanagedType.Struct)] [In] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] ref object cid, [MarshalAs(UnmanagedType.Struct)] [In] ref object piCSE);

		// Token: 0x060012A7 RID: 4775
		[DispId(414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetDefaultTheme([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdDocumentMedium DocumentType);

		// Token: 0x060012A8 RID: 4776
		[DispId(416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetDefaultTheme([In] WdDocumentMedium DocumentType);

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060012A9 RID: 4777
		[DispId(389)]
		public virtual extern EmailOptions EmailOptions { [DispId(389)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060012AA RID: 4778
		[DispId(391)]
		public virtual extern MsoLanguageID Language { [DispId(391)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060012AB RID: 4779
		[DispId(111)]
		public virtual extern COMAddIns COMAddIns { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x060012AC RID: 4780
		// (set) Token: 0x060012AD RID: 4781
		[DispId(112)]
		public virtual extern bool CheckLanguage { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x060012AE RID: 4782
		[DispId(403)]
		public virtual extern LanguageSettings LanguageSettings { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x060012AF RID: 4783
		[DispId(406)]
		public virtual extern bool Dummy1 { [DispId(406)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x060012B0 RID: 4784
		[DispId(409)]
		public virtual extern AnswerWizard AnswerWizard { [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x060012B1 RID: 4785
		// (set) Token: 0x060012B2 RID: 4786
		[DispId(447)]
		public virtual extern MsoFeatureInstall FeatureInstall { [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012B3 RID: 4787
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x060012B4 RID: 4788
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Run([MarshalAs(UnmanagedType.BStr)] [In] string MacroName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg30);

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060012B5 RID: 4789
		// (remove) Token: 0x060012B6 RID: 4790
		public virtual extern event ApplicationEvents2_StartupEventHandler Startup;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060012B7 RID: 4791
		// (remove) Token: 0x060012B8 RID: 4792
		public virtual extern event ApplicationEvents2_QuitEventHandler ApplicationEvents2_Event_Quit;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060012B9 RID: 4793
		// (remove) Token: 0x060012BA RID: 4794
		public virtual extern event ApplicationEvents2_DocumentChangeEventHandler DocumentChange;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060012BB RID: 4795
		// (remove) Token: 0x060012BC RID: 4796
		public virtual extern event ApplicationEvents2_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060012BD RID: 4797
		// (remove) Token: 0x060012BE RID: 4798
		public virtual extern event ApplicationEvents2_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060012BF RID: 4799
		// (remove) Token: 0x060012C0 RID: 4800
		public virtual extern event ApplicationEvents2_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060012C1 RID: 4801
		// (remove) Token: 0x060012C2 RID: 4802
		public virtual extern event ApplicationEvents2_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060012C3 RID: 4803
		// (remove) Token: 0x060012C4 RID: 4804
		public virtual extern event ApplicationEvents2_NewDocumentEventHandler NewDocument;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060012C5 RID: 4805
		// (remove) Token: 0x060012C6 RID: 4806
		public virtual extern event ApplicationEvents2_WindowActivateEventHandler WindowActivate;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060012C7 RID: 4807
		// (remove) Token: 0x060012C8 RID: 4808
		public virtual extern event ApplicationEvents2_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060012C9 RID: 4809
		// (remove) Token: 0x060012CA RID: 4810
		public virtual extern event ApplicationEvents2_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060012CB RID: 4811
		// (remove) Token: 0x060012CC RID: 4812
		public virtual extern event ApplicationEvents2_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060012CD RID: 4813
		// (remove) Token: 0x060012CE RID: 4814
		public virtual extern event ApplicationEvents2_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;
	}
}
