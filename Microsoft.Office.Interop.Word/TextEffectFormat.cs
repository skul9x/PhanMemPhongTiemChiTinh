using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200017A RID: 378
	[Guid("000209CF-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextEffectFormat
	{
		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x060014E0 RID: 5344
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x060014E1 RID: 5345
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x060014E2 RID: 5346
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x060014E3 RID: 5347
		// (set) Token: 0x060014E4 RID: 5348
		[DispId(100)]
		MsoTextEffectAlignment Alignment { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x060014E5 RID: 5349
		// (set) Token: 0x060014E6 RID: 5350
		[DispId(101)]
		MsoTriState FontBold { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x060014E7 RID: 5351
		// (set) Token: 0x060014E8 RID: 5352
		[DispId(102)]
		MsoTriState FontItalic { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x060014E9 RID: 5353
		// (set) Token: 0x060014EA RID: 5354
		[DispId(103)]
		string FontName { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x060014EB RID: 5355
		// (set) Token: 0x060014EC RID: 5356
		[DispId(104)]
		float FontSize { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x060014ED RID: 5357
		// (set) Token: 0x060014EE RID: 5358
		[DispId(105)]
		MsoTriState KernedPairs { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x060014EF RID: 5359
		// (set) Token: 0x060014F0 RID: 5360
		[DispId(106)]
		MsoTriState NormalizedHeight { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x060014F1 RID: 5361
		// (set) Token: 0x060014F2 RID: 5362
		[DispId(107)]
		MsoPresetTextEffectShape PresetShape { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x060014F3 RID: 5363
		// (set) Token: 0x060014F4 RID: 5364
		[DispId(108)]
		MsoPresetTextEffect PresetTextEffect { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x060014F5 RID: 5365
		// (set) Token: 0x060014F6 RID: 5366
		[DispId(109)]
		MsoTriState RotatedChars { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x060014F7 RID: 5367
		// (set) Token: 0x060014F8 RID: 5368
		[DispId(110)]
		string Text { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x060014F9 RID: 5369
		// (set) Token: 0x060014FA RID: 5370
		[DispId(111)]
		float Tracking { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060014FB RID: 5371
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleVerticalText();
	}
}
