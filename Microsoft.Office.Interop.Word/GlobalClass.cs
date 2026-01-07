using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200017D RID: 381
	[Guid("000209F0-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[DefaultMember("Name")]
	[TypeLibType(11)]
	[ComImport]
	public class GlobalClass : _Global, Global
	{
		// Token: 0x06001539 RID: 5433
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern GlobalClass();

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x0600153A RID: 5434
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x0600153B RID: 5435
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x0600153C RID: 5436
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x0600153D RID: 5437
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x0600153E RID: 5438
		[DispId(1)]
		public virtual extern Documents Documents { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x0600153F RID: 5439
		[DispId(2)]
		public virtual extern Windows Windows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06001540 RID: 5440
		[DispId(3)]
		public virtual extern Document ActiveDocument { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06001541 RID: 5441
		[DispId(4)]
		public virtual extern Window ActiveWindow { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06001542 RID: 5442
		[DispId(5)]
		public virtual extern Selection Selection { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06001543 RID: 5443
		[DispId(6)]
		public virtual extern object WordBasic { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06001544 RID: 5444
		// (set) Token: 0x06001545 RID: 5445
		[DispId(27)]
		public virtual extern bool PrintPreview { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06001546 RID: 5446
		[DispId(7)]
		public virtual extern RecentFiles RecentFiles { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06001547 RID: 5447
		[DispId(8)]
		public virtual extern Template NormalTemplate { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06001548 RID: 5448
		[DispId(9)]
		public virtual extern System System { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06001549 RID: 5449
		[DispId(10)]
		public virtual extern AutoCorrect AutoCorrect { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x0600154A RID: 5450
		[DispId(11)]
		public virtual extern FontNames FontNames { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x0600154B RID: 5451
		[DispId(12)]
		public virtual extern FontNames LandscapeFontNames { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x0600154C RID: 5452
		[DispId(13)]
		public virtual extern FontNames PortraitFontNames { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x0600154D RID: 5453
		[DispId(14)]
		public virtual extern Languages Languages { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x0600154E RID: 5454
		[DispId(15)]
		public virtual extern Assistant Assistant { [TypeLibFunc(64)] [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x0600154F RID: 5455
		[DispId(17)]
		public virtual extern FileConverters FileConverters { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06001550 RID: 5456
		[DispId(19)]
		public virtual extern Dialogs Dialogs { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06001551 RID: 5457
		[DispId(20)]
		public virtual extern CaptionLabels CaptionLabels { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06001552 RID: 5458
		[DispId(21)]
		public virtual extern AutoCaptions AutoCaptions { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06001553 RID: 5459
		[DispId(22)]
		public virtual extern AddIns AddIns { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06001554 RID: 5460
		[DispId(28)]
		public virtual extern Tasks Tasks { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06001555 RID: 5461
		[DispId(55)]
		public virtual extern object MacroContainer { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06001556 RID: 5462
		[DispId(57)]
		public virtual extern CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06001557 RID: 5463
		[DispId(59)]
		public virtual extern SynonymInfo SynonymInfo { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06001558 RID: 5464
		[DispId(61)]
		public virtual extern VBE VBE { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06001559 RID: 5465
		[DispId(65)]
		public virtual extern ListGalleries ListGalleries { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x0600155A RID: 5466
		// (set) Token: 0x0600155B RID: 5467
		[DispId(66)]
		public virtual extern string ActivePrinter { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x0600155C RID: 5468
		[DispId(67)]
		public virtual extern Templates Templates { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x0600155D RID: 5469
		// (set) Token: 0x0600155E RID: 5470
		[DispId(68)]
		public virtual extern object CustomizationContext { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x0600155F RID: 5471
		[DispId(69)]
		public virtual extern KeyBindings KeyBindings { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06001560 RID: 5472
		[DispId(70)]
		public virtual extern KeysBoundTo KeysBoundTo { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06001561 RID: 5473
		[DispId(71)]
		public virtual extern KeyBinding FindKey { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06001562 RID: 5474
		[DispId(93)]
		public virtual extern Options Options { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06001563 RID: 5475
		[DispId(95)]
		public virtual extern Dictionaries CustomDictionaries { [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBC RID: 3004
		// (set) Token: 0x06001564 RID: 5476
		[DispId(97)]
		public virtual extern string StatusBar { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06001565 RID: 5477
		// (set) Token: 0x06001566 RID: 5478
		[DispId(104)]
		public virtual extern bool ShowVisualBasicEditor { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06001567 RID: 5479
		[DispId(109)]
		public virtual extern bool IsObjectValid { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06001568 RID: 5480
		[DispId(110)]
		public virtual extern HangulHanjaConversionDictionaries HangulHanjaDictionaries { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001569 RID: 5481
		[DispId(305)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Repeat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x0600156A RID: 5482
		[DispId(310)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x0600156B RID: 5483
		[DispId(311)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x0600156C RID: 5484
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.BStr)] [In] string Data);

		// Token: 0x0600156D RID: 5485
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x0600156E RID: 5486
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x0600156F RID: 5487
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminateAll();

		// Token: 0x06001570 RID: 5488
		[DispId(316)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int BuildKeyCode([In] WdKey Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg4);

		// Token: 0x06001571 RID: 5489
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string KeyString([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);

		// Token: 0x06001572 RID: 5490
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06001573 RID: 5491
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06001574 RID: 5492
		[DispId(329)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Help([MarshalAs(UnmanagedType.Struct)] [In] ref object HelpType);

		// Token: 0x06001575 RID: 5493
		[DispId(345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window NewWindow();

		// Token: 0x06001576 RID: 5494
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CleanString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06001577 RID: 5495
		[DispId(355)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeFileOpenDirectory([MarshalAs(UnmanagedType.BStr)] [In] string Path);

		// Token: 0x06001578 RID: 5496
		[DispId(370)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float InchesToPoints([In] float Inches);

		// Token: 0x06001579 RID: 5497
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float CentimetersToPoints([In] float Centimeters);

		// Token: 0x0600157A RID: 5498
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float MillimetersToPoints([In] float Millimeters);

		// Token: 0x0600157B RID: 5499
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PicasToPoints([In] float Picas);

		// Token: 0x0600157C RID: 5500
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float LinesToPoints([In] float Lines);

		// Token: 0x0600157D RID: 5501
		[DispId(380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToInches([In] float Points);

		// Token: 0x0600157E RID: 5502
		[DispId(381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToCentimeters([In] float Points);

		// Token: 0x0600157F RID: 5503
		[DispId(382)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToMillimeters([In] float Points);

		// Token: 0x06001580 RID: 5504
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPicas([In] float Points);

		// Token: 0x06001581 RID: 5505
		[DispId(384)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToLines([In] float Points);

		// Token: 0x06001582 RID: 5506
		[DispId(385)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPixels([In] float Points, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x06001583 RID: 5507
		[DispId(386)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PixelsToPoints([In] float Pixels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06001584 RID: 5508
		[DispId(111)]
		public virtual extern LanguageSettings LanguageSettings { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06001585 RID: 5509
		[DispId(112)]
		public virtual extern AnswerWizard AnswerWizard { [DispId(112)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06001586 RID: 5510
		[DispId(113)]
		public virtual extern AutoCorrect AutoCorrectEmail { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06001587 RID: 5511
		[DispId(114)]
		public virtual extern ProtectedViewWindows ProtectedViewWindows { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06001588 RID: 5512
		[DispId(115)]
		public virtual extern ProtectedViewWindow ActiveProtectedViewWindow { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06001589 RID: 5513
		[DispId(116)]
		public virtual extern bool IsSandboxed { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
