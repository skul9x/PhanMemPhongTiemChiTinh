using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001A7 RID: 423
	[Guid("0002443B-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IShapeRange : IEnumerable
	{
		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06001D84 RID: 7556
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06001D85 RID: 7557
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06001D86 RID: 7558
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06001D87 RID: 7559
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001D88 RID: 7560
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001D89 RID: 7561
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001D8A RID: 7562
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001D8B RID: 7563
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Align([In] MsoAlignCmd AlignCmd, [In] MsoTriState RelativeTo);

		// Token: 0x06001D8C RID: 7564
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06001D8D RID: 7565
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001D8E RID: 7566
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Distribute([In] MsoDistributeCmd DistributeCmd, [In] MsoTriState RelativeTo);

		// Token: 0x06001D8F RID: 7567
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Duplicate();

		// Token: 0x06001D90 RID: 7568
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06001D91 RID: 7569
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06001D92 RID: 7570
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06001D93 RID: 7571
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06001D94 RID: 7572
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Group();

		// Token: 0x06001D95 RID: 7573
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06001D96 RID: 7574
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06001D97 RID: 7575
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Regroup();

		// Token: 0x06001D98 RID: 7576
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06001D99 RID: 7577
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06001D9A RID: 7578
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001D9B RID: 7579
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06001D9C RID: 7580
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06001D9D RID: 7581
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06001D9E RID: 7582
		[DispId(1691)]
		Adjustments Adjustments { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06001D9F RID: 7583
		[DispId(1692)]
		TextFrame TextFrame { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06001DA0 RID: 7584
		// (set) Token: 0x06001DA1 RID: 7585
		[DispId(1693)]
		MsoAutoShapeType AutoShapeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06001DA2 RID: 7586
		[DispId(1694)]
		CalloutFormat Callout { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06001DA3 RID: 7587
		[DispId(1695)]
		int ConnectionSiteCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06001DA4 RID: 7588
		[DispId(1696)]
		MsoTriState Connector { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06001DA5 RID: 7589
		[DispId(1697)]
		ConnectorFormat ConnectorFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06001DA6 RID: 7590
		[DispId(1663)]
		FillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06001DA7 RID: 7591
		[DispId(1698)]
		GroupShapes GroupItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06001DA8 RID: 7592
		// (set) Token: 0x06001DA9 RID: 7593
		[DispId(123)]
		float Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06001DAA RID: 7594
		[DispId(1699)]
		MsoTriState HorizontalFlip { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06001DAB RID: 7595
		// (set) Token: 0x06001DAC RID: 7596
		[DispId(127)]
		float Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06001DAD RID: 7597
		[DispId(817)]
		LineFormat Line { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06001DAE RID: 7598
		// (set) Token: 0x06001DAF RID: 7599
		[DispId(1700)]
		MsoTriState LockAspectRatio { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06001DB0 RID: 7600
		// (set) Token: 0x06001DB1 RID: 7601
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06001DB2 RID: 7602
		[DispId(1701)]
		ShapeNodes Nodes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06001DB3 RID: 7603
		// (set) Token: 0x06001DB4 RID: 7604
		[DispId(59)]
		float Rotation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06001DB5 RID: 7605
		[DispId(1631)]
		PictureFormat PictureFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06001DB6 RID: 7606
		[DispId(103)]
		ShadowFormat Shadow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06001DB7 RID: 7607
		[DispId(1702)]
		TextEffectFormat TextEffect { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06001DB8 RID: 7608
		[DispId(1703)]
		ThreeDFormat ThreeD { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06001DB9 RID: 7609
		// (set) Token: 0x06001DBA RID: 7610
		[DispId(126)]
		float Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06001DBB RID: 7611
		[DispId(108)]
		MsoShapeType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06001DBC RID: 7612
		[DispId(1704)]
		MsoTriState VerticalFlip { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06001DBD RID: 7613
		[DispId(621)]
		object Vertices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06001DBE RID: 7614
		// (set) Token: 0x06001DBF RID: 7615
		[DispId(558)]
		MsoTriState Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06001DC0 RID: 7616
		// (set) Token: 0x06001DC1 RID: 7617
		[DispId(122)]
		float Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06001DC2 RID: 7618
		[DispId(1705)]
		int ZOrderPosition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06001DC3 RID: 7619
		// (set) Token: 0x06001DC4 RID: 7620
		[DispId(1707)]
		MsoBlackWhiteMode BlackWhiteMode { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06001DC5 RID: 7621
		// (set) Token: 0x06001DC6 RID: 7622
		[DispId(1891)]
		string AlternativeText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06001DC7 RID: 7623
		[DispId(2165)]
		DiagramNode DiagramNode { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06001DC8 RID: 7624
		[DispId(2166)]
		MsoTriState HasDiagramNode { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06001DC9 RID: 7625
		[DispId(2167)]
		Diagram Diagram { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06001DCA RID: 7626
		[DispId(2168)]
		MsoTriState HasDiagram { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06001DCB RID: 7627
		[DispId(2169)]
		MsoTriState Child { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06001DCC RID: 7628
		[DispId(2170)]
		Shape ParentGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06001DCD RID: 7629
		[DispId(2171)]
		CanvasShapes CanvasItems { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06001DCE RID: 7630
		[DispId(570)]
		int ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001DCF RID: 7631
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06001DD0 RID: 7632
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06001DD1 RID: 7633
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06001DD2 RID: 7634
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06001DD3 RID: 7635
		[DispId(7)]
		Chart Chart { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06001DD4 RID: 7636
		[DispId(2658)]
		MsoTriState HasChart { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06001DD5 RID: 7637
		[DispId(2659)]
		TextFrame2 TextFrame2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06001DD6 RID: 7638
		// (set) Token: 0x06001DD7 RID: 7639
		[DispId(2660)]
		MsoShapeStyleIndex ShapeStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06001DD8 RID: 7640
		// (set) Token: 0x06001DD9 RID: 7641
		[DispId(2661)]
		MsoBackgroundStyleIndex BackgroundStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06001DDA RID: 7642
		[DispId(2662)]
		SoftEdgeFormat SoftEdge { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06001DDB RID: 7643
		[DispId(2663)]
		GlowFormat Glow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06001DDC RID: 7644
		[DispId(2664)]
		ReflectionFormat Reflection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
