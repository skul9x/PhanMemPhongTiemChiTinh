using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001E4 RID: 484
	[ClassInterface(0)]
	[Guid("000209F4-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ComImport]
	public class ParagraphFormatClass : _ParagraphFormat, ParagraphFormat
	{
		// Token: 0x06001AA6 RID: 6822
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ParagraphFormatClass();

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06001AA7 RID: 6823
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06001AA8 RID: 6824
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06001AA9 RID: 6825
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06001AAA RID: 6826
		[DispId(10)]
		public virtual extern ParagraphFormat Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06001AAB RID: 6827
		// (set) Token: 0x06001AAC RID: 6828
		[DispId(100)]
		public virtual extern object Style { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06001AAD RID: 6829
		// (set) Token: 0x06001AAE RID: 6830
		[DispId(101)]
		public virtual extern WdParagraphAlignment Alignment { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06001AAF RID: 6831
		// (set) Token: 0x06001AB0 RID: 6832
		[DispId(102)]
		public virtual extern int KeepTogether { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06001AB1 RID: 6833
		// (set) Token: 0x06001AB2 RID: 6834
		[DispId(103)]
		public virtual extern int KeepWithNext { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06001AB3 RID: 6835
		// (set) Token: 0x06001AB4 RID: 6836
		[DispId(104)]
		public virtual extern int PageBreakBefore { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06001AB5 RID: 6837
		// (set) Token: 0x06001AB6 RID: 6838
		[DispId(105)]
		public virtual extern int NoLineNumber { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06001AB7 RID: 6839
		// (set) Token: 0x06001AB8 RID: 6840
		[DispId(106)]
		public virtual extern float RightIndent { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06001AB9 RID: 6841
		// (set) Token: 0x06001ABA RID: 6842
		[DispId(107)]
		public virtual extern float LeftIndent { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06001ABB RID: 6843
		// (set) Token: 0x06001ABC RID: 6844
		[DispId(108)]
		public virtual extern float FirstLineIndent { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06001ABD RID: 6845
		// (set) Token: 0x06001ABE RID: 6846
		[DispId(109)]
		public virtual extern float LineSpacing { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06001ABF RID: 6847
		// (set) Token: 0x06001AC0 RID: 6848
		[DispId(110)]
		public virtual extern WdLineSpacing LineSpacingRule { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06001AC1 RID: 6849
		// (set) Token: 0x06001AC2 RID: 6850
		[DispId(111)]
		public virtual extern float SpaceBefore { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06001AC3 RID: 6851
		// (set) Token: 0x06001AC4 RID: 6852
		[DispId(112)]
		public virtual extern float SpaceAfter { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06001AC5 RID: 6853
		// (set) Token: 0x06001AC6 RID: 6854
		[DispId(113)]
		public virtual extern int Hyphenation { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06001AC7 RID: 6855
		// (set) Token: 0x06001AC8 RID: 6856
		[DispId(114)]
		public virtual extern int WidowControl { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06001AC9 RID: 6857
		// (set) Token: 0x06001ACA RID: 6858
		[DispId(117)]
		public virtual extern int FarEastLineBreakControl { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06001ACB RID: 6859
		// (set) Token: 0x06001ACC RID: 6860
		[DispId(118)]
		public virtual extern int WordWrap { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06001ACD RID: 6861
		// (set) Token: 0x06001ACE RID: 6862
		[DispId(119)]
		public virtual extern int HangingPunctuation { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06001ACF RID: 6863
		// (set) Token: 0x06001AD0 RID: 6864
		[DispId(120)]
		public virtual extern int HalfWidthPunctuationOnTopOfLine { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06001AD1 RID: 6865
		// (set) Token: 0x06001AD2 RID: 6866
		[DispId(121)]
		public virtual extern int AddSpaceBetweenFarEastAndAlpha { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06001AD3 RID: 6867
		// (set) Token: 0x06001AD4 RID: 6868
		[DispId(122)]
		public virtual extern int AddSpaceBetweenFarEastAndDigit { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06001AD5 RID: 6869
		// (set) Token: 0x06001AD6 RID: 6870
		[DispId(123)]
		public virtual extern WdBaselineAlignment BaseLineAlignment { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06001AD7 RID: 6871
		// (set) Token: 0x06001AD8 RID: 6872
		[DispId(124)]
		public virtual extern int AutoAdjustRightIndent { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06001AD9 RID: 6873
		// (set) Token: 0x06001ADA RID: 6874
		[DispId(125)]
		public virtual extern int DisableLineHeightGrid { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06001ADB RID: 6875
		// (set) Token: 0x06001ADC RID: 6876
		[DispId(1103)]
		public virtual extern TabStops TabStops { [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06001ADD RID: 6877
		// (set) Token: 0x06001ADE RID: 6878
		[DispId(1100)]
		public virtual extern Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06001ADF RID: 6879
		[DispId(1101)]
		public virtual extern Shading Shading { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06001AE0 RID: 6880
		// (set) Token: 0x06001AE1 RID: 6881
		[DispId(202)]
		public virtual extern WdOutlineLevel OutlineLevel { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001AE2 RID: 6882
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CloseUp();

		// Token: 0x06001AE3 RID: 6883
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OpenUp();

		// Token: 0x06001AE4 RID: 6884
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OpenOrCloseUp();

		// Token: 0x06001AE5 RID: 6885
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TabHangingIndent([In] short Count);

		// Token: 0x06001AE6 RID: 6886
		[DispId(306)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TabIndent([In] short Count);

		// Token: 0x06001AE7 RID: 6887
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x06001AE8 RID: 6888
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Space1();

		// Token: 0x06001AE9 RID: 6889
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Space15();

		// Token: 0x06001AEA RID: 6890
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Space2();

		// Token: 0x06001AEB RID: 6891
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void IndentCharWidth([In] short Count);

		// Token: 0x06001AEC RID: 6892
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void IndentFirstLineCharWidth([In] short Count);

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06001AED RID: 6893
		// (set) Token: 0x06001AEE RID: 6894
		[DispId(126)]
		public virtual extern float CharacterUnitRightIndent { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06001AEF RID: 6895
		// (set) Token: 0x06001AF0 RID: 6896
		[DispId(127)]
		public virtual extern float CharacterUnitLeftIndent { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06001AF1 RID: 6897
		// (set) Token: 0x06001AF2 RID: 6898
		[DispId(128)]
		public virtual extern float CharacterUnitFirstLineIndent { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06001AF3 RID: 6899
		// (set) Token: 0x06001AF4 RID: 6900
		[DispId(129)]
		public virtual extern float LineUnitBefore { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06001AF5 RID: 6901
		// (set) Token: 0x06001AF6 RID: 6902
		[DispId(130)]
		public virtual extern float LineUnitAfter { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06001AF7 RID: 6903
		// (set) Token: 0x06001AF8 RID: 6904
		[DispId(131)]
		public virtual extern WdReadingOrder ReadingOrder { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06001AF9 RID: 6905
		// (set) Token: 0x06001AFA RID: 6906
		[DispId(132)]
		public virtual extern int SpaceBeforeAuto { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06001AFB RID: 6907
		// (set) Token: 0x06001AFC RID: 6908
		[DispId(133)]
		public virtual extern int SpaceAfterAuto { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06001AFD RID: 6909
		// (set) Token: 0x06001AFE RID: 6910
		[DispId(134)]
		public virtual extern int MirrorIndents { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06001AFF RID: 6911
		// (set) Token: 0x06001B00 RID: 6912
		[DispId(135)]
		public virtual extern WdTextboxTightWrap TextboxTightWrap { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
