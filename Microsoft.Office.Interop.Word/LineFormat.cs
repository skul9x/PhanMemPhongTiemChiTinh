using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000175 RID: 373
	[TypeLibType(4288)]
	[Guid("000209CA-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LineFormat
	{
		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x0600147D RID: 5245
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x0600147E RID: 5246
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x0600147F RID: 5247
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06001480 RID: 5248
		[DispId(100)]
		ColorFormat BackColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06001481 RID: 5249
		// (set) Token: 0x06001482 RID: 5250
		[DispId(101)]
		MsoArrowheadLength BeginArrowheadLength { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06001483 RID: 5251
		// (set) Token: 0x06001484 RID: 5252
		[DispId(102)]
		MsoArrowheadStyle BeginArrowheadStyle { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06001485 RID: 5253
		// (set) Token: 0x06001486 RID: 5254
		[DispId(103)]
		MsoArrowheadWidth BeginArrowheadWidth { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06001487 RID: 5255
		// (set) Token: 0x06001488 RID: 5256
		[DispId(104)]
		MsoLineDashStyle DashStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06001489 RID: 5257
		// (set) Token: 0x0600148A RID: 5258
		[DispId(105)]
		MsoArrowheadLength EndArrowheadLength { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x0600148B RID: 5259
		// (set) Token: 0x0600148C RID: 5260
		[DispId(106)]
		MsoArrowheadStyle EndArrowheadStyle { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x0600148D RID: 5261
		// (set) Token: 0x0600148E RID: 5262
		[DispId(107)]
		MsoArrowheadWidth EndArrowheadWidth { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x0600148F RID: 5263
		[DispId(108)]
		ColorFormat ForeColor { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06001490 RID: 5264
		// (set) Token: 0x06001491 RID: 5265
		[DispId(109)]
		MsoPatternType Pattern { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06001492 RID: 5266
		// (set) Token: 0x06001493 RID: 5267
		[DispId(110)]
		MsoLineStyle Style { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06001494 RID: 5268
		// (set) Token: 0x06001495 RID: 5269
		[DispId(111)]
		float Transparency { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06001496 RID: 5270
		// (set) Token: 0x06001497 RID: 5271
		[DispId(112)]
		MsoTriState Visible { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06001498 RID: 5272
		// (set) Token: 0x06001499 RID: 5273
		[DispId(113)]
		float Weight { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x0600149A RID: 5274
		// (set) Token: 0x0600149B RID: 5275
		[DispId(114)]
		MsoTriState InsetPen { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
