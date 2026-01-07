using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001A5 RID: 421
	[TypeLibType(4112)]
	[Guid("00024439-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IShape
	{
		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06001D08 RID: 7432
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06001D09 RID: 7433
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06001D0A RID: 7434
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001D0B RID: 7435
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06001D0C RID: 7436
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001D0D RID: 7437
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Duplicate();

		// Token: 0x06001D0E RID: 7438
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06001D0F RID: 7439
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06001D10 RID: 7440
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06001D11 RID: 7441
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06001D12 RID: 7442
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06001D13 RID: 7443
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06001D14 RID: 7444
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06001D15 RID: 7445
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06001D16 RID: 7446
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001D17 RID: 7447
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06001D18 RID: 7448
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06001D19 RID: 7449
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06001D1A RID: 7450
		[DispId(1691)]
		Adjustments Adjustments { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06001D1B RID: 7451
		[DispId(1692)]
		TextFrame TextFrame { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06001D1C RID: 7452
		// (set) Token: 0x06001D1D RID: 7453
		[DispId(1693)]
		MsoAutoShapeType AutoShapeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06001D1E RID: 7454
		[DispId(1694)]
		CalloutFormat Callout { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06001D1F RID: 7455
		[DispId(1695)]
		int ConnectionSiteCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06001D20 RID: 7456
		[DispId(1696)]
		MsoTriState Connector { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06001D21 RID: 7457
		[DispId(1697)]
		ConnectorFormat ConnectorFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06001D22 RID: 7458
		[DispId(1663)]
		FillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06001D23 RID: 7459
		[DispId(1698)]
		GroupShapes GroupItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06001D24 RID: 7460
		// (set) Token: 0x06001D25 RID: 7461
		[DispId(123)]
		float Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06001D26 RID: 7462
		[DispId(1699)]
		MsoTriState HorizontalFlip { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06001D27 RID: 7463
		// (set) Token: 0x06001D28 RID: 7464
		[DispId(127)]
		float Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06001D29 RID: 7465
		[DispId(817)]
		LineFormat Line { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06001D2A RID: 7466
		// (set) Token: 0x06001D2B RID: 7467
		[DispId(1700)]
		MsoTriState LockAspectRatio { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06001D2C RID: 7468
		// (set) Token: 0x06001D2D RID: 7469
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06001D2E RID: 7470
		[DispId(1701)]
		ShapeNodes Nodes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06001D2F RID: 7471
		// (set) Token: 0x06001D30 RID: 7472
		[DispId(59)]
		float Rotation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06001D31 RID: 7473
		[DispId(1631)]
		PictureFormat PictureFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06001D32 RID: 7474
		[DispId(103)]
		ShadowFormat Shadow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06001D33 RID: 7475
		[DispId(1702)]
		TextEffectFormat TextEffect { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06001D34 RID: 7476
		[DispId(1703)]
		ThreeDFormat ThreeD { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06001D35 RID: 7477
		// (set) Token: 0x06001D36 RID: 7478
		[DispId(126)]
		float Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06001D37 RID: 7479
		[DispId(108)]
		MsoShapeType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06001D38 RID: 7480
		[DispId(1704)]
		MsoTriState VerticalFlip { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06001D39 RID: 7481
		[DispId(621)]
		object Vertices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06001D3A RID: 7482
		// (set) Token: 0x06001D3B RID: 7483
		[DispId(558)]
		MsoTriState Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06001D3C RID: 7484
		// (set) Token: 0x06001D3D RID: 7485
		[DispId(122)]
		float Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06001D3E RID: 7486
		[DispId(1705)]
		int ZOrderPosition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06001D3F RID: 7487
		[DispId(1706)]
		Hyperlink Hyperlink { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06001D40 RID: 7488
		// (set) Token: 0x06001D41 RID: 7489
		[DispId(1707)]
		MsoBlackWhiteMode BlackWhiteMode { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06001D42 RID: 7490
		[DispId(1708)]
		object DrawingObject { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06001D43 RID: 7491
		// (set) Token: 0x06001D44 RID: 7492
		[DispId(596)]
		string OnAction { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06001D45 RID: 7493
		// (set) Token: 0x06001D46 RID: 7494
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06001D47 RID: 7495
		[DispId(620)]
		Range TopLeftCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06001D48 RID: 7496
		[DispId(615)]
		Range BottomRightCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06001D49 RID: 7497
		// (set) Token: 0x06001D4A RID: 7498
		[DispId(617)]
		XlPlacement Placement { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001D4B RID: 7499
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06001D4C RID: 7500
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06001D4D RID: 7501
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyPicture([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Appearance, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06001D4E RID: 7502
		[DispId(1709)]
		ControlFormat ControlFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06001D4F RID: 7503
		[DispId(1710)]
		LinkFormat LinkFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06001D50 RID: 7504
		[DispId(1711)]
		OLEFormat OLEFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06001D51 RID: 7505
		[DispId(1712)]
		XlFormControl FormControlType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06001D52 RID: 7506
		// (set) Token: 0x06001D53 RID: 7507
		[DispId(1891)]
		string AlternativeText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06001D54 RID: 7508
		[DispId(1892)]
		Script Script { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06001D55 RID: 7509
		[DispId(2165)]
		DiagramNode DiagramNode { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06001D56 RID: 7510
		[DispId(2166)]
		MsoTriState HasDiagramNode { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06001D57 RID: 7511
		[DispId(2167)]
		Diagram Diagram { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06001D58 RID: 7512
		[DispId(2168)]
		MsoTriState HasDiagram { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06001D59 RID: 7513
		[DispId(2169)]
		MsoTriState Child { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06001D5A RID: 7514
		[DispId(2170)]
		Shape ParentGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06001D5B RID: 7515
		[DispId(2171)]
		CanvasShapes CanvasItems { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06001D5C RID: 7516
		[DispId(570)]
		int ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001D5D RID: 7517
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06001D5E RID: 7518
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06001D5F RID: 7519
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06001D60 RID: 7520
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06001D61 RID: 7521
		[DispId(7)]
		Chart Chart { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06001D62 RID: 7522
		[DispId(2658)]
		MsoTriState HasChart { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06001D63 RID: 7523
		[DispId(2659)]
		TextFrame2 TextFrame2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06001D64 RID: 7524
		// (set) Token: 0x06001D65 RID: 7525
		[DispId(2660)]
		MsoShapeStyleIndex ShapeStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06001D66 RID: 7526
		// (set) Token: 0x06001D67 RID: 7527
		[DispId(2661)]
		MsoBackgroundStyleIndex BackgroundStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06001D68 RID: 7528
		[DispId(2662)]
		SoftEdgeFormat SoftEdge { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06001D69 RID: 7529
		[DispId(2663)]
		GlowFormat Glow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06001D6A RID: 7530
		[DispId(2664)]
		ReflectionFormat Reflection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
