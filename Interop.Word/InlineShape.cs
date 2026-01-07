using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x0200015D RID: 349
	[Guid("000209A8-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface InlineShape
	{
		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06000EB6 RID: 3766
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06000EB7 RID: 3767
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06000EB8 RID: 3768
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06000EB9 RID: 3769
		// (set) Token: 0x06000EBA RID: 3770
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06000EBB RID: 3771
		[DispId(2)]
		Range Range { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06000EBC RID: 3772
		[DispId(3)]
		LinkFormat LinkFormat { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06000EBD RID: 3773
		[DispId(4)]
		Field Field { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06000EBE RID: 3774
		[DispId(5)]
		OLEFormat OLEFormat { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06000EBF RID: 3775
		[DispId(6)]
		WdInlineShapeType Type { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06000EC0 RID: 3776
		[DispId(7)]
		Hyperlink Hyperlink { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06000EC1 RID: 3777
		// (set) Token: 0x06000EC2 RID: 3778
		[DispId(8)]
		float Height { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06000EC3 RID: 3779
		// (set) Token: 0x06000EC4 RID: 3780
		[DispId(9)]
		float Width { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06000EC5 RID: 3781
		// (set) Token: 0x06000EC6 RID: 3782
		[DispId(10)]
		float ScaleHeight { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06000EC7 RID: 3783
		// (set) Token: 0x06000EC8 RID: 3784
		[DispId(11)]
		float ScaleWidth { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06000EC9 RID: 3785
		// (set) Token: 0x06000ECA RID: 3786
		[DispId(12)]
		MsoTriState LockAspectRatio { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06000ECB RID: 3787
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06000ECC RID: 3788
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06000ECD RID: 3789
		// (set) Token: 0x06000ECE RID: 3790
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06000ECF RID: 3791
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06000ED0 RID: 3792
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06000ED1 RID: 3793
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000ED2 RID: 3794
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000ED3 RID: 3795
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape();

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06000ED4 RID: 3796
		[DispId(119)]
		HorizontalLineFormat HorizontalLineFormat { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06000ED5 RID: 3797
		[DispId(122)]
		Script Script { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06000ED6 RID: 3798
		[DispId(130)]
		int OWSAnchor { [DispId(130)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06000ED7 RID: 3799
		// (set) Token: 0x06000ED8 RID: 3800
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06000ED9 RID: 3801
		// (set) Token: 0x06000EDA RID: 3802
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
