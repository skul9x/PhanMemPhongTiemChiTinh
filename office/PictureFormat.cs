using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000060 RID: 96
	[TypeLibType(4304)]
	[Guid("000C031A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PictureFormat : _IMsoDispObj
	{
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060002CD RID: 717
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060002CE RID: 718
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060002CF RID: 719
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060002D0 RID: 720
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementBrightness([In] float Increment);

		// Token: 0x060002D1 RID: 721
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementContrast([In] float Increment);

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060002D2 RID: 722
		// (set) Token: 0x060002D3 RID: 723
		[DispId(100)]
		float Brightness { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060002D4 RID: 724
		// (set) Token: 0x060002D5 RID: 725
		[DispId(101)]
		MsoPictureColorType ColorType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060002D6 RID: 726
		// (set) Token: 0x060002D7 RID: 727
		[DispId(102)]
		float Contrast { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060002D8 RID: 728
		// (set) Token: 0x060002D9 RID: 729
		[DispId(103)]
		float CropBottom { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060002DA RID: 730
		// (set) Token: 0x060002DB RID: 731
		[DispId(104)]
		float CropLeft { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060002DC RID: 732
		// (set) Token: 0x060002DD RID: 733
		[DispId(105)]
		float CropRight { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060002DE RID: 734
		// (set) Token: 0x060002DF RID: 735
		[DispId(106)]
		float CropTop { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060002E0 RID: 736
		// (set) Token: 0x060002E1 RID: 737
		[DispId(107)]
		[ComAliasName("Microsoft.Office.Core.MsoRGBType")]
		int TransparencyColor { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("Microsoft.Office.Core.MsoRGBType")] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("Microsoft.Office.Core.MsoRGBType")] [param: In] set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060002E2 RID: 738
		// (set) Token: 0x060002E3 RID: 739
		[DispId(108)]
		MsoTriState TransparentBackground { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
