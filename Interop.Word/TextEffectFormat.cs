using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x0200017A RID: 378
	[Guid("000209CF-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextEffectFormat
	{
		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06001172 RID: 4466
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001173 RID: 4467
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001174 RID: 4468
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001175 RID: 4469
		// (set) Token: 0x06001176 RID: 4470
		[DispId(100)]
		MsoTextEffectAlignment Alignment { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001177 RID: 4471
		// (set) Token: 0x06001178 RID: 4472
		[DispId(101)]
		MsoTriState FontBold { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001179 RID: 4473
		// (set) Token: 0x0600117A RID: 4474
		[DispId(102)]
		MsoTriState FontItalic { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x0600117B RID: 4475
		// (set) Token: 0x0600117C RID: 4476
		[DispId(103)]
		string FontName { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x0600117D RID: 4477
		// (set) Token: 0x0600117E RID: 4478
		[DispId(104)]
		float FontSize { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x0600117F RID: 4479
		// (set) Token: 0x06001180 RID: 4480
		[DispId(105)]
		MsoTriState KernedPairs { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06001181 RID: 4481
		// (set) Token: 0x06001182 RID: 4482
		[DispId(106)]
		MsoTriState NormalizedHeight { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06001183 RID: 4483
		// (set) Token: 0x06001184 RID: 4484
		[DispId(107)]
		MsoPresetTextEffectShape PresetShape { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06001185 RID: 4485
		// (set) Token: 0x06001186 RID: 4486
		[DispId(108)]
		MsoPresetTextEffect PresetTextEffect { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001187 RID: 4487
		// (set) Token: 0x06001188 RID: 4488
		[DispId(109)]
		MsoTriState RotatedChars { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06001189 RID: 4489
		// (set) Token: 0x0600118A RID: 4490
		[DispId(110)]
		string Text { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x0600118B RID: 4491
		// (set) Token: 0x0600118C RID: 4492
		[DispId(111)]
		float Tracking { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600118D RID: 4493
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleVerticalText();
	}
}
