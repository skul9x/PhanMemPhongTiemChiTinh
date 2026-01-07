using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000176 RID: 374
	[TypeLibType(4288)]
	[Guid("000209CB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PictureFormat
	{
		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x0600149C RID: 5276
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x0600149D RID: 5277
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x0600149E RID: 5278
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x0600149F RID: 5279
		// (set) Token: 0x060014A0 RID: 5280
		[DispId(100)]
		float Brightness { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x060014A1 RID: 5281
		// (set) Token: 0x060014A2 RID: 5282
		[DispId(101)]
		MsoPictureColorType ColorType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x060014A3 RID: 5283
		// (set) Token: 0x060014A4 RID: 5284
		[DispId(102)]
		float Contrast { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x060014A5 RID: 5285
		// (set) Token: 0x060014A6 RID: 5286
		[DispId(103)]
		float CropBottom { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x060014A7 RID: 5287
		// (set) Token: 0x060014A8 RID: 5288
		[DispId(104)]
		float CropLeft { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x060014A9 RID: 5289
		// (set) Token: 0x060014AA RID: 5290
		[DispId(105)]
		float CropRight { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060014AB RID: 5291
		// (set) Token: 0x060014AC RID: 5292
		[DispId(106)]
		float CropTop { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060014AD RID: 5293
		// (set) Token: 0x060014AE RID: 5294
		[DispId(107)]
		int TransparencyColor { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060014AF RID: 5295
		// (set) Token: 0x060014B0 RID: 5296
		[DispId(108)]
		MsoTriState TransparentBackground { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060014B1 RID: 5297
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementBrightness([In] float Increment);

		// Token: 0x060014B2 RID: 5298
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementContrast([In] float Increment);

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060014B3 RID: 5299
		// (set) Token: 0x060014B4 RID: 5300
		[DispId(109)]
		Crop Crop { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
