using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000173 RID: 371
	[TypeLibType(4288)]
	[Guid("000209C8-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FillFormat
	{
		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x0600144A RID: 5194
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x0600144B RID: 5195
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x0600144C RID: 5196
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x0600144D RID: 5197
		[DispId(100)]
		ColorFormat BackColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x0600144E RID: 5198
		[DispId(101)]
		ColorFormat ForeColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x0600144F RID: 5199
		[DispId(102)]
		MsoGradientColorType GradientColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06001450 RID: 5200
		[DispId(103)]
		float GradientDegree { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06001451 RID: 5201
		[DispId(104)]
		MsoGradientStyle GradientStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06001452 RID: 5202
		[DispId(105)]
		int GradientVariant { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06001453 RID: 5203
		[DispId(106)]
		MsoPatternType Pattern { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06001454 RID: 5204
		[DispId(107)]
		MsoPresetGradientType PresetGradientType { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06001455 RID: 5205
		[DispId(108)]
		MsoPresetTexture PresetTexture { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06001456 RID: 5206
		[DispId(109)]
		string TextureName { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06001457 RID: 5207
		[DispId(110)]
		MsoTextureType TextureType { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06001458 RID: 5208
		// (set) Token: 0x06001459 RID: 5209
		[DispId(111)]
		float Transparency { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x0600145A RID: 5210
		[DispId(112)]
		MsoFillType Type { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x0600145B RID: 5211
		// (set) Token: 0x0600145C RID: 5212
		[DispId(113)]
		MsoTriState Visible { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600145D RID: 5213
		[DispId(10)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Background();

		// Token: 0x0600145E RID: 5214
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x0600145F RID: 5215
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x06001460 RID: 5216
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x06001461 RID: 5217
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x06001462 RID: 5218
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x06001463 RID: 5219
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x06001464 RID: 5220
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.BStr)] [In] string PictureFile);

		// Token: 0x06001465 RID: 5221
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06001466 RID: 5222
		[DispId(114)]
		GradientStops GradientStops { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06001467 RID: 5223
		// (set) Token: 0x06001468 RID: 5224
		[DispId(115)]
		float TextureOffsetX { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06001469 RID: 5225
		// (set) Token: 0x0600146A RID: 5226
		[DispId(116)]
		float TextureOffsetY { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x0600146B RID: 5227
		// (set) Token: 0x0600146C RID: 5228
		[DispId(117)]
		MsoTextureAlignment TextureAlignment { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x0600146D RID: 5229
		// (set) Token: 0x0600146E RID: 5230
		[DispId(118)]
		float TextureHorizontalScale { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x0600146F RID: 5231
		// (set) Token: 0x06001470 RID: 5232
		[DispId(119)]
		float TextureVerticalScale { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06001471 RID: 5233
		// (set) Token: 0x06001472 RID: 5234
		[DispId(120)]
		MsoTriState TextureTile { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06001473 RID: 5235
		// (set) Token: 0x06001474 RID: 5236
		[DispId(121)]
		MsoTriState RotateWithObject { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06001475 RID: 5237
		[DispId(122)]
		PictureEffects PictureEffects { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06001476 RID: 5238
		// (set) Token: 0x06001477 RID: 5239
		[DispId(123)]
		float GradientAngle { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
