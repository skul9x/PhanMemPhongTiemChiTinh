using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002C3 RID: 707
	[Guid("0002443B-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface ShapeRange
	{
		// Token: 0x17001DAF RID: 7599
		// (get) Token: 0x06003BA7 RID: 15271
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DB0 RID: 7600
		// (get) Token: 0x06003BA8 RID: 15272
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DB1 RID: 7601
		// (get) Token: 0x06003BA9 RID: 15273
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001DB2 RID: 7602
		// (get) Token: 0x06003BAA RID: 15274
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003BAB RID: 15275
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06003BAC RID: 15276
		[TypeLibFunc(1024)]
		[DispId(0)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06003BAD RID: 15277
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06003BAE RID: 15278
		[DispId(1740)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Align([In] MsoAlignCmd AlignCmd, [In] MsoTriState RelativeTo);

		// Token: 0x06003BAF RID: 15279
		[DispId(1675)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06003BB0 RID: 15280
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003BB1 RID: 15281
		[DispId(1742)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Distribute([In] MsoDistributeCmd DistributeCmd, [In] MsoTriState RelativeTo);

		// Token: 0x06003BB2 RID: 15282
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Duplicate();

		// Token: 0x06003BB3 RID: 15283
		[DispId(1676)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06003BB4 RID: 15284
		[DispId(1678)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06003BB5 RID: 15285
		[DispId(1680)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06003BB6 RID: 15286
		[DispId(1681)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06003BB7 RID: 15287
		[DispId(46)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Group();

		// Token: 0x06003BB8 RID: 15288
		[DispId(1682)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06003BB9 RID: 15289
		[DispId(1683)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06003BBA RID: 15290
		[DispId(1744)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Regroup();

		// Token: 0x06003BBB RID: 15291
		[DispId(1684)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06003BBC RID: 15292
		[DispId(1688)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06003BBD RID: 15293
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06003BBE RID: 15294
		[DispId(1689)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06003BBF RID: 15295
		[DispId(244)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06003BC0 RID: 15296
		[DispId(622)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x17001DB3 RID: 7603
		// (get) Token: 0x06003BC1 RID: 15297
		[DispId(1691)]
		Adjustments Adjustments { [DispId(1691)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DB4 RID: 7604
		// (get) Token: 0x06003BC2 RID: 15298
		[DispId(1692)]
		TextFrame TextFrame { [DispId(1692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DB5 RID: 7605
		// (get) Token: 0x06003BC3 RID: 15299
		// (set) Token: 0x06003BC4 RID: 15300
		[DispId(1693)]
		MsoAutoShapeType AutoShapeType { [DispId(1693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DB6 RID: 7606
		// (get) Token: 0x06003BC5 RID: 15301
		[DispId(1694)]
		CalloutFormat Callout { [DispId(1694)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DB7 RID: 7607
		// (get) Token: 0x06003BC6 RID: 15302
		[DispId(1695)]
		int ConnectionSiteCount { [DispId(1695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DB8 RID: 7608
		// (get) Token: 0x06003BC7 RID: 15303
		[DispId(1696)]
		MsoTriState Connector { [DispId(1696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DB9 RID: 7609
		// (get) Token: 0x06003BC8 RID: 15304
		[DispId(1697)]
		ConnectorFormat ConnectorFormat { [DispId(1697)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DBA RID: 7610
		// (get) Token: 0x06003BC9 RID: 15305
		[DispId(1663)]
		FillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DBB RID: 7611
		// (get) Token: 0x06003BCA RID: 15306
		[DispId(1698)]
		GroupShapes GroupItems { [DispId(1698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DBC RID: 7612
		// (get) Token: 0x06003BCB RID: 15307
		// (set) Token: 0x06003BCC RID: 15308
		[DispId(123)]
		float Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DBD RID: 7613
		// (get) Token: 0x06003BCD RID: 15309
		[DispId(1699)]
		MsoTriState HorizontalFlip { [DispId(1699)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DBE RID: 7614
		// (get) Token: 0x06003BCE RID: 15310
		// (set) Token: 0x06003BCF RID: 15311
		[DispId(127)]
		float Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DBF RID: 7615
		// (get) Token: 0x06003BD0 RID: 15312
		[DispId(817)]
		LineFormat Line { [DispId(817)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DC0 RID: 7616
		// (get) Token: 0x06003BD1 RID: 15313
		// (set) Token: 0x06003BD2 RID: 15314
		[DispId(1700)]
		MsoTriState LockAspectRatio { [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DC1 RID: 7617
		// (get) Token: 0x06003BD3 RID: 15315
		// (set) Token: 0x06003BD4 RID: 15316
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001DC2 RID: 7618
		// (get) Token: 0x06003BD5 RID: 15317
		[DispId(1701)]
		ShapeNodes Nodes { [DispId(1701)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DC3 RID: 7619
		// (get) Token: 0x06003BD6 RID: 15318
		// (set) Token: 0x06003BD7 RID: 15319
		[DispId(59)]
		float Rotation { [DispId(59)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(59)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DC4 RID: 7620
		// (get) Token: 0x06003BD8 RID: 15320
		[DispId(1631)]
		PictureFormat PictureFormat { [DispId(1631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DC5 RID: 7621
		// (get) Token: 0x06003BD9 RID: 15321
		[DispId(103)]
		ShadowFormat Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DC6 RID: 7622
		// (get) Token: 0x06003BDA RID: 15322
		[DispId(1702)]
		TextEffectFormat TextEffect { [DispId(1702)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DC7 RID: 7623
		// (get) Token: 0x06003BDB RID: 15323
		[DispId(1703)]
		ThreeDFormat ThreeD { [DispId(1703)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DC8 RID: 7624
		// (get) Token: 0x06003BDC RID: 15324
		// (set) Token: 0x06003BDD RID: 15325
		[DispId(126)]
		float Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DC9 RID: 7625
		// (get) Token: 0x06003BDE RID: 15326
		[DispId(108)]
		MsoShapeType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DCA RID: 7626
		// (get) Token: 0x06003BDF RID: 15327
		[DispId(1704)]
		MsoTriState VerticalFlip { [DispId(1704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DCB RID: 7627
		// (get) Token: 0x06003BE0 RID: 15328
		[DispId(621)]
		object Vertices { [DispId(621)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001DCC RID: 7628
		// (get) Token: 0x06003BE1 RID: 15329
		// (set) Token: 0x06003BE2 RID: 15330
		[DispId(558)]
		MsoTriState Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DCD RID: 7629
		// (get) Token: 0x06003BE3 RID: 15331
		// (set) Token: 0x06003BE4 RID: 15332
		[DispId(122)]
		float Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DCE RID: 7630
		// (get) Token: 0x06003BE5 RID: 15333
		[DispId(1705)]
		int ZOrderPosition { [DispId(1705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DCF RID: 7631
		// (get) Token: 0x06003BE6 RID: 15334
		// (set) Token: 0x06003BE7 RID: 15335
		[DispId(1707)]
		MsoBlackWhiteMode BlackWhiteMode { [DispId(1707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DD0 RID: 7632
		// (get) Token: 0x06003BE8 RID: 15336
		// (set) Token: 0x06003BE9 RID: 15337
		[DispId(1891)]
		string AlternativeText { [DispId(1891)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1891)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001DD1 RID: 7633
		// (get) Token: 0x06003BEA RID: 15338
		[DispId(2165)]
		DiagramNode DiagramNode { [TypeLibFunc(64)] [DispId(2165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DD2 RID: 7634
		// (get) Token: 0x06003BEB RID: 15339
		[DispId(2166)]
		MsoTriState HasDiagramNode { [TypeLibFunc(64)] [DispId(2166)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DD3 RID: 7635
		// (get) Token: 0x06003BEC RID: 15340
		[DispId(2167)]
		Diagram Diagram { [DispId(2167)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DD4 RID: 7636
		// (get) Token: 0x06003BED RID: 15341
		[DispId(2168)]
		MsoTriState HasDiagram { [TypeLibFunc(64)] [DispId(2168)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DD5 RID: 7637
		// (get) Token: 0x06003BEE RID: 15342
		[DispId(2169)]
		MsoTriState Child { [DispId(2169)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DD6 RID: 7638
		// (get) Token: 0x06003BEF RID: 15343
		[DispId(2170)]
		Shape ParentGroup { [DispId(2170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DD7 RID: 7639
		// (get) Token: 0x06003BF0 RID: 15344
		[DispId(2171)]
		CanvasShapes CanvasItems { [TypeLibFunc(64)] [DispId(2171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DD8 RID: 7640
		// (get) Token: 0x06003BF1 RID: 15345
		[DispId(570)]
		int ID { [DispId(570)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003BF2 RID: 15346
		[TypeLibFunc(64)]
		[DispId(2172)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06003BF3 RID: 15347
		[TypeLibFunc(64)]
		[DispId(2173)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06003BF4 RID: 15348
		[TypeLibFunc(64)]
		[DispId(2174)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06003BF5 RID: 15349
		[DispId(2175)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x17001DD9 RID: 7641
		// (get) Token: 0x06003BF6 RID: 15350
		[DispId(7)]
		Chart Chart { [DispId(7)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DDA RID: 7642
		// (get) Token: 0x06003BF7 RID: 15351
		[DispId(2658)]
		MsoTriState HasChart { [DispId(2658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DDB RID: 7643
		// (get) Token: 0x06003BF8 RID: 15352
		[DispId(2659)]
		TextFrame2 TextFrame2 { [DispId(2659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DDC RID: 7644
		// (get) Token: 0x06003BF9 RID: 15353
		// (set) Token: 0x06003BFA RID: 15354
		[DispId(2660)]
		MsoShapeStyleIndex ShapeStyle { [DispId(2660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DDD RID: 7645
		// (get) Token: 0x06003BFB RID: 15355
		// (set) Token: 0x06003BFC RID: 15356
		[DispId(2661)]
		MsoBackgroundStyleIndex BackgroundStyle { [DispId(2661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DDE RID: 7646
		// (get) Token: 0x06003BFD RID: 15357
		[DispId(2662)]
		SoftEdgeFormat SoftEdge { [DispId(2662)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DDF RID: 7647
		// (get) Token: 0x06003BFE RID: 15358
		[DispId(2663)]
		GlowFormat Glow { [DispId(2663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DE0 RID: 7648
		// (get) Token: 0x06003BFF RID: 15359
		[DispId(2664)]
		ReflectionFormat Reflection { [DispId(2664)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
