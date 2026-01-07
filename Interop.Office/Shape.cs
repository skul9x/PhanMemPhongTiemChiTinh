using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000066 RID: 102
	[TypeLibType(4304)]
	[Guid("000C031C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Shape : _IMsoDispObj
	{
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060002FF RID: 767
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000300 RID: 768
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000301 RID: 769
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000302 RID: 770
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06000303 RID: 771
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000304 RID: 772
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Duplicate();

		// Token: 0x06000305 RID: 773
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06000306 RID: 774
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06000307 RID: 775
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06000308 RID: 776
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06000309 RID: 777
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x0600030A RID: 778
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x0600030B RID: 779
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom fScale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x0600030C RID: 780
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom fScale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x0600030D RID: 781
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x0600030E RID: 782
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x0600030F RID: 783
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06000310 RID: 784
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000311 RID: 785
		[DispId(100)]
		Adjustments Adjustments { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000312 RID: 786
		// (set) Token: 0x06000313 RID: 787
		[DispId(101)]
		MsoAutoShapeType AutoShapeType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000314 RID: 788
		// (set) Token: 0x06000315 RID: 789
		[DispId(102)]
		MsoBlackWhiteMode BlackWhiteMode { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000316 RID: 790
		[DispId(103)]
		CalloutFormat Callout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000317 RID: 791
		[DispId(104)]
		int ConnectionSiteCount { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000318 RID: 792
		[DispId(105)]
		MsoTriState Connector { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000319 RID: 793
		[DispId(106)]
		ConnectorFormat ConnectorFormat { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600031A RID: 794
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600031B RID: 795
		[DispId(108)]
		GroupShapes GroupItems { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600031C RID: 796
		// (set) Token: 0x0600031D RID: 797
		[DispId(109)]
		float Height { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600031E RID: 798
		[DispId(110)]
		MsoTriState HorizontalFlip { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600031F RID: 799
		// (set) Token: 0x06000320 RID: 800
		[DispId(111)]
		float Left { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000321 RID: 801
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000322 RID: 802
		// (set) Token: 0x06000323 RID: 803
		[DispId(113)]
		MsoTriState LockAspectRatio { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000324 RID: 804
		// (set) Token: 0x06000325 RID: 805
		[DispId(115)]
		string Name { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000326 RID: 806
		[DispId(116)]
		ShapeNodes Nodes { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000327 RID: 807
		// (set) Token: 0x06000328 RID: 808
		[DispId(117)]
		float Rotation { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000329 RID: 809
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600032A RID: 810
		[DispId(119)]
		ShadowFormat Shadow { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600032B RID: 811
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600032C RID: 812
		[DispId(121)]
		TextFrame TextFrame { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600032D RID: 813
		[DispId(122)]
		ThreeDFormat ThreeD { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600032E RID: 814
		// (set) Token: 0x0600032F RID: 815
		[DispId(123)]
		float Top { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000330 RID: 816
		[DispId(124)]
		MsoShapeType Type { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000331 RID: 817
		[DispId(125)]
		MsoTriState VerticalFlip { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000332 RID: 818
		[DispId(126)]
		object Vertices { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000333 RID: 819
		// (set) Token: 0x06000334 RID: 820
		[DispId(127)]
		MsoTriState Visible { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000335 RID: 821
		// (set) Token: 0x06000336 RID: 822
		[DispId(128)]
		float Width { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000337 RID: 823
		[DispId(129)]
		int ZOrderPosition { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000338 RID: 824
		[DispId(130)]
		Script Script { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000339 RID: 825
		// (set) Token: 0x0600033A RID: 826
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
