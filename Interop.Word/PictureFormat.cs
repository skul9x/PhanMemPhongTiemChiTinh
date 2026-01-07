using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000176 RID: 374
	[TypeLibType(4288)]
	[Guid("000209CB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PictureFormat
	{
		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06001138 RID: 4408
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06001139 RID: 4409
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x0600113A RID: 4410
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x0600113B RID: 4411
		// (set) Token: 0x0600113C RID: 4412
		[DispId(100)]
		float Brightness { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x0600113D RID: 4413
		// (set) Token: 0x0600113E RID: 4414
		[DispId(101)]
		MsoPictureColorType ColorType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x0600113F RID: 4415
		// (set) Token: 0x06001140 RID: 4416
		[DispId(102)]
		float Contrast { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06001141 RID: 4417
		// (set) Token: 0x06001142 RID: 4418
		[DispId(103)]
		float CropBottom { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06001143 RID: 4419
		// (set) Token: 0x06001144 RID: 4420
		[DispId(104)]
		float CropLeft { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06001145 RID: 4421
		// (set) Token: 0x06001146 RID: 4422
		[DispId(105)]
		float CropRight { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06001147 RID: 4423
		// (set) Token: 0x06001148 RID: 4424
		[DispId(106)]
		float CropTop { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06001149 RID: 4425
		// (set) Token: 0x0600114A RID: 4426
		[DispId(107)]
		int TransparencyColor { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x0600114B RID: 4427
		// (set) Token: 0x0600114C RID: 4428
		[DispId(108)]
		MsoTriState TransparentBackground { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600114D RID: 4429
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementBrightness([In] float Increment);

		// Token: 0x0600114E RID: 4430
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementContrast([In] float Increment);
	}
}
