using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200005A RID: 90
	[Guid("000C0314-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface FillFormat : _IMsoDispObj
	{
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000271 RID: 625
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000272 RID: 626
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000273 RID: 627
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000274 RID: 628
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Background();

		// Token: 0x06000275 RID: 629
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x06000276 RID: 630
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x06000277 RID: 631
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x06000278 RID: 632
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x06000279 RID: 633
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x0600027A RID: 634
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x0600027B RID: 635
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.BStr)] [In] string PictureFile);

		// Token: 0x0600027C RID: 636
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600027D RID: 637
		// (set) Token: 0x0600027E RID: 638
		[DispId(100)]
		ColorFormat BackColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600027F RID: 639
		// (set) Token: 0x06000280 RID: 640
		[DispId(101)]
		ColorFormat ForeColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000281 RID: 641
		[DispId(102)]
		MsoGradientColorType GradientColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000282 RID: 642
		[DispId(103)]
		float GradientDegree { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000283 RID: 643
		[DispId(104)]
		MsoGradientStyle GradientStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000284 RID: 644
		[DispId(105)]
		int GradientVariant { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000285 RID: 645
		[DispId(106)]
		MsoPatternType Pattern { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000286 RID: 646
		[DispId(107)]
		MsoPresetGradientType PresetGradientType { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000287 RID: 647
		[DispId(108)]
		MsoPresetTexture PresetTexture { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000288 RID: 648
		[DispId(109)]
		string TextureName { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000289 RID: 649
		[DispId(110)]
		MsoTextureType TextureType { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600028A RID: 650
		// (set) Token: 0x0600028B RID: 651
		[DispId(111)]
		float Transparency { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600028C RID: 652
		[DispId(112)]
		MsoFillType Type { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600028D RID: 653
		// (set) Token: 0x0600028E RID: 654
		[DispId(113)]
		MsoTriState Visible { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
