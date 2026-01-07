using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000060 RID: 96
	[Guid("000C031A-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface PictureFormat : _IMsoDispObj
	{
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060002BF RID: 703
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060002C0 RID: 704
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060002C1 RID: 705
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060002C2 RID: 706
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementBrightness([In] float Increment);

		// Token: 0x060002C3 RID: 707
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementContrast([In] float Increment);

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060002C4 RID: 708
		// (set) Token: 0x060002C5 RID: 709
		[DispId(100)]
		float Brightness { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060002C6 RID: 710
		// (set) Token: 0x060002C7 RID: 711
		[DispId(101)]
		MsoPictureColorType ColorType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060002C8 RID: 712
		// (set) Token: 0x060002C9 RID: 713
		[DispId(102)]
		float Contrast { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060002CA RID: 714
		// (set) Token: 0x060002CB RID: 715
		[DispId(103)]
		float CropBottom { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060002CC RID: 716
		// (set) Token: 0x060002CD RID: 717
		[DispId(104)]
		float CropLeft { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060002CE RID: 718
		// (set) Token: 0x060002CF RID: 719
		[DispId(105)]
		float CropRight { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060002D0 RID: 720
		// (set) Token: 0x060002D1 RID: 721
		[DispId(106)]
		float CropTop { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060002D2 RID: 722
		// (set) Token: 0x060002D3 RID: 723
		[ComAliasName("Office.MsoRGBType")]
		[DispId(107)]
		int TransparencyColor { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("Office.MsoRGBType")] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("Office.MsoRGBType")] [param: In] set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060002D4 RID: 724
		// (set) Token: 0x060002D5 RID: 725
		[DispId(108)]
		MsoTriState TransparentBackground { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
