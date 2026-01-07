using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200017F RID: 383
	[ComSourceInterfaces("Microsoft.Office.Interop.Word.ApplicationEvents4\0Microsoft.Office.Interop.Word.ApplicationEvents\0Microsoft.Office.Interop.Word.ApplicationEvents2\0Microsoft.Office.Interop.Word.ApplicationEvents3\0\0")]
	[Guid("000209FF-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[DefaultMember("Name")]
	[ComImport]
	public class ApplicationClass : _Application, Application, ApplicationEvents4_Event, ApplicationEvents_Event, ApplicationEvents2_Event, ApplicationEvents3_Event
	{
		// Token: 0x0600158A RID: 5514
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ApplicationClass();

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x0600158B RID: 5515
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x0600158C RID: 5516
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x0600158D RID: 5517
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x0600158E RID: 5518
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x0600158F RID: 5519
		[DispId(6)]
		public virtual extern Documents Documents { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06001590 RID: 5520
		[DispId(2)]
		public virtual extern Windows Windows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06001591 RID: 5521
		[DispId(3)]
		public virtual extern Document ActiveDocument { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06001592 RID: 5522
		[DispId(4)]
		public virtual extern Window ActiveWindow { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06001593 RID: 5523
		[DispId(5)]
		public virtual extern Selection Selection { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06001594 RID: 5524
		[DispId(1)]
		public virtual extern object WordBasic { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06001595 RID: 5525
		[DispId(7)]
		public virtual extern RecentFiles RecentFiles { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06001596 RID: 5526
		[DispId(8)]
		public virtual extern Template NormalTemplate { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06001597 RID: 5527
		[DispId(9)]
		public virtual extern System System { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06001598 RID: 5528
		[DispId(10)]
		public virtual extern AutoCorrect AutoCorrect { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06001599 RID: 5529
		[DispId(11)]
		public virtual extern FontNames FontNames { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x0600159A RID: 5530
		[DispId(12)]
		public virtual extern FontNames LandscapeFontNames { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x0600159B RID: 5531
		[DispId(13)]
		public virtual extern FontNames PortraitFontNames { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x0600159C RID: 5532
		[DispId(14)]
		public virtual extern Languages Languages { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x0600159D RID: 5533
		[DispId(15)]
		public virtual extern Assistant Assistant { [DispId(15)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x0600159E RID: 5534
		[DispId(16)]
		public virtual extern Browser Browser { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x0600159F RID: 5535
		[DispId(17)]
		public virtual extern FileConverters FileConverters { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x060015A0 RID: 5536
		[DispId(18)]
		public virtual extern MailingLabel MailingLabel { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x060015A1 RID: 5537
		[DispId(19)]
		public virtual extern Dialogs Dialogs { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x060015A2 RID: 5538
		[DispId(20)]
		public virtual extern CaptionLabels CaptionLabels { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x060015A3 RID: 5539
		[DispId(21)]
		public virtual extern AutoCaptions AutoCaptions { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x060015A4 RID: 5540
		[DispId(22)]
		public virtual extern AddIns AddIns { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x060015A5 RID: 5541
		// (set) Token: 0x060015A6 RID: 5542
		[DispId(23)]
		public virtual extern bool Visible { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x060015A7 RID: 5543
		[DispId(24)]
		public virtual extern string Version { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x060015A8 RID: 5544
		// (set) Token: 0x060015A9 RID: 5545
		[DispId(26)]
		public virtual extern bool ScreenUpdating { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x060015AA RID: 5546
		// (set) Token: 0x060015AB RID: 5547
		[DispId(27)]
		public virtual extern bool PrintPreview { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060015AC RID: 5548
		[DispId(28)]
		public virtual extern Tasks Tasks { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060015AD RID: 5549
		// (set) Token: 0x060015AE RID: 5550
		[DispId(29)]
		public virtual extern bool DisplayStatusBar { [DispId(29)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060015AF RID: 5551
		[DispId(30)]
		public virtual extern bool SpecialMode { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060015B0 RID: 5552
		[DispId(33)]
		public virtual extern int UsableWidth { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x060015B1 RID: 5553
		[DispId(34)]
		public virtual extern int UsableHeight { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x060015B2 RID: 5554
		[DispId(36)]
		public virtual extern bool MathCoprocessorAvailable { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x060015B3 RID: 5555
		[DispId(37)]
		public virtual extern bool MouseAvailable { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x060015B4 RID: 5556
		[DispId(46)]
		public virtual extern object International { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060015B5 RID: 5557
		[DispId(47)]
		public virtual extern string Build { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060015B6 RID: 5558
		[DispId(48)]
		public virtual extern bool CapsLock { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060015B7 RID: 5559
		[DispId(49)]
		public virtual extern bool NumLock { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060015B8 RID: 5560
		// (set) Token: 0x060015B9 RID: 5561
		[DispId(52)]
		public virtual extern string UserName { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060015BA RID: 5562
		// (set) Token: 0x060015BB RID: 5563
		[DispId(53)]
		public virtual extern string UserInitials { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x060015BC RID: 5564
		// (set) Token: 0x060015BD RID: 5565
		[DispId(54)]
		public virtual extern string UserAddress { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060015BE RID: 5566
		[DispId(55)]
		public virtual extern object MacroContainer { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060015BF RID: 5567
		// (set) Token: 0x060015C0 RID: 5568
		[DispId(56)]
		public virtual extern bool DisplayRecentFiles { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060015C1 RID: 5569
		[DispId(57)]
		public virtual extern CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060015C2 RID: 5570
		[DispId(59)]
		public virtual extern SynonymInfo SynonymInfo { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060015C3 RID: 5571
		[DispId(61)]
		public virtual extern VBE VBE { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060015C4 RID: 5572
		// (set) Token: 0x060015C5 RID: 5573
		[DispId(64)]
		public virtual extern string DefaultSaveFormat { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060015C6 RID: 5574
		[DispId(65)]
		public virtual extern ListGalleries ListGalleries { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060015C7 RID: 5575
		// (set) Token: 0x060015C8 RID: 5576
		[DispId(66)]
		public virtual extern string ActivePrinter { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060015C9 RID: 5577
		[DispId(67)]
		public virtual extern Templates Templates { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060015CA RID: 5578
		// (set) Token: 0x060015CB RID: 5579
		[DispId(68)]
		public virtual extern object CustomizationContext { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060015CC RID: 5580
		[DispId(69)]
		public virtual extern KeyBindings KeyBindings { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060015CD RID: 5581
		[DispId(70)]
		public virtual extern KeysBoundTo KeysBoundTo { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060015CE RID: 5582
		[DispId(71)]
		public virtual extern KeyBinding FindKey { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x060015CF RID: 5583
		// (set) Token: 0x060015D0 RID: 5584
		[DispId(80)]
		public virtual extern string Caption { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x060015D1 RID: 5585
		[DispId(81)]
		public virtual extern string Path { [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x060015D2 RID: 5586
		// (set) Token: 0x060015D3 RID: 5587
		[DispId(82)]
		public virtual extern bool DisplayScrollBars { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x060015D4 RID: 5588
		// (set) Token: 0x060015D5 RID: 5589
		[DispId(83)]
		public virtual extern string StartupPath { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x060015D6 RID: 5590
		[DispId(85)]
		public virtual extern int BackgroundSavingStatus { [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x060015D7 RID: 5591
		[DispId(86)]
		public virtual extern int BackgroundPrintingStatus { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x060015D8 RID: 5592
		// (set) Token: 0x060015D9 RID: 5593
		[DispId(87)]
		public virtual extern int Left { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x060015DA RID: 5594
		// (set) Token: 0x060015DB RID: 5595
		[DispId(88)]
		public virtual extern int Top { [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x060015DC RID: 5596
		// (set) Token: 0x060015DD RID: 5597
		[DispId(89)]
		public virtual extern int Width { [DispId(89)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(89)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x060015DE RID: 5598
		// (set) Token: 0x060015DF RID: 5599
		[DispId(90)]
		public virtual extern int Height { [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x060015E0 RID: 5600
		// (set) Token: 0x060015E1 RID: 5601
		[DispId(91)]
		public virtual extern WdWindowState WindowState { [DispId(91)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(91)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x060015E2 RID: 5602
		// (set) Token: 0x060015E3 RID: 5603
		[DispId(92)]
		public virtual extern bool DisplayAutoCompleteTips { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x060015E4 RID: 5604
		[DispId(93)]
		public virtual extern Options Options { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x060015E5 RID: 5605
		// (set) Token: 0x060015E6 RID: 5606
		[DispId(94)]
		public virtual extern WdAlertLevel DisplayAlerts { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x060015E7 RID: 5607
		[DispId(95)]
		public virtual extern Dictionaries CustomDictionaries { [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x060015E8 RID: 5608
		[DispId(96)]
		public virtual extern string PathSeparator { [DispId(96)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C0F RID: 3087
		// (set) Token: 0x060015E9 RID: 5609
		[DispId(97)]
		public virtual extern string StatusBar { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x060015EA RID: 5610
		[DispId(98)]
		public virtual extern bool MAPIAvailable { [DispId(98)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x060015EB RID: 5611
		// (set) Token: 0x060015EC RID: 5612
		[DispId(99)]
		public virtual extern bool DisplayScreenTips { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x060015ED RID: 5613
		// (set) Token: 0x060015EE RID: 5614
		[DispId(100)]
		public virtual extern WdEnableCancelKey EnableCancelKey { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x060015EF RID: 5615
		[DispId(101)]
		public virtual extern bool UserControl { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x060015F0 RID: 5616
		[DispId(103)]
		public virtual extern FileSearch FileSearch { [DispId(103)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x060015F1 RID: 5617
		[DispId(104)]
		public virtual extern WdMailSystem MailSystem { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x060015F2 RID: 5618
		// (set) Token: 0x060015F3 RID: 5619
		[DispId(105)]
		public virtual extern string DefaultTableSeparator { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x060015F4 RID: 5620
		// (set) Token: 0x060015F5 RID: 5621
		[DispId(106)]
		public virtual extern bool ShowVisualBasicEditor { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x060015F6 RID: 5622
		// (set) Token: 0x060015F7 RID: 5623
		[DispId(108)]
		public virtual extern string BrowseExtraFileTypes { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060015F8 RID: 5624
		[DispId(109)]
		public virtual extern bool IsObjectValid { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x060015F9 RID: 5625
		[DispId(110)]
		public virtual extern HangulHanjaConversionDictionaries HangulHanjaDictionaries { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060015FA RID: 5626
		[DispId(348)]
		public virtual extern MailMessage MailMessage { [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x060015FB RID: 5627
		[DispId(386)]
		public virtual extern bool FocusInMailHeader { [DispId(386)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060015FC RID: 5628
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Quit([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x060015FD RID: 5629
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ScreenRefresh();

		// Token: 0x060015FE RID: 5630
		[TypeLibFunc(64)]
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x060015FF RID: 5631
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void LookupNameProperties([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06001600 RID: 5632
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SubstituteFont([MarshalAs(UnmanagedType.BStr)] [In] string UnavailableFont, [MarshalAs(UnmanagedType.BStr)] [In] string SubstituteFont);

		// Token: 0x06001601 RID: 5633
		[DispId(305)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Repeat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x06001602 RID: 5634
		[DispId(310)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x06001603 RID: 5635
		[DispId(311)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x06001604 RID: 5636
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.BStr)] [In] string Data);

		// Token: 0x06001605 RID: 5637
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x06001606 RID: 5638
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x06001607 RID: 5639
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminateAll();

		// Token: 0x06001608 RID: 5640
		[DispId(316)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int BuildKeyCode([In] WdKey Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg4);

		// Token: 0x06001609 RID: 5641
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string KeyString([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);

		// Token: 0x0600160A RID: 5642
		[DispId(318)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OrganizerCopy([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Destination, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdOrganizerObject Object);

		// Token: 0x0600160B RID: 5643
		[DispId(319)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OrganizerDelete([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdOrganizerObject Object);

		// Token: 0x0600160C RID: 5644
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OrganizerRename([MarshalAs(UnmanagedType.BStr)] [In] string Source, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string NewName, [In] WdOrganizerObject Object);

		// Token: 0x0600160D RID: 5645
		[DispId(321)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddAddress([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] ref Array TagID, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] [In] ref Array Value);

		// Token: 0x0600160E RID: 5646
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetAddress([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplaySelectDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SelectDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CheckNamesDialog, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecentAddressesChoice, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpdateRecentAddresses);

		// Token: 0x0600160F RID: 5647
		[DispId(323)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckGrammar([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06001610 RID: 5648
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06001611 RID: 5649
		[DispId(326)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetIgnoreAll();

		// Token: 0x06001612 RID: 5650
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x06001613 RID: 5651
		[DispId(328)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GoBack();

		// Token: 0x06001614 RID: 5652
		[DispId(329)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Help([MarshalAs(UnmanagedType.Struct)] [In] ref object HelpType);

		// Token: 0x06001615 RID: 5653
		[DispId(330)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AutomaticChange();

		// Token: 0x06001616 RID: 5654
		[DispId(331)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowMe();

		// Token: 0x06001617 RID: 5655
		[DispId(332)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void HelpTool();

		// Token: 0x06001618 RID: 5656
		[DispId(345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window NewWindow();

		// Token: 0x06001619 RID: 5657
		[DispId(346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ListCommands([In] bool ListAllCommands);

		// Token: 0x0600161A RID: 5658
		[DispId(349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowClipboard();

		// Token: 0x0600161B RID: 5659
		[DispId(350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnTime([MarshalAs(UnmanagedType.Struct)] [In] ref object When, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Tolerance);

		// Token: 0x0600161C RID: 5660
		[DispId(351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void NextLetter();

		// Token: 0x0600161D RID: 5661
		[TypeLibFunc(64)]
		[DispId(353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern short MountVolume([MarshalAs(UnmanagedType.BStr)] [In] string Zone, [MarshalAs(UnmanagedType.BStr)] [In] string Server, [MarshalAs(UnmanagedType.BStr)] [In] string Volume, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object User, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UserPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object VolumePassword);

		// Token: 0x0600161E RID: 5662
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CleanString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x0600161F RID: 5663
		[TypeLibFunc(64)]
		[DispId(356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFax();

		// Token: 0x06001620 RID: 5664
		[DispId(357)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeFileOpenDirectory([MarshalAs(UnmanagedType.BStr)] [In] string Path);

		// Token: 0x06001621 RID: 5665
		[DispId(358)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunOld([MarshalAs(UnmanagedType.BStr)] [In] string MacroName);

		// Token: 0x06001622 RID: 5666
		[DispId(359)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GoForward();

		// Token: 0x06001623 RID: 5667
		[DispId(360)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Move([In] int Left, [In] int Top);

		// Token: 0x06001624 RID: 5668
		[DispId(361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Resize([In] int Width, [In] int Height);

		// Token: 0x06001625 RID: 5669
		[DispId(370)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float InchesToPoints([In] float Inches);

		// Token: 0x06001626 RID: 5670
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float CentimetersToPoints([In] float Centimeters);

		// Token: 0x06001627 RID: 5671
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float MillimetersToPoints([In] float Millimeters);

		// Token: 0x06001628 RID: 5672
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PicasToPoints([In] float Picas);

		// Token: 0x06001629 RID: 5673
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float LinesToPoints([In] float Lines);

		// Token: 0x0600162A RID: 5674
		[DispId(380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToInches([In] float Points);

		// Token: 0x0600162B RID: 5675
		[DispId(381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToCentimeters([In] float Points);

		// Token: 0x0600162C RID: 5676
		[DispId(382)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToMillimeters([In] float Points);

		// Token: 0x0600162D RID: 5677
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPicas([In] float Points);

		// Token: 0x0600162E RID: 5678
		[DispId(384)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToLines([In] float Points);

		// Token: 0x0600162F RID: 5679
		[DispId(385)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x06001630 RID: 5680
		[DispId(387)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PointsToPixels([In] float Points, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x06001631 RID: 5681
		[DispId(388)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern float PixelsToPoints([In] float Pixels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x06001632 RID: 5682
		[DispId(400)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KeyboardLatin();

		// Token: 0x06001633 RID: 5683
		[DispId(401)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KeyboardBidi();

		// Token: 0x06001634 RID: 5684
		[DispId(402)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ToggleKeyboard();

		// Token: 0x06001635 RID: 5685
		[DispId(446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int Keyboard([In] int LangId = 0);

		// Token: 0x06001636 RID: 5686
		[DispId(404)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ProductCode();

		// Token: 0x06001637 RID: 5687
		[DispId(405)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern DefaultWebOptions DefaultWebOptions();

		// Token: 0x06001638 RID: 5688
		[DispId(407)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DiscussionSupport([MarshalAs(UnmanagedType.Struct)] [In] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] ref object cid, [MarshalAs(UnmanagedType.Struct)] [In] ref object piCSE);

		// Token: 0x06001639 RID: 5689
		[DispId(414)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetDefaultTheme([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdDocumentMedium DocumentType);

		// Token: 0x0600163A RID: 5690
		[DispId(416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetDefaultTheme([In] WdDocumentMedium DocumentType);

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x0600163B RID: 5691
		[DispId(389)]
		public virtual extern EmailOptions EmailOptions { [DispId(389)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x0600163C RID: 5692
		[DispId(391)]
		public virtual extern MsoLanguageID Language { [DispId(391)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x0600163D RID: 5693
		[DispId(111)]
		public virtual extern COMAddIns COMAddIns { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x0600163E RID: 5694
		// (set) Token: 0x0600163F RID: 5695
		[DispId(112)]
		public virtual extern bool CheckLanguage { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06001640 RID: 5696
		[DispId(403)]
		public virtual extern LanguageSettings LanguageSettings { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06001641 RID: 5697
		[DispId(406)]
		public virtual extern bool Dummy1 { [TypeLibFunc(64)] [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06001642 RID: 5698
		[DispId(409)]
		public virtual extern AnswerWizard AnswerWizard { [DispId(409)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06001643 RID: 5699
		// (set) Token: 0x06001644 RID: 5700
		[DispId(447)]
		public virtual extern MsoFeatureInstall FeatureInstall { [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001645 RID: 5701
		[TypeLibFunc(64)]
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x06001646 RID: 5702
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Run([MarshalAs(UnmanagedType.BStr)] [In] string MacroName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varg30);

		// Token: 0x06001647 RID: 5703
		[DispId(448)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06001648 RID: 5704
		// (set) Token: 0x06001649 RID: 5705
		[DispId(449)]
		public virtual extern MsoAutomationSecurity AutomationSecurity { [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x0600164A RID: 5706
		[DispId(450)]
		public virtual extern FileDialog FileDialog { [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x0600164B RID: 5707
		// (set) Token: 0x0600164C RID: 5708
		[DispId(451)]
		public virtual extern string EmailTemplate { [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x0600164D RID: 5709
		// (set) Token: 0x0600164E RID: 5710
		[DispId(452)]
		public virtual extern bool ShowWindowsInTaskbar { [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x0600164F RID: 5711
		[DispId(454)]
		public virtual extern NewFile NewDocument { [DispId(454)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06001650 RID: 5712
		// (set) Token: 0x06001651 RID: 5713
		[DispId(455)]
		public virtual extern bool ShowStartupDialog { [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(455)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06001652 RID: 5714
		[DispId(456)]
		public virtual extern AutoCorrect AutoCorrectEmail { [DispId(456)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06001653 RID: 5715
		[DispId(457)]
		public virtual extern TaskPanes TaskPanes { [DispId(457)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06001654 RID: 5716
		// (set) Token: 0x06001655 RID: 5717
		[DispId(459)]
		public virtual extern bool DefaultLegalBlackline { [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(459)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001656 RID: 5718
		[DispId(458)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Dummy2();

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06001657 RID: 5719
		[DispId(460)]
		public virtual extern SmartTagRecognizers SmartTagRecognizers { [TypeLibFunc(64)] [DispId(460)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06001658 RID: 5720
		[DispId(461)]
		public virtual extern SmartTagTypes SmartTagTypes { [DispId(461)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06001659 RID: 5721
		[DispId(463)]
		public virtual extern XMLNamespaces XMLNamespaces { [DispId(463)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600165A RID: 5722
		[DispId(464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PutFocusInMailHeader();

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x0600165B RID: 5723
		[DispId(465)]
		public virtual extern bool ArbitraryXMLSupportAvailable { [DispId(465)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x0600165C RID: 5724
		[DispId(466)]
		public virtual extern string BuildFull { [TypeLibFunc(64)] [DispId(466)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x0600165D RID: 5725
		[DispId(467)]
		public virtual extern string BuildFeatureCrew { [TypeLibFunc(64)] [DispId(467)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600165E RID: 5726
		[DispId(469)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void LoadMasterList([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x0600165F RID: 5727
		[DispId(470)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Document CompareDocuments([MarshalAs(UnmanagedType.Interface)] [In] Document OriginalDocument, [MarshalAs(UnmanagedType.Interface)] [In] Document RevisedDocument, [In] WdCompareDestination Destination = WdCompareDestination.wdCompareDestinationNew, [In] WdGranularity Granularity = WdGranularity.wdGranularityWordLevel, [In] bool CompareFormatting = true, [In] bool CompareCaseChanges = true, [In] bool CompareWhitespace = true, [In] bool CompareTables = true, [In] bool CompareHeaders = true, [In] bool CompareFootnotes = true, [In] bool CompareTextboxes = true, [In] bool CompareFields = true, [In] bool CompareComments = true, [In] bool CompareMoves = true, [MarshalAs(UnmanagedType.BStr)] [In] string RevisedAuthor = "", [In] bool IgnoreAllComparisonWarnings = false);

		// Token: 0x06001660 RID: 5728
		[DispId(471)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Document MergeDocuments([MarshalAs(UnmanagedType.Interface)] [In] Document OriginalDocument, [MarshalAs(UnmanagedType.Interface)] [In] Document RevisedDocument, [In] WdCompareDestination Destination = WdCompareDestination.wdCompareDestinationNew, [In] WdGranularity Granularity = WdGranularity.wdGranularityWordLevel, [In] bool CompareFormatting = true, [In] bool CompareCaseChanges = true, [In] bool CompareWhitespace = true, [In] bool CompareTables = true, [In] bool CompareHeaders = true, [In] bool CompareFootnotes = true, [In] bool CompareTextboxes = true, [In] bool CompareFields = true, [In] bool CompareComments = true, [In] bool CompareMoves = true, [MarshalAs(UnmanagedType.BStr)] [In] string OriginalAuthor = "", [MarshalAs(UnmanagedType.BStr)] [In] string RevisedAuthor = "", [In] WdMergeFormatFrom FormatFrom = WdMergeFormatFrom.wdMergeFormatFromPrompt);

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06001661 RID: 5729
		[DispId(472)]
		public virtual extern Bibliography Bibliography { [DispId(472)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06001662 RID: 5730
		// (set) Token: 0x06001663 RID: 5731
		[DispId(473)]
		public virtual extern bool ShowStylePreviews { [DispId(473)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(473)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06001664 RID: 5732
		// (set) Token: 0x06001665 RID: 5733
		[DispId(474)]
		public virtual extern bool RestrictLinkedStyles { [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06001666 RID: 5734
		[DispId(475)]
		public virtual extern OMathAutoCorrect OMathAutoCorrect { [DispId(475)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06001667 RID: 5735
		// (set) Token: 0x06001668 RID: 5736
		[DispId(476)]
		public virtual extern bool DisplayDocumentInformationPanel { [DispId(476)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(476)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06001669 RID: 5737
		[DispId(477)]
		public virtual extern IAssistance Assistance { [DispId(477)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x0600166A RID: 5738
		// (set) Token: 0x0600166B RID: 5739
		[DispId(478)]
		public virtual extern bool OpenAttachmentsInFullScreen { [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x0600166C RID: 5740
		[DispId(479)]
		public virtual extern int ActiveEncryptionSession { [DispId(479)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x0600166D RID: 5741
		// (set) Token: 0x0600166E RID: 5742
		[DispId(480)]
		public virtual extern bool DontResetInsertionPointProperties { [DispId(480)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(480)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x0600166F RID: 5743
		[DispId(481)]
		public virtual extern SmartArtLayouts SmartArtLayouts { [DispId(481)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06001670 RID: 5744
		[DispId(482)]
		public virtual extern SmartArtQuickStyles SmartArtQuickStyles { [DispId(482)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06001671 RID: 5745
		[DispId(483)]
		public virtual extern SmartArtColors SmartArtColors { [DispId(483)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001672 RID: 5746
		[TypeLibFunc(64)]
		[DispId(484)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ThreeWayMerge([MarshalAs(UnmanagedType.Interface)] [In] Document LocalDocument, [MarshalAs(UnmanagedType.Interface)] [In] Document ServerDocument, [MarshalAs(UnmanagedType.Interface)] [In] Document BaseDocument, [In] bool FavorSource);

		// Token: 0x06001673 RID: 5747
		[DispId(485)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy4();

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06001674 RID: 5748
		[DispId(486)]
		public virtual extern UndoRecord UndoRecord { [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06001675 RID: 5749
		[DispId(489)]
		public virtual extern PickerDialog PickerDialog { [DispId(489)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06001676 RID: 5750
		[DispId(490)]
		public virtual extern ProtectedViewWindows ProtectedViewWindows { [DispId(490)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06001677 RID: 5751
		[DispId(491)]
		public virtual extern ProtectedViewWindow ActiveProtectedViewWindow { [DispId(491)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06001678 RID: 5752
		[DispId(492)]
		public virtual extern bool IsSandboxed { [DispId(492)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06001679 RID: 5753
		// (set) Token: 0x0600167A RID: 5754
		[DispId(493)]
		public virtual extern MsoFileValidationMode FileValidation { [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600167B RID: 5755
		// (remove) Token: 0x0600167C RID: 5756
		public virtual extern event ApplicationEvents4_StartupEventHandler Startup;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600167D RID: 5757
		// (remove) Token: 0x0600167E RID: 5758
		public virtual extern event ApplicationEvents4_QuitEventHandler ApplicationEvents4_Event_Quit;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600167F RID: 5759
		// (remove) Token: 0x06001680 RID: 5760
		public virtual extern event ApplicationEvents4_DocumentChangeEventHandler DocumentChange;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06001681 RID: 5761
		// (remove) Token: 0x06001682 RID: 5762
		public virtual extern event ApplicationEvents4_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06001683 RID: 5763
		// (remove) Token: 0x06001684 RID: 5764
		public virtual extern event ApplicationEvents4_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06001685 RID: 5765
		// (remove) Token: 0x06001686 RID: 5766
		public virtual extern event ApplicationEvents4_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06001687 RID: 5767
		// (remove) Token: 0x06001688 RID: 5768
		public virtual extern event ApplicationEvents4_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06001689 RID: 5769
		// (remove) Token: 0x0600168A RID: 5770
		public virtual extern event ApplicationEvents4_NewDocumentEventHandler ApplicationEvents4_Event_NewDocument;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600168B RID: 5771
		// (remove) Token: 0x0600168C RID: 5772
		public virtual extern event ApplicationEvents4_WindowActivateEventHandler WindowActivate;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600168D RID: 5773
		// (remove) Token: 0x0600168E RID: 5774
		public virtual extern event ApplicationEvents4_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600168F RID: 5775
		// (remove) Token: 0x06001690 RID: 5776
		public virtual extern event ApplicationEvents4_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06001691 RID: 5777
		// (remove) Token: 0x06001692 RID: 5778
		public virtual extern event ApplicationEvents4_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06001693 RID: 5779
		// (remove) Token: 0x06001694 RID: 5780
		public virtual extern event ApplicationEvents4_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06001695 RID: 5781
		// (remove) Token: 0x06001696 RID: 5782
		public virtual extern event ApplicationEvents4_EPostagePropertyDialogEventHandler EPostagePropertyDialog;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06001697 RID: 5783
		// (remove) Token: 0x06001698 RID: 5784
		public virtual extern event ApplicationEvents4_EPostageInsertEventHandler EPostageInsert;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06001699 RID: 5785
		// (remove) Token: 0x0600169A RID: 5786
		public virtual extern event ApplicationEvents4_MailMergeAfterMergeEventHandler MailMergeAfterMerge;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600169B RID: 5787
		// (remove) Token: 0x0600169C RID: 5788
		public virtual extern event ApplicationEvents4_MailMergeAfterRecordMergeEventHandler MailMergeAfterRecordMerge;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x0600169D RID: 5789
		// (remove) Token: 0x0600169E RID: 5790
		public virtual extern event ApplicationEvents4_MailMergeBeforeMergeEventHandler MailMergeBeforeMerge;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600169F RID: 5791
		// (remove) Token: 0x060016A0 RID: 5792
		public virtual extern event ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler MailMergeBeforeRecordMerge;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060016A1 RID: 5793
		// (remove) Token: 0x060016A2 RID: 5794
		public virtual extern event ApplicationEvents4_MailMergeDataSourceLoadEventHandler MailMergeDataSourceLoad;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060016A3 RID: 5795
		// (remove) Token: 0x060016A4 RID: 5796
		public virtual extern event ApplicationEvents4_MailMergeDataSourceValidateEventHandler MailMergeDataSourceValidate;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060016A5 RID: 5797
		// (remove) Token: 0x060016A6 RID: 5798
		public virtual extern event ApplicationEvents4_MailMergeWizardSendToCustomEventHandler MailMergeWizardSendToCustom;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x060016A7 RID: 5799
		// (remove) Token: 0x060016A8 RID: 5800
		public virtual extern event ApplicationEvents4_MailMergeWizardStateChangeEventHandler MailMergeWizardStateChange;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x060016A9 RID: 5801
		// (remove) Token: 0x060016AA RID: 5802
		public virtual extern event ApplicationEvents4_WindowSizeEventHandler WindowSize;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060016AB RID: 5803
		// (remove) Token: 0x060016AC RID: 5804
		public virtual extern event ApplicationEvents4_XMLSelectionChangeEventHandler XMLSelectionChange;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060016AD RID: 5805
		// (remove) Token: 0x060016AE RID: 5806
		public virtual extern event ApplicationEvents4_XMLValidationErrorEventHandler XMLValidationError;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060016AF RID: 5807
		// (remove) Token: 0x060016B0 RID: 5808
		public virtual extern event ApplicationEvents4_DocumentSyncEventHandler DocumentSync;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060016B1 RID: 5809
		// (remove) Token: 0x060016B2 RID: 5810
		public virtual extern event ApplicationEvents4_EPostageInsertExEventHandler EPostageInsertEx;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060016B3 RID: 5811
		// (remove) Token: 0x060016B4 RID: 5812
		public virtual extern event ApplicationEvents4_MailMergeDataSourceValidate2EventHandler MailMergeDataSourceValidate2;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060016B5 RID: 5813
		// (remove) Token: 0x060016B6 RID: 5814
		public virtual extern event ApplicationEvents4_ProtectedViewWindowOpenEventHandler ProtectedViewWindowOpen;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060016B7 RID: 5815
		// (remove) Token: 0x060016B8 RID: 5816
		public virtual extern event ApplicationEvents4_ProtectedViewWindowBeforeEditEventHandler ProtectedViewWindowBeforeEdit;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060016B9 RID: 5817
		// (remove) Token: 0x060016BA RID: 5818
		public virtual extern event ApplicationEvents4_ProtectedViewWindowBeforeCloseEventHandler ProtectedViewWindowBeforeClose;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060016BB RID: 5819
		// (remove) Token: 0x060016BC RID: 5820
		public virtual extern event ApplicationEvents4_ProtectedViewWindowSizeEventHandler ProtectedViewWindowSize;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060016BD RID: 5821
		// (remove) Token: 0x060016BE RID: 5822
		public virtual extern event ApplicationEvents4_ProtectedViewWindowActivateEventHandler ProtectedViewWindowActivate;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060016BF RID: 5823
		// (remove) Token: 0x060016C0 RID: 5824
		public virtual extern event ApplicationEvents4_ProtectedViewWindowDeactivateEventHandler ProtectedViewWindowDeactivate;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060016C1 RID: 5825
		// (remove) Token: 0x060016C2 RID: 5826
		public virtual extern event ApplicationEvents2_StartupEventHandler ApplicationEvents2_Event_Startup;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x060016C3 RID: 5827
		// (remove) Token: 0x060016C4 RID: 5828
		public virtual extern event ApplicationEvents2_QuitEventHandler ApplicationEvents2_Event_Quit;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060016C5 RID: 5829
		// (remove) Token: 0x060016C6 RID: 5830
		public virtual extern event ApplicationEvents2_DocumentChangeEventHandler ApplicationEvents2_Event_DocumentChange;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060016C7 RID: 5831
		// (remove) Token: 0x060016C8 RID: 5832
		public virtual extern event ApplicationEvents2_DocumentOpenEventHandler ApplicationEvents2_Event_DocumentOpen;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060016C9 RID: 5833
		// (remove) Token: 0x060016CA RID: 5834
		public virtual extern event ApplicationEvents2_DocumentBeforeCloseEventHandler ApplicationEvents2_Event_DocumentBeforeClose;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060016CB RID: 5835
		// (remove) Token: 0x060016CC RID: 5836
		public virtual extern event ApplicationEvents2_DocumentBeforePrintEventHandler ApplicationEvents2_Event_DocumentBeforePrint;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060016CD RID: 5837
		// (remove) Token: 0x060016CE RID: 5838
		public virtual extern event ApplicationEvents2_DocumentBeforeSaveEventHandler ApplicationEvents2_Event_DocumentBeforeSave;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060016CF RID: 5839
		// (remove) Token: 0x060016D0 RID: 5840
		public virtual extern event ApplicationEvents2_NewDocumentEventHandler ApplicationEvents2_Event_NewDocument;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060016D1 RID: 5841
		// (remove) Token: 0x060016D2 RID: 5842
		public virtual extern event ApplicationEvents2_WindowActivateEventHandler ApplicationEvents2_Event_WindowActivate;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060016D3 RID: 5843
		// (remove) Token: 0x060016D4 RID: 5844
		public virtual extern event ApplicationEvents2_WindowDeactivateEventHandler ApplicationEvents2_Event_WindowDeactivate;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060016D5 RID: 5845
		// (remove) Token: 0x060016D6 RID: 5846
		public virtual extern event ApplicationEvents2_WindowSelectionChangeEventHandler ApplicationEvents2_Event_WindowSelectionChange;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x060016D7 RID: 5847
		// (remove) Token: 0x060016D8 RID: 5848
		public virtual extern event ApplicationEvents2_WindowBeforeRightClickEventHandler ApplicationEvents2_Event_WindowBeforeRightClick;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060016D9 RID: 5849
		// (remove) Token: 0x060016DA RID: 5850
		public virtual extern event ApplicationEvents2_WindowBeforeDoubleClickEventHandler ApplicationEvents2_Event_WindowBeforeDoubleClick;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060016DB RID: 5851
		// (remove) Token: 0x060016DC RID: 5852
		public virtual extern event ApplicationEvents3_StartupEventHandler ApplicationEvents3_Event_Startup;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060016DD RID: 5853
		// (remove) Token: 0x060016DE RID: 5854
		public virtual extern event ApplicationEvents3_QuitEventHandler ApplicationEvents3_Event_Quit;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x060016DF RID: 5855
		// (remove) Token: 0x060016E0 RID: 5856
		public virtual extern event ApplicationEvents3_DocumentChangeEventHandler ApplicationEvents3_Event_DocumentChange;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060016E1 RID: 5857
		// (remove) Token: 0x060016E2 RID: 5858
		public virtual extern event ApplicationEvents3_DocumentOpenEventHandler ApplicationEvents3_Event_DocumentOpen;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060016E3 RID: 5859
		// (remove) Token: 0x060016E4 RID: 5860
		public virtual extern event ApplicationEvents3_DocumentBeforeCloseEventHandler ApplicationEvents3_Event_DocumentBeforeClose;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x060016E5 RID: 5861
		// (remove) Token: 0x060016E6 RID: 5862
		public virtual extern event ApplicationEvents3_DocumentBeforePrintEventHandler ApplicationEvents3_Event_DocumentBeforePrint;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060016E7 RID: 5863
		// (remove) Token: 0x060016E8 RID: 5864
		public virtual extern event ApplicationEvents3_DocumentBeforeSaveEventHandler ApplicationEvents3_Event_DocumentBeforeSave;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060016E9 RID: 5865
		// (remove) Token: 0x060016EA RID: 5866
		public virtual extern event ApplicationEvents3_NewDocumentEventHandler ApplicationEvents3_Event_NewDocument;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060016EB RID: 5867
		// (remove) Token: 0x060016EC RID: 5868
		public virtual extern event ApplicationEvents3_WindowActivateEventHandler ApplicationEvents3_Event_WindowActivate;

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060016ED RID: 5869
		// (remove) Token: 0x060016EE RID: 5870
		public virtual extern event ApplicationEvents3_WindowDeactivateEventHandler ApplicationEvents3_Event_WindowDeactivate;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060016EF RID: 5871
		// (remove) Token: 0x060016F0 RID: 5872
		public virtual extern event ApplicationEvents3_WindowSelectionChangeEventHandler ApplicationEvents3_Event_WindowSelectionChange;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060016F1 RID: 5873
		// (remove) Token: 0x060016F2 RID: 5874
		public virtual extern event ApplicationEvents3_WindowBeforeRightClickEventHandler ApplicationEvents3_Event_WindowBeforeRightClick;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060016F3 RID: 5875
		// (remove) Token: 0x060016F4 RID: 5876
		public virtual extern event ApplicationEvents3_WindowBeforeDoubleClickEventHandler ApplicationEvents3_Event_WindowBeforeDoubleClick;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x060016F5 RID: 5877
		// (remove) Token: 0x060016F6 RID: 5878
		public virtual extern event ApplicationEvents3_EPostagePropertyDialogEventHandler ApplicationEvents3_Event_EPostagePropertyDialog;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060016F7 RID: 5879
		// (remove) Token: 0x060016F8 RID: 5880
		public virtual extern event ApplicationEvents3_EPostageInsertEventHandler ApplicationEvents3_Event_EPostageInsert;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060016F9 RID: 5881
		// (remove) Token: 0x060016FA RID: 5882
		public virtual extern event ApplicationEvents3_MailMergeAfterMergeEventHandler ApplicationEvents3_Event_MailMergeAfterMerge;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x060016FB RID: 5883
		// (remove) Token: 0x060016FC RID: 5884
		public virtual extern event ApplicationEvents3_MailMergeAfterRecordMergeEventHandler ApplicationEvents3_Event_MailMergeAfterRecordMerge;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x060016FD RID: 5885
		// (remove) Token: 0x060016FE RID: 5886
		public virtual extern event ApplicationEvents3_MailMergeBeforeMergeEventHandler ApplicationEvents3_Event_MailMergeBeforeMerge;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x060016FF RID: 5887
		// (remove) Token: 0x06001700 RID: 5888
		public virtual extern event ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler ApplicationEvents3_Event_MailMergeBeforeRecordMerge;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06001701 RID: 5889
		// (remove) Token: 0x06001702 RID: 5890
		public virtual extern event ApplicationEvents3_MailMergeDataSourceLoadEventHandler ApplicationEvents3_Event_MailMergeDataSourceLoad;

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06001703 RID: 5891
		// (remove) Token: 0x06001704 RID: 5892
		public virtual extern event ApplicationEvents3_MailMergeDataSourceValidateEventHandler ApplicationEvents3_Event_MailMergeDataSourceValidate;

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06001705 RID: 5893
		// (remove) Token: 0x06001706 RID: 5894
		public virtual extern event ApplicationEvents3_MailMergeWizardSendToCustomEventHandler ApplicationEvents3_Event_MailMergeWizardSendToCustom;

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06001707 RID: 5895
		// (remove) Token: 0x06001708 RID: 5896
		public virtual extern event ApplicationEvents3_MailMergeWizardStateChangeEventHandler ApplicationEvents3_Event_MailMergeWizardStateChange;

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06001709 RID: 5897
		// (remove) Token: 0x0600170A RID: 5898
		public virtual extern event ApplicationEvents3_WindowSizeEventHandler ApplicationEvents3_Event_WindowSize;
	}
}
