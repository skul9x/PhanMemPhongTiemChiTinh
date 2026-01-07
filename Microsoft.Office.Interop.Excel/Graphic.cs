using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002DA RID: 730
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024459-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Graphic
	{
		// Token: 0x17001EAD RID: 7853
		// (get) Token: 0x06003D32 RID: 15666
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EAE RID: 7854
		// (get) Token: 0x06003D33 RID: 15667
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EAF RID: 7855
		// (get) Token: 0x06003D34 RID: 15668
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001EB0 RID: 7856
		// (get) Token: 0x06003D35 RID: 15669
		// (set) Token: 0x06003D36 RID: 15670
		[DispId(2194)]
		float Brightness { [DispId(2194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EB1 RID: 7857
		// (get) Token: 0x06003D37 RID: 15671
		// (set) Token: 0x06003D38 RID: 15672
		[DispId(2195)]
		MsoPictureColorType ColorType { [DispId(2195)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2195)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EB2 RID: 7858
		// (get) Token: 0x06003D39 RID: 15673
		// (set) Token: 0x06003D3A RID: 15674
		[DispId(2196)]
		float Contrast { [DispId(2196)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2196)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EB3 RID: 7859
		// (get) Token: 0x06003D3B RID: 15675
		// (set) Token: 0x06003D3C RID: 15676
		[DispId(2197)]
		float CropBottom { [DispId(2197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EB4 RID: 7860
		// (get) Token: 0x06003D3D RID: 15677
		// (set) Token: 0x06003D3E RID: 15678
		[DispId(2198)]
		float CropLeft { [DispId(2198)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2198)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EB5 RID: 7861
		// (get) Token: 0x06003D3F RID: 15679
		// (set) Token: 0x06003D40 RID: 15680
		[DispId(2199)]
		float CropRight { [DispId(2199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EB6 RID: 7862
		// (get) Token: 0x06003D41 RID: 15681
		// (set) Token: 0x06003D42 RID: 15682
		[DispId(2200)]
		float CropTop { [DispId(2200)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2200)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EB7 RID: 7863
		// (get) Token: 0x06003D43 RID: 15683
		// (set) Token: 0x06003D44 RID: 15684
		[DispId(1415)]
		string Filename { [DispId(1415)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1415)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001EB8 RID: 7864
		// (get) Token: 0x06003D45 RID: 15685
		// (set) Token: 0x06003D46 RID: 15686
		[DispId(123)]
		float Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EB9 RID: 7865
		// (get) Token: 0x06003D47 RID: 15687
		// (set) Token: 0x06003D48 RID: 15688
		[DispId(1700)]
		MsoTriState LockAspectRatio { [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EBA RID: 7866
		// (get) Token: 0x06003D49 RID: 15689
		// (set) Token: 0x06003D4A RID: 15690
		[DispId(122)]
		float Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
