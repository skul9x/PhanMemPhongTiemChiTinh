using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000157 RID: 343
	[Guid("000209A0-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Shape
	{
		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06000DC0 RID: 3520
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06000DC1 RID: 3521
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06000DC2 RID: 3522
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06000DC3 RID: 3523
		[DispId(100)]
		Adjustments Adjustments { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06000DC4 RID: 3524
		// (set) Token: 0x06000DC5 RID: 3525
		[DispId(101)]
		MsoAutoShapeType AutoShapeType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06000DC6 RID: 3526
		[DispId(103)]
		CalloutFormat Callout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06000DC7 RID: 3527
		[DispId(104)]
		int ConnectionSiteCount { [TypeLibFunc(64)] [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06000DC8 RID: 3528
		[DispId(105)]
		MsoTriState Connector { [DispId(105)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06000DC9 RID: 3529
		[DispId(106)]
		ConnectorFormat ConnectorFormat { [TypeLibFunc(64)] [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06000DCA RID: 3530
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06000DCB RID: 3531
		[DispId(108)]
		GroupShapes GroupItems { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06000DCC RID: 3532
		// (set) Token: 0x06000DCD RID: 3533
		[DispId(109)]
		float Height { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06000DCE RID: 3534
		[DispId(110)]
		MsoTriState HorizontalFlip { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06000DCF RID: 3535
		// (set) Token: 0x06000DD0 RID: 3536
		[DispId(111)]
		float Left { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06000DD1 RID: 3537
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06000DD2 RID: 3538
		// (set) Token: 0x06000DD3 RID: 3539
		[DispId(113)]
		MsoTriState LockAspectRatio { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06000DD4 RID: 3540
		// (set) Token: 0x06000DD5 RID: 3541
		[DispId(115)]
		string Name { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06000DD6 RID: 3542
		[DispId(116)]
		ShapeNodes Nodes { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06000DD7 RID: 3543
		// (set) Token: 0x06000DD8 RID: 3544
		[DispId(117)]
		float Rotation { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06000DD9 RID: 3545
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06000DDA RID: 3546
		[DispId(119)]
		ShadowFormat Shadow { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06000DDB RID: 3547
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06000DDC RID: 3548
		[DispId(121)]
		TextFrame TextFrame { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06000DDD RID: 3549
		[DispId(122)]
		ThreeDFormat ThreeD { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06000DDE RID: 3550
		// (set) Token: 0x06000DDF RID: 3551
		[DispId(123)]
		float Top { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06000DE0 RID: 3552
		[DispId(124)]
		MsoShapeType Type { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06000DE1 RID: 3553
		[DispId(125)]
		MsoTriState VerticalFlip { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06000DE2 RID: 3554
		[DispId(126)]
		object Vertices { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06000DE3 RID: 3555
		// (set) Token: 0x06000DE4 RID: 3556
		[DispId(127)]
		MsoTriState Visible { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06000DE5 RID: 3557
		// (set) Token: 0x06000DE6 RID: 3558
		[DispId(128)]
		float Width { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06000DE7 RID: 3559
		[DispId(129)]
		int ZOrderPosition { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06000DE8 RID: 3560
		[DispId(1001)]
		Hyperlink Hyperlink { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06000DE9 RID: 3561
		// (set) Token: 0x06000DEA RID: 3562
		[DispId(300)]
		WdRelativeHorizontalPosition RelativeHorizontalPosition { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06000DEB RID: 3563
		// (set) Token: 0x06000DEC RID: 3564
		[DispId(301)]
		WdRelativeVerticalPosition RelativeVerticalPosition { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06000DED RID: 3565
		// (set) Token: 0x06000DEE RID: 3566
		[DispId(302)]
		int LockAnchor { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06000DEF RID: 3567
		[DispId(303)]
		WrapFormat WrapFormat { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06000DF0 RID: 3568
		[DispId(500)]
		OLEFormat OLEFormat { [DispId(500)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06000DF1 RID: 3569
		[DispId(501)]
		Range Anchor { [DispId(501)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06000DF2 RID: 3570
		[DispId(502)]
		LinkFormat LinkFormat { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000DF3 RID: 3571
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06000DF4 RID: 3572
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000DF5 RID: 3573
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Duplicate();

		// Token: 0x06000DF6 RID: 3574
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06000DF7 RID: 3575
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06000DF8 RID: 3576
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06000DF9 RID: 3577
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06000DFA RID: 3578
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06000DFB RID: 3579
		[TypeLibFunc(64)]
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06000DFC RID: 3580
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000DFD RID: 3581
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000DFE RID: 3582
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace);

		// Token: 0x06000DFF RID: 3583
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06000E00 RID: 3584
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06000E01 RID: 3585
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x06000E02 RID: 3586
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape ConvertToInlineShape();

		// Token: 0x06000E03 RID: 3587
		[DispId(29)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Frame ConvertToFrame();

		// Token: 0x06000E04 RID: 3588
		[DispId(50)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06000E05 RID: 3589
		// (set) Token: 0x06000E06 RID: 3590
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06000E07 RID: 3591
		[DispId(503)]
		Script Script { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
