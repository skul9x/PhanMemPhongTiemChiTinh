using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;
using VBIDE;

namespace Word
{
	// Token: 0x0200017D RID: 381
	[ClassInterface(0)]
	[DefaultMember("Name")]
	[Guid("000209F0-0000-0000-C000-000000000046")]
	[TypeLibType(11)]
	[ComImport]
	public class GlobalClass : _Global, Global
	{
		// Token: 0x060011AB RID: 4523
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern GlobalClass();

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060011AC RID: 4524
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x060011AD RID: 4525
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060011AE RID: 4526
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060011AF RID: 4527
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x060011B0 RID: 4528
		[DispId(1)]
		public virtual extern Documents Documents { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x060011B1 RID: 4529
		[DispId(2)]
		public virtual extern Windows Windows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x060011B2 RID: 4530
		[DispId(3)]
		public virtual extern Document ActiveDocument { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x060011B3 RID: 4531
		[DispId(4)]
		public virtual extern Window ActiveWindow { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060011B4 RID: 4532
		[DispId(5)]
		public virtual extern Selection Selection { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060011B5 RID: 4533
		[DispId(6)]
		public virtual extern object WordBasic { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x060011B6 RID: 4534
		// (set) Token: 0x060011B7 RID: 4535
		[DispId(27)]
		public virtual extern bool PrintPreview { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x060011B8 RID: 4536
		[DispId(7)]
		public virtual extern RecentFiles RecentFiles { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x060011B9 RID: 4537
		[DispId(8)]
		public virtual extern Template NormalTemplate { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x060011BA RID: 4538
		[DispId(9)]
		public virtual extern System System { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x060011BB RID: 4539
		[DispId(10)]
		public virtual extern AutoCorrect AutoCorrect { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x060011BC RID: 4540
		[DispId(11)]
		public virtual extern FontNames FontNames { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x060011BD RID: 4541
		[DispId(12)]
		public virtual extern FontNames LandscapeFontNames { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x060011BE RID: 4542
		[DispId(13)]
		public virtual extern FontNames PortraitFontNames { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x060011BF RID: 4543
		[DispId(14)]
		public virtual extern Languages Languages { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x060011C0 RID: 4544
		[DispId(15)]
		public virtual extern Assistant Assistant { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x060011C1 RID: 4545
		[DispId(17)]
		public virtual extern FileConverters FileConverters { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x060011C2 RID: 4546
		[DispId(19)]
		public virtual extern Dialogs Dialogs { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x060011C3 RID: 4547
		[DispId(20)]
		public virtual extern CaptionLabels CaptionLabels { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x060011C4 RID: 4548
		[DispId(21)]
		public virtual extern AutoCaptions AutoCaptions { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x060011C5 RID: 4549
		[DispId(22)]
		public virtual extern AddIns AddIns { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x060011C6 RID: 4550
		[DispId(28)]
		public virtual extern Tasks Tasks { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x060011C7 RID: 4551
		[DispId(55)]
		public virtual extern object MacroContainer { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x060011C8 RID: 4552
		[DispId(57)]
		public virtual extern CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x060011C9 RID: 4553
		[DispId(59)]
		public virtual extern SynonymInfo SynonymInfo { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x060011CA RID: 4554
		[DispId(61)]
		public virtual extern VBE VBE { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x060011CB RID: 4555
		[DispId(65)]
		public virtual extern ListGalleries ListGalleries { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x060011CC RID: 4556
		// (set) Token: 0x060011CD RID: 4557
		[DispId(66)]
		public virtual extern string ActivePrinter { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x060011CE RID: 4558
		[DispId(67)]
		public virtual extern Templates Templates { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x060011CF RID: 4559
		// (set) Token: 0x060011D0 RID: 4560
		[DispId(68)]
		public virtual extern object CustomizationContext { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x060011D1 RID: 4561
		[DispId(69)]
		public virtual extern KeyBindings KeyBindings { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x060011D2 RID: 4562
		[DispId(70)]
		public virtual extern KeysBoundTo KeysBoundTo { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x060011D3 RID: 4563
		[DispId(71)]
		public virtual extern KeyBinding FindKey { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x060011D4 RID: 4564
		[DispId(93)]
		public virtual extern Options Options { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060011D5 RID: 4565
		[DispId(95)]
		public virtual extern Dictionaries CustomDictionaries { [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A7 RID: 2471
		// (set) Token: 0x060011D6 RID: 4566
		[DispId(97)]
		public virtual extern string StatusBar { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060011D7 RID: 4567
		// (set) Token: 0x060011D8 RID: 4568
		[DispId(104)]
		public virtual extern bool ShowVisualBasicEditor { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060011D9 RID: 4569
		[DispId(109)]
		public virtual extern bool IsObjectValid { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060011DA RID: 4570
		[DispId(110)]
		public virtual extern HangulHanjaConversionDictionaries HangulHanjaDictionaries { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060011DB RID: 4571
		[DispId(305)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Repeat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060011DC RID: 4572
		[DispId(310)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x060011DD RID: 4573
		[DispId(311)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x060011DE RID: 4574
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.BStr)] [In] string Data);

		// Token: 0x060011DF RID: 4575
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x060011E0 RID: 4576
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x060011E1 RID: 4577
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminateAll();

		// Token: 0x060011E2 RID: 4578
		[DispId(316)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int BuildKeyCode([In] WdKey Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg4);

		// Token: 0x060011E3 RID: 4579
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string KeyString([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);

		// Token: 0x060011E4 RID: 4580
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060011E5 RID: 4581
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060011E6 RID: 4582
		[DispId(329)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Help([MarshalAs(UnmanagedType.Struct)] [In] ref object HelpType);

		// Token: 0x060011E7 RID: 4583
		[DispId(345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window NewWindow();

		// Token: 0x060011E8 RID: 4584
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CleanString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060011E9 RID: 4585
		[DispId(355)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeFileOpenDirectory([MarshalAs(UnmanagedType.BStr)] [In] string Path);

		// Token: 0x060011EA RID: 4586
		[DispId(370)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float InchesToPoints([In] float Inches);

		// Token: 0x060011EB RID: 4587
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float CentimetersToPoints([In] float Centimeters);

		// Token: 0x060011EC RID: 4588
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float MillimetersToPoints([In] float Millimeters);

		// Token: 0x060011ED RID: 4589
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PicasToPoints([In] float Picas);

		// Token: 0x060011EE RID: 4590
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float LinesToPoints([In] float Lines);

		// Token: 0x060011EF RID: 4591
		[DispId(380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToInches([In] float Points);

		// Token: 0x060011F0 RID: 4592
		[DispId(381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToCentimeters([In] float Points);

		// Token: 0x060011F1 RID: 4593
		[DispId(382)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToMillimeters([In] float Points);

		// Token: 0x060011F2 RID: 4594
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPicas([In] float Points);

		// Token: 0x060011F3 RID: 4595
		[DispId(384)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToLines([In] float Points);

		// Token: 0x060011F4 RID: 4596
		[DispId(385)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPixels([In] float Points, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x060011F5 RID: 4597
		[DispId(386)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PixelsToPoints([In] float Pixels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x060011F6 RID: 4598
		[DispId(111)]
		public virtual extern LanguageSettings LanguageSettings { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060011F7 RID: 4599
		[DispId(112)]
		public virtual extern AnswerWizard AnswerWizard { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
