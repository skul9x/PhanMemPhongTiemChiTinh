using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001E2 RID: 482
	[TypeLibType(2)]
	[Guid("000209F5-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[ComImport]
	public class FontClass : _Font, Font
	{
		// Token: 0x06001A3D RID: 6717
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern FontClass();

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06001A3E RID: 6718
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06001A3F RID: 6719
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06001A40 RID: 6720
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06001A41 RID: 6721
		[DispId(10)]
		public virtual extern Font Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06001A42 RID: 6722
		// (set) Token: 0x06001A43 RID: 6723
		[DispId(130)]
		public virtual extern int Bold { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06001A44 RID: 6724
		// (set) Token: 0x06001A45 RID: 6725
		[DispId(131)]
		public virtual extern int Italic { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06001A46 RID: 6726
		// (set) Token: 0x06001A47 RID: 6727
		[DispId(132)]
		public virtual extern int Hidden { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06001A48 RID: 6728
		// (set) Token: 0x06001A49 RID: 6729
		[DispId(133)]
		public virtual extern int SmallCaps { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06001A4A RID: 6730
		// (set) Token: 0x06001A4B RID: 6731
		[DispId(134)]
		public virtual extern int AllCaps { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06001A4C RID: 6732
		// (set) Token: 0x06001A4D RID: 6733
		[DispId(135)]
		public virtual extern int StrikeThrough { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06001A4E RID: 6734
		// (set) Token: 0x06001A4F RID: 6735
		[DispId(136)]
		public virtual extern int DoubleStrikeThrough { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06001A50 RID: 6736
		// (set) Token: 0x06001A51 RID: 6737
		[DispId(137)]
		public virtual extern WdColorIndex ColorIndex { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06001A52 RID: 6738
		// (set) Token: 0x06001A53 RID: 6739
		[DispId(138)]
		public virtual extern int Subscript { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06001A54 RID: 6740
		// (set) Token: 0x06001A55 RID: 6741
		[DispId(139)]
		public virtual extern int Superscript { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06001A56 RID: 6742
		// (set) Token: 0x06001A57 RID: 6743
		[DispId(140)]
		public virtual extern WdUnderline Underline { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06001A58 RID: 6744
		// (set) Token: 0x06001A59 RID: 6745
		[DispId(141)]
		public virtual extern float Size { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06001A5A RID: 6746
		// (set) Token: 0x06001A5B RID: 6747
		[DispId(142)]
		public virtual extern string Name { [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06001A5C RID: 6748
		// (set) Token: 0x06001A5D RID: 6749
		[DispId(143)]
		public virtual extern int Position { [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06001A5E RID: 6750
		// (set) Token: 0x06001A5F RID: 6751
		[DispId(144)]
		public virtual extern float Spacing { [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06001A60 RID: 6752
		// (set) Token: 0x06001A61 RID: 6753
		[DispId(145)]
		public virtual extern int Scaling { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06001A62 RID: 6754
		// (set) Token: 0x06001A63 RID: 6755
		[DispId(146)]
		public virtual extern int Shadow { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06001A64 RID: 6756
		// (set) Token: 0x06001A65 RID: 6757
		[DispId(147)]
		public virtual extern int Outline { [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06001A66 RID: 6758
		// (set) Token: 0x06001A67 RID: 6759
		[DispId(148)]
		public virtual extern int Emboss { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06001A68 RID: 6760
		// (set) Token: 0x06001A69 RID: 6761
		[DispId(149)]
		public virtual extern float Kerning { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06001A6A RID: 6762
		// (set) Token: 0x06001A6B RID: 6763
		[DispId(150)]
		public virtual extern int Engrave { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06001A6C RID: 6764
		// (set) Token: 0x06001A6D RID: 6765
		[DispId(151)]
		public virtual extern WdAnimation Animation { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06001A6E RID: 6766
		// (set) Token: 0x06001A6F RID: 6767
		[DispId(1100)]
		public virtual extern Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06001A70 RID: 6768
		[DispId(153)]
		public virtual extern Shading Shading { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06001A71 RID: 6769
		// (set) Token: 0x06001A72 RID: 6770
		[DispId(154)]
		public virtual extern WdEmphasisMark EmphasisMark { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06001A73 RID: 6771
		// (set) Token: 0x06001A74 RID: 6772
		[DispId(155)]
		public virtual extern bool DisableCharacterSpaceGrid { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06001A75 RID: 6773
		// (set) Token: 0x06001A76 RID: 6774
		[DispId(156)]
		public virtual extern string NameFarEast { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06001A77 RID: 6775
		// (set) Token: 0x06001A78 RID: 6776
		[DispId(157)]
		public virtual extern string NameAscii { [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06001A79 RID: 6777
		// (set) Token: 0x06001A7A RID: 6778
		[DispId(158)]
		public virtual extern string NameOther { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001A7B RID: 6779
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grow();

		// Token: 0x06001A7C RID: 6780
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shrink();

		// Token: 0x06001A7D RID: 6781
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x06001A7E RID: 6782
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetAsTemplateDefault();

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06001A7F RID: 6783
		// (set) Token: 0x06001A80 RID: 6784
		[DispId(159)]
		public virtual extern WdColor Color { [DispId(159)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06001A81 RID: 6785
		// (set) Token: 0x06001A82 RID: 6786
		[DispId(160)]
		public virtual extern int BoldBi { [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06001A83 RID: 6787
		// (set) Token: 0x06001A84 RID: 6788
		[DispId(161)]
		public virtual extern int ItalicBi { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06001A85 RID: 6789
		// (set) Token: 0x06001A86 RID: 6790
		[DispId(162)]
		public virtual extern float SizeBi { [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06001A87 RID: 6791
		// (set) Token: 0x06001A88 RID: 6792
		[DispId(163)]
		public virtual extern string NameBi { [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06001A89 RID: 6793
		// (set) Token: 0x06001A8A RID: 6794
		[DispId(164)]
		public virtual extern WdColorIndex ColorIndexBi { [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06001A8B RID: 6795
		// (set) Token: 0x06001A8C RID: 6796
		[DispId(165)]
		public virtual extern WdColor DiacriticColor { [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06001A8D RID: 6797
		// (set) Token: 0x06001A8E RID: 6798
		[DispId(166)]
		public virtual extern WdColor UnderlineColor { [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06001A8F RID: 6799
		// (set) Token: 0x06001A90 RID: 6800
		[DispId(167)]
		public virtual extern GlowFormat Glow { [DispId(167)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(167)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06001A91 RID: 6801
		// (set) Token: 0x06001A92 RID: 6802
		[DispId(168)]
		public virtual extern ReflectionFormat Reflection { [DispId(168)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(168)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06001A93 RID: 6803
		// (set) Token: 0x06001A94 RID: 6804
		[DispId(169)]
		public virtual extern ShadowFormat TextShadow { [DispId(169)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(169)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06001A95 RID: 6805
		// (set) Token: 0x06001A96 RID: 6806
		[DispId(170)]
		public virtual extern FillFormat Fill { [DispId(170)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(170)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06001A97 RID: 6807
		// (set) Token: 0x06001A98 RID: 6808
		[DispId(171)]
		public virtual extern LineFormat Line { [DispId(171)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(171)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06001A99 RID: 6809
		// (set) Token: 0x06001A9A RID: 6810
		[DispId(172)]
		public virtual extern ThreeDFormat ThreeD { [DispId(172)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(172)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06001A9B RID: 6811
		[DispId(173)]
		public virtual extern ColorFormat TextColor { [DispId(173)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06001A9C RID: 6812
		// (set) Token: 0x06001A9D RID: 6813
		[DispId(174)]
		public virtual extern WdLigatures Ligatures { [DispId(174)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(174)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06001A9E RID: 6814
		// (set) Token: 0x06001A9F RID: 6815
		[DispId(175)]
		public virtual extern WdNumberForm NumberForm { [DispId(175)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(175)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06001AA0 RID: 6816
		// (set) Token: 0x06001AA1 RID: 6817
		[DispId(176)]
		public virtual extern WdNumberSpacing NumberSpacing { [DispId(176)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(176)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06001AA2 RID: 6818
		// (set) Token: 0x06001AA3 RID: 6819
		[DispId(177)]
		public virtual extern int ContextualAlternates { [DispId(177)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(177)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06001AA4 RID: 6820
		// (set) Token: 0x06001AA5 RID: 6821
		[DispId(178)]
		public virtual extern WdStylisticSet StylisticSet { [DispId(178)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(178)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
