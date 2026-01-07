using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000012 RID: 18
	[Guid("000C0398-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextFrame2 : _IMsoDispObj
	{
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000140 RID: 320
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000141 RID: 321
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000142 RID: 322
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000143 RID: 323
		// (set) Token: 0x06000144 RID: 324
		[DispId(100)]
		float MarginBottom { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000145 RID: 325
		// (set) Token: 0x06000146 RID: 326
		[DispId(101)]
		float MarginLeft { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000147 RID: 327
		// (set) Token: 0x06000148 RID: 328
		[DispId(102)]
		float MarginRight { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000149 RID: 329
		// (set) Token: 0x0600014A RID: 330
		[DispId(103)]
		float MarginTop { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600014B RID: 331
		// (set) Token: 0x0600014C RID: 332
		[DispId(104)]
		MsoTextOrientation Orientation { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600014D RID: 333
		// (set) Token: 0x0600014E RID: 334
		[DispId(105)]
		MsoHorizontalAnchor HorizontalAnchor { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600014F RID: 335
		// (set) Token: 0x06000150 RID: 336
		[DispId(106)]
		MsoVerticalAnchor VerticalAnchor { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000151 RID: 337
		// (set) Token: 0x06000152 RID: 338
		[DispId(107)]
		MsoPathFormat PathFormat { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000153 RID: 339
		// (set) Token: 0x06000154 RID: 340
		[DispId(108)]
		MsoWarpFormat WarpFormat { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000155 RID: 341
		// (set) Token: 0x06000156 RID: 342
		[DispId(109)]
		MsoPresetTextEffect WordArtformat { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000157 RID: 343
		// (set) Token: 0x06000158 RID: 344
		[DispId(110)]
		MsoTriState WordWrap { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000159 RID: 345
		// (set) Token: 0x0600015A RID: 346
		[DispId(111)]
		MsoAutoSize AutoSize { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600015B RID: 347
		[DispId(112)]
		ThreeDFormat ThreeD { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600015C RID: 348
		[DispId(113)]
		MsoTriState HasText { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600015D RID: 349
		[DispId(114)]
		TextRange2 TextRange { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600015E RID: 350
		[DispId(115)]
		TextColumn2 Column { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600015F RID: 351
		[DispId(116)]
		Ruler2 Ruler { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000160 RID: 352
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteText();
	}
}
