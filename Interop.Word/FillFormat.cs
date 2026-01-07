using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000173 RID: 371
	[Guid("000209C8-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FillFormat
	{
		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060010FA RID: 4346
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060010FB RID: 4347
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060010FC RID: 4348
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060010FD RID: 4349
		[DispId(100)]
		ColorFormat BackColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060010FE RID: 4350
		[DispId(101)]
		ColorFormat ForeColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060010FF RID: 4351
		[DispId(102)]
		MsoGradientColorType GradientColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06001100 RID: 4352
		[DispId(103)]
		float GradientDegree { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06001101 RID: 4353
		[DispId(104)]
		MsoGradientStyle GradientStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001102 RID: 4354
		[DispId(105)]
		int GradientVariant { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001103 RID: 4355
		[DispId(106)]
		MsoPatternType Pattern { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001104 RID: 4356
		[DispId(107)]
		MsoPresetGradientType PresetGradientType { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001105 RID: 4357
		[DispId(108)]
		MsoPresetTexture PresetTexture { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001106 RID: 4358
		[DispId(109)]
		string TextureName { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06001107 RID: 4359
		[DispId(110)]
		MsoTextureType TextureType { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06001108 RID: 4360
		// (set) Token: 0x06001109 RID: 4361
		[DispId(111)]
		float Transparency { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x0600110A RID: 4362
		[DispId(112)]
		MsoFillType Type { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x0600110B RID: 4363
		// (set) Token: 0x0600110C RID: 4364
		[DispId(113)]
		MsoTriState Visible { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600110D RID: 4365
		[DispId(10)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Background();

		// Token: 0x0600110E RID: 4366
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x0600110F RID: 4367
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x06001110 RID: 4368
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x06001111 RID: 4369
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x06001112 RID: 4370
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x06001113 RID: 4371
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x06001114 RID: 4372
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.BStr)] [In] string PictureFile);

		// Token: 0x06001115 RID: 4373
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);
	}
}
