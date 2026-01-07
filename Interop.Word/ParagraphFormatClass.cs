using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000199 RID: 409
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("000209F4-0000-0000-C000-000000000046")]
	[ComImport]
	public class ParagraphFormatClass : _ParagraphFormat, ParagraphFormat
	{
		// Token: 0x0600145F RID: 5215
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ParagraphFormatClass();

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06001460 RID: 5216
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06001461 RID: 5217
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06001462 RID: 5218
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06001463 RID: 5219
		[DispId(10)]
		public virtual extern ParagraphFormat Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06001464 RID: 5220
		// (set) Token: 0x06001465 RID: 5221
		[DispId(100)]
		public virtual extern object Style { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06001466 RID: 5222
		// (set) Token: 0x06001467 RID: 5223
		[DispId(101)]
		public virtual extern WdParagraphAlignment Alignment { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06001468 RID: 5224
		// (set) Token: 0x06001469 RID: 5225
		[DispId(102)]
		public virtual extern int KeepTogether { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x0600146A RID: 5226
		// (set) Token: 0x0600146B RID: 5227
		[DispId(103)]
		public virtual extern int KeepWithNext { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x0600146C RID: 5228
		// (set) Token: 0x0600146D RID: 5229
		[DispId(104)]
		public virtual extern int PageBreakBefore { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x0600146E RID: 5230
		// (set) Token: 0x0600146F RID: 5231
		[DispId(105)]
		public virtual extern int NoLineNumber { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06001470 RID: 5232
		// (set) Token: 0x06001471 RID: 5233
		[DispId(106)]
		public virtual extern float RightIndent { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06001472 RID: 5234
		// (set) Token: 0x06001473 RID: 5235
		[DispId(107)]
		public virtual extern float LeftIndent { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06001474 RID: 5236
		// (set) Token: 0x06001475 RID: 5237
		[DispId(108)]
		public virtual extern float FirstLineIndent { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06001476 RID: 5238
		// (set) Token: 0x06001477 RID: 5239
		[DispId(109)]
		public virtual extern float LineSpacing { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06001478 RID: 5240
		// (set) Token: 0x06001479 RID: 5241
		[DispId(110)]
		public virtual extern WdLineSpacing LineSpacingRule { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x0600147A RID: 5242
		// (set) Token: 0x0600147B RID: 5243
		[DispId(111)]
		public virtual extern float SpaceBefore { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x0600147C RID: 5244
		// (set) Token: 0x0600147D RID: 5245
		[DispId(112)]
		public virtual extern float SpaceAfter { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x0600147E RID: 5246
		// (set) Token: 0x0600147F RID: 5247
		[DispId(113)]
		public virtual extern int Hyphenation { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06001480 RID: 5248
		// (set) Token: 0x06001481 RID: 5249
		[DispId(114)]
		public virtual extern int WidowControl { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06001482 RID: 5250
		// (set) Token: 0x06001483 RID: 5251
		[DispId(117)]
		public virtual extern int FarEastLineBreakControl { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06001484 RID: 5252
		// (set) Token: 0x06001485 RID: 5253
		[DispId(118)]
		public virtual extern int WordWrap { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06001486 RID: 5254
		// (set) Token: 0x06001487 RID: 5255
		[DispId(119)]
		public virtual extern int HangingPunctuation { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06001488 RID: 5256
		// (set) Token: 0x06001489 RID: 5257
		[DispId(120)]
		public virtual extern int HalfWidthPunctuationOnTopOfLine { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x0600148A RID: 5258
		// (set) Token: 0x0600148B RID: 5259
		[DispId(121)]
		public virtual extern int AddSpaceBetweenFarEastAndAlpha { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x0600148C RID: 5260
		// (set) Token: 0x0600148D RID: 5261
		[DispId(122)]
		public virtual extern int AddSpaceBetweenFarEastAndDigit { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x0600148E RID: 5262
		// (set) Token: 0x0600148F RID: 5263
		[DispId(123)]
		public virtual extern WdBaselineAlignment BaseLineAlignment { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06001490 RID: 5264
		// (set) Token: 0x06001491 RID: 5265
		[DispId(124)]
		public virtual extern int AutoAdjustRightIndent { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06001492 RID: 5266
		// (set) Token: 0x06001493 RID: 5267
		[DispId(125)]
		public virtual extern int DisableLineHeightGrid { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06001494 RID: 5268
		// (set) Token: 0x06001495 RID: 5269
		[DispId(1103)]
		public virtual extern TabStops TabStops { [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06001496 RID: 5270
		// (set) Token: 0x06001497 RID: 5271
		[DispId(1100)]
		public virtual extern Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06001498 RID: 5272
		[DispId(1101)]
		public virtual extern Shading Shading { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06001499 RID: 5273
		// (set) Token: 0x0600149A RID: 5274
		[DispId(202)]
		public virtual extern WdOutlineLevel OutlineLevel { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600149B RID: 5275
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CloseUp();

		// Token: 0x0600149C RID: 5276
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OpenUp();

		// Token: 0x0600149D RID: 5277
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OpenOrCloseUp();

		// Token: 0x0600149E RID: 5278
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TabHangingIndent([In] short Count);

		// Token: 0x0600149F RID: 5279
		[DispId(306)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TabIndent([In] short Count);

		// Token: 0x060014A0 RID: 5280
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x060014A1 RID: 5281
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Space1();

		// Token: 0x060014A2 RID: 5282
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Space15();

		// Token: 0x060014A3 RID: 5283
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Space2();

		// Token: 0x060014A4 RID: 5284
		[DispId(320)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void IndentCharWidth([In] short Count);

		// Token: 0x060014A5 RID: 5285
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void IndentFirstLineCharWidth([In] short Count);

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x060014A6 RID: 5286
		// (set) Token: 0x060014A7 RID: 5287
		[DispId(126)]
		public virtual extern float CharacterUnitRightIndent { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x060014A8 RID: 5288
		// (set) Token: 0x060014A9 RID: 5289
		[DispId(127)]
		public virtual extern float CharacterUnitLeftIndent { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x060014AA RID: 5290
		// (set) Token: 0x060014AB RID: 5291
		[DispId(128)]
		public virtual extern float CharacterUnitFirstLineIndent { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x060014AC RID: 5292
		// (set) Token: 0x060014AD RID: 5293
		[DispId(129)]
		public virtual extern float LineUnitBefore { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x060014AE RID: 5294
		// (set) Token: 0x060014AF RID: 5295
		[DispId(130)]
		public virtual extern float LineUnitAfter { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x060014B0 RID: 5296
		// (set) Token: 0x060014B1 RID: 5297
		[DispId(131)]
		public virtual extern WdReadingOrder ReadingOrder { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x060014B2 RID: 5298
		// (set) Token: 0x060014B3 RID: 5299
		[DispId(132)]
		public virtual extern int SpaceBeforeAuto { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x060014B4 RID: 5300
		// (set) Token: 0x060014B5 RID: 5301
		[DispId(133)]
		public virtual extern int SpaceAfterAuto { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
