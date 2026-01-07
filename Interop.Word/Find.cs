using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000D8 RID: 216
	[Guid("000209B0-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Find
	{
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060003E4 RID: 996
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060003E5 RID: 997
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060003E6 RID: 998
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060003E7 RID: 999
		// (set) Token: 0x060003E8 RID: 1000
		[DispId(10)]
		bool Forward { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060003E9 RID: 1001
		// (set) Token: 0x060003EA RID: 1002
		[DispId(11)]
		Font Font { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060003EB RID: 1003
		[DispId(12)]
		bool Found { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060003EC RID: 1004
		// (set) Token: 0x060003ED RID: 1005
		[DispId(13)]
		bool MatchAllWordForms { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060003EE RID: 1006
		// (set) Token: 0x060003EF RID: 1007
		[DispId(14)]
		bool MatchCase { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060003F0 RID: 1008
		// (set) Token: 0x060003F1 RID: 1009
		[DispId(15)]
		bool MatchWildcards { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060003F2 RID: 1010
		// (set) Token: 0x060003F3 RID: 1011
		[DispId(16)]
		bool MatchSoundsLike { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060003F4 RID: 1012
		// (set) Token: 0x060003F5 RID: 1013
		[DispId(17)]
		bool MatchWholeWord { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060003F6 RID: 1014
		// (set) Token: 0x060003F7 RID: 1015
		[DispId(40)]
		bool MatchFuzzy { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060003F8 RID: 1016
		// (set) Token: 0x060003F9 RID: 1017
		[DispId(41)]
		bool MatchByte { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060003FA RID: 1018
		// (set) Token: 0x060003FB RID: 1019
		[DispId(18)]
		ParagraphFormat ParagraphFormat { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060003FC RID: 1020
		// (set) Token: 0x060003FD RID: 1021
		[DispId(19)]
		object Style { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060003FE RID: 1022
		// (set) Token: 0x060003FF RID: 1023
		[DispId(22)]
		string Text { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000400 RID: 1024
		// (set) Token: 0x06000401 RID: 1025
		[DispId(23)]
		WdLanguageID LanguageID { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000402 RID: 1026
		// (set) Token: 0x06000403 RID: 1027
		[DispId(24)]
		int Highlight { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000404 RID: 1028
		[DispId(25)]
		Replacement Replacement { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000405 RID: 1029
		[DispId(26)]
		Frame Frame { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000406 RID: 1030
		// (set) Token: 0x06000407 RID: 1031
		[DispId(27)]
		WdFindWrap Wrap { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000408 RID: 1032
		// (set) Token: 0x06000409 RID: 1033
		[DispId(28)]
		bool Format { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600040A RID: 1034
		// (set) Token: 0x0600040B RID: 1035
		[DispId(29)]
		WdLanguageID LanguageIDFarEast { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600040C RID: 1036
		// (set) Token: 0x0600040D RID: 1037
		[DispId(60)]
		WdLanguageID LanguageIDOther { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600040E RID: 1038
		// (set) Token: 0x0600040F RID: 1039
		[DispId(61)]
		bool CorrectHangulEndings { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000410 RID: 1040
		[DispId(30)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ExecuteOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWholeWord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWildcards, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSoundsLike, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAllWordForms, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReplaceWith, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace);

		// Token: 0x06000411 RID: 1041
		[DispId(31)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearFormatting();

		// Token: 0x06000412 RID: 1042
		[DispId(32)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAllFuzzyOptions();

		// Token: 0x06000413 RID: 1043
		[DispId(33)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAllFuzzyOptions();

		// Token: 0x06000414 RID: 1044
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Execute([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWholeWord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchWildcards, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchSoundsLike, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAllWordForms, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Forward, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wrap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReplaceWith, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchKashida, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchDiacritics, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchAlefHamza, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MatchControl);

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000415 RID: 1045
		// (set) Token: 0x06000416 RID: 1046
		[DispId(34)]
		int NoProofing { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000417 RID: 1047
		// (set) Token: 0x06000418 RID: 1048
		[DispId(100)]
		bool MatchKashida { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000419 RID: 1049
		// (set) Token: 0x0600041A RID: 1050
		[DispId(101)]
		bool MatchDiacritics { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600041B RID: 1051
		// (set) Token: 0x0600041C RID: 1052
		[DispId(102)]
		bool MatchAlefHamza { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600041D RID: 1053
		// (set) Token: 0x0600041E RID: 1054
		[DispId(103)]
		bool MatchControl { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
